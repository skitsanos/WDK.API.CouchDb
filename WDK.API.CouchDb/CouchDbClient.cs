using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using WDK.API.CouchDb.Models;

namespace WDK.API.CouchDb
{
    public sealed class CouchDbClient : IDisposable
    {
        private readonly HttpClient _http;
        private readonly bool _disposeHttpClient;
        private readonly Uri _baseUri;
        private readonly JsonSerializerOptions _json;

        public CouchDbClient(CouchDbClientOptions options)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));

            _baseUri = options.BaseUri ?? throw new ArgumentException("BaseUri is required.", nameof(options));
            _json = options.Json ?? new JsonSerializerOptions(JsonSerializerDefaults.Web);

            _http = options.HttpClient ?? new HttpClient(new SocketsHttpHandler
            {
                AllowAutoRedirect = true,
                AutomaticDecompression = DecompressionMethods.None,
                UseProxy = false
            })
            {
                Timeout = Timeout.InfiniteTimeSpan,
                BaseAddress = _baseUri
            };
            _http.DefaultRequestVersion = HttpVersion.Version11;
            _http.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            _http.DefaultRequestHeaders.ExpectContinue = false;

            _disposeHttpClient = options.HttpClient == null ? true : options.DisposeHttpClient;

            if (!string.IsNullOrEmpty(options.Username) || !string.IsNullOrEmpty(options.Password))
            {
                var raw = (options.Username ?? string.Empty) + ":" + (options.Password ?? string.Empty);
                var token = Convert.ToBase64String(Encoding.ASCII.GetBytes(raw));
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
            }
        }

        public static CouchDbClient CreateDefault(string baseUrl = "http://localhost:5984/", string username = "admin", string password = "admin")
        {
            return new CouchDbClient(new CouchDbClientOptions
            {
                BaseUri = new Uri(baseUrl, UriKind.Absolute),
                Username = username,
                Password = password
            });
        }

        public void Dispose()
        {
            if (_disposeHttpClient)
            {
                _http.Dispose();
            }
        }

        public Task<ServerInfo> GetServerInfoAsync(CancellationToken cancellationToken = default)
        {
            return SendJsonAsync<ServerInfo>(HttpMethod.Get, "/", content: null, cancellationToken);
        }

        public async Task<bool> CreateDatabaseAsync(string databaseName, CancellationToken cancellationToken = default)
        {
            var encodedDb = EncodePath(databaseName);
            var resp = await SendAsync(HttpMethod.Put, "/" + encodedDb, content: null, cancellationToken).ConfigureAwait(false);
            return resp.StatusCode == HttpStatusCode.Created || resp.StatusCode == HttpStatusCode.Accepted;
        }

        public async Task<bool> DeleteDatabaseAsync(string databaseName, CancellationToken cancellationToken = default)
        {
            var encodedDb = EncodePath(databaseName);
            var resp = await SendAsync(HttpMethod.Delete, "/" + encodedDb, content: null, cancellationToken).ConfigureAwait(false);
            return resp.StatusCode == HttpStatusCode.OK || resp.StatusCode == HttpStatusCode.Accepted;
        }

        public Task<JsonObject> GetDocumentAsync(string databaseName, string documentId, CancellationToken cancellationToken = default)
        {
            var path = BuildDocumentPath(databaseName, documentId);
            return SendJsonAsync<JsonObject>(HttpMethod.Get, path, content: null, cancellationToken);
        }

        public Task<T> GetDocumentAsync<T>(string databaseName, string documentId, CancellationToken cancellationToken = default)
        {
            var path = BuildDocumentPath(databaseName, documentId);
            return SendJsonAsync<T>(HttpMethod.Get, path, content: null, cancellationToken);
        }

        public Task<CouchDbOkResponse> PutDocumentAsync(string databaseName, string documentId, object document, CancellationToken cancellationToken = default)
        {
            var path = BuildDocumentPath(databaseName, documentId);
            return SendJsonAsync<CouchDbOkResponse>(HttpMethod.Put, path, SerializeJson(document), cancellationToken);
        }

        public Task<CouchDbOkResponse> PutAttachmentAsync(
            string databaseName,
            string documentId,
            string attachmentName,
            byte[] contentBytes,
            string contentType,
            string revision,
            CancellationToken cancellationToken = default)
        {
            if (contentBytes == null) throw new ArgumentNullException(nameof(contentBytes));
            if (string.IsNullOrWhiteSpace(contentType)) throw new ArgumentException("Content type is required.", nameof(contentType));
            if (string.IsNullOrWhiteSpace(revision)) throw new ArgumentException("Revision is required to put an attachment.", nameof(revision));

            var path = BuildDocumentPath(databaseName, documentId)
                       + "/"
                       + EncodePath(attachmentName)
                       + QueryString.Build(new[]
                       {
                           new KeyValuePair<string, string>("rev", revision)
                       });

            var content = new ByteArrayContent(contentBytes);
            content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            return SendJsonAsync<CouchDbOkResponse>(HttpMethod.Put, path, content, cancellationToken);
        }

        public async Task<(byte[] ContentBytes, string ContentType)> GetAttachmentAsync(
            string databaseName,
            string documentId,
            string attachmentName,
            CancellationToken cancellationToken = default)
        {
            var path = BuildDocumentPath(databaseName, documentId)
                       + "/"
                       + EncodePath(attachmentName);

            using var req = new HttpRequestMessage(HttpMethod.Get, path);
            req.Version = HttpVersion.Version11;
            req.VersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            req.Headers.ExpectContinue = false;

            using var resp = await _http.SendAsync(req, cancellationToken).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode)
            {
                var body = resp.Content == null ? null : await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                var message = $"CouchDB request failed ({(int)resp.StatusCode} {resp.ReasonPhrase}): GET {path}.";
                throw new CouchDbException(message, resp.StatusCode, body);
            }

            var bytes = await resp.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
            var ct = resp.Content.Headers.ContentType?.ToString();
            return (bytes, ct);
        }

        public async Task<CouchDbOkResponse> DeleteAttachmentAsync(
            string databaseName,
            string documentId,
            string attachmentName,
            string revision,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(revision)) throw new ArgumentException("Revision is required to delete an attachment.", nameof(revision));

            var path = BuildDocumentPath(databaseName, documentId)
                       + "/"
                       + EncodePath(attachmentName)
                       + QueryString.Build(new[]
                       {
                           new KeyValuePair<string, string>("rev", revision)
                       });

            return await SendJsonAsync<CouchDbOkResponse>(HttpMethod.Delete, path, content: null, cancellationToken).ConfigureAwait(false);
        }

        public Task<CouchDbOkResponse> PutRawJsonAsync(string databaseName, string documentId, string json, CancellationToken cancellationToken = default)
        {
            if (json == null) throw new ArgumentNullException(nameof(json));
            var path = BuildDocumentPath(databaseName, documentId);
            return SendJsonAsync<CouchDbOkResponse>(HttpMethod.Put, path, new StringContent(json, Encoding.UTF8, "application/json"), cancellationToken);
        }

        public async Task<CouchDbOkResponse> PostDocumentAsync(string databaseName, object document, CancellationToken cancellationToken = default)
        {
            var path = "/" + EncodePath(databaseName);
            return await SendJsonAsync<CouchDbOkResponse>(HttpMethod.Post, path, SerializeJson(document), cancellationToken).ConfigureAwait(false);
        }

        public async Task<bool> DeleteDocumentAsync(string databaseName, string documentId, string revision, CancellationToken cancellationToken = default)
        {
            var path = BuildDocumentPath(databaseName, documentId) + QueryString.Build(new[]
            {
                new KeyValuePair<string, string>("rev", revision)
            });

            var resp = await SendAsync(HttpMethod.Delete, path, content: null, cancellationToken).ConfigureAwait(false);
            return resp.StatusCode == HttpStatusCode.OK || resp.StatusCode == HttpStatusCode.Accepted;
        }

        public Task<ServerResponse> GetDesignListAsync(
            string databaseName,
            string designDocName,
            string listName,
            string viewName,
            IEnumerable<KeyValuePair<string, string>> parameters = null,
            CancellationToken cancellationToken = default)
        {
            var path = "/" + EncodePath(databaseName)
                       + "/_design/" + EncodePath(designDocName)
                       + "/_list/" + EncodePath(listName)
                       + "/" + EncodePath(viewName)
                       + QueryString.Build(parameters);
            return SendAsync(HttpMethod.Get, path, content: null, cancellationToken);
        }

        public Task<ServerResponse> GetDesignSearchAsync(
            string databaseName,
            string designDocName,
            string indexName,
            IEnumerable<KeyValuePair<string, string>> parameters = null,
            CancellationToken cancellationToken = default)
        {
            var path = "/" + EncodePath(databaseName)
                       + "/_design/" + EncodePath(designDocName)
                       + "/_search/" + EncodePath(indexName)
                       + QueryString.Build(parameters);
            return SendAsync(HttpMethod.Get, path, content: null, cancellationToken);
        }

        public Task<ViewResult<TRow>> GetDesignViewAsync<TRow>(
            string databaseName,
            string designDocName,
            string viewName,
            IEnumerable<KeyValuePair<string, string>> parameters = null,
            CancellationToken cancellationToken = default)
        {
            var path = "/" + EncodePath(databaseName)
                       + "/_design/" + EncodePath(designDocName)
                       + "/_view/" + EncodePath(viewName)
                       + QueryString.Build(parameters);
            return SendJsonAsync<ViewResult<TRow>>(HttpMethod.Get, path, content: null, cancellationToken);
        }

        public Task<ChangesResult<TDoc>> GetChangesAsync<TDoc>(
            string databaseName,
            IEnumerable<KeyValuePair<string, string>> parameters = null,
            CancellationToken cancellationToken = default)
        {
            var path = "/" + EncodePath(databaseName)
                       + "/_changes"
                       + QueryString.Build(parameters);
            return SendJsonAsync<ChangesResult<TDoc>>(HttpMethod.Get, path, content: null, cancellationToken);
        }

        public Task<MangoResult<TDoc>> FindAsync<TDoc>(string databaseName, JsonObject selector, int? limit = null, CancellationToken cancellationToken = default)
        {
            if (selector == null) throw new ArgumentNullException(nameof(selector));

            var body = new JsonObject
            {
                ["selector"] = selector
            };

            if (limit != null)
            {
                body["limit"] = limit.Value;
            }

            var path = "/" + EncodePath(databaseName) + "/_find";
            return SendJsonAsync<MangoResult<TDoc>>(HttpMethod.Post, path, SerializeJson(body), cancellationToken);
        }

        public Task<CouchDbOkResponse> CreateIndexAsync(string databaseName, JsonObject indexDefinition, string name = null, string ddoc = null, CancellationToken cancellationToken = default)
        {
            if (indexDefinition == null) throw new ArgumentNullException(nameof(indexDefinition));

            var body = new JsonObject
            {
                ["index"] = indexDefinition
            };

            if (!string.IsNullOrWhiteSpace(name))
            {
                body["name"] = name;
            }

            if (!string.IsNullOrWhiteSpace(ddoc))
            {
                body["ddoc"] = ddoc;
            }

            var path = "/" + EncodePath(databaseName) + "/_index";
            return SendJsonAsync<CouchDbOkResponse>(HttpMethod.Post, path, SerializeJson(body), cancellationToken);
        }

        public async Task<bool> CreateOrUpdateUserAsync(string username, string password, IEnumerable<string> roles = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username is required.", nameof(username));
            if (password == null) throw new ArgumentNullException(nameof(password));

            var id = "org.couchdb.user:" + username;
            var user = new CouchDbUserDocument
            {
                Id = id,
                Name = username,
                Password = password,
                Roles = roles == null ? new List<string>() : new List<string>(roles)
            };

            try
            {
                var existing = await SendJsonAsync<CouchDbUserDocument>(HttpMethod.Get, "/_users/" + EncodePath(id), content: null, cancellationToken)
                    .ConfigureAwait(false);
                user.Rev = existing.Rev;
            }
            catch (CouchDbException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                // ok - create
            }

            var resp = await SendJsonAsync<CouchDbOkResponse>(HttpMethod.Put, "/_users/" + EncodePath(id), SerializeJson(user), cancellationToken)
                .ConfigureAwait(false);

            return resp.Ok;
        }

        private async Task<ServerResponse> SendAsync(HttpMethod method, string path, HttpContent content, CancellationToken cancellationToken)
        {
            using var req = new HttpRequestMessage(method, path);
            req.Version = HttpVersion.Version11;
            req.VersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            req.Headers.ExpectContinue = false;
            if (content != null)
            {
                req.Content = content;
            }

            using var resp = await _http.SendAsync(req, cancellationToken).ConfigureAwait(false);
            var body = resp.Content == null ? null : await resp.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!resp.IsSuccessStatusCode)
            {
                var detail = string.IsNullOrWhiteSpace(body) ? "" : $" Response: {body}";
                if (detail.Length > 1000)
                {
                    detail = detail.Substring(0, 1000) + "...";
                }

                var message = $"CouchDB request failed ({(int)resp.StatusCode} {resp.ReasonPhrase}): {method} {path}.{detail}";
                throw new CouchDbException(message, resp.StatusCode, body);
            }

            return new ServerResponse
            {
                StatusCode = resp.StatusCode,
                ContentType = resp.Content?.Headers?.ContentType?.ToString(),
                Body = body
            };
        }

        private async Task<T> SendJsonAsync<T>(HttpMethod method, string path, HttpContent content, CancellationToken cancellationToken)
        {
            var sr = await SendAsync(method, path, content, cancellationToken).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(sr.Body))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(sr.Body, _json);
        }

        private HttpContent SerializeJson(object value)
        {
            var json = JsonSerializer.Serialize(value, _json);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            return content;
        }

        private static string EncodePath(string segment)
        {
            if (segment == null) throw new ArgumentNullException(nameof(segment));
            return Uri.EscapeDataString(segment);
        }

        private static string BuildDocumentPath(string databaseName, string documentId)
        {
            if (databaseName == null) throw new ArgumentNullException(nameof(databaseName));
            if (documentId == null) throw new ArgumentNullException(nameof(documentId));

            var db = EncodePath(databaseName);
            if (documentId.StartsWith("_design/", StringComparison.Ordinal))
            {
                var name = documentId.Substring("_design/".Length);
                return "/" + db + "/_design/" + EncodePath(name);
            }

            if (documentId.StartsWith("_local/", StringComparison.Ordinal))
            {
                var name = documentId.Substring("_local/".Length);
                return "/" + db + "/_local/" + EncodePath(name);
            }

            return "/" + db + "/" + EncodePath(documentId);
        }
    }

    public sealed class ServerResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public string ContentType { get; set; }
        public string Body { get; set; }
    }
}

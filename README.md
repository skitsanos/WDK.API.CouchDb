# WDK.API.CouchDb

Modern, async-first CouchDB client for .NET.

Designed for building apps that talk to CouchDB/Cloudant via the HTTP API, with integration tests that run against a local CouchDB instance.

## Features

- Async-first API built on `HttpClient`
- Document CRUD (create/read/update/delete)
- Views + list functions (`/_design/.../_view/...`, `/_design/.../_list/...`)
- Mango queries (`/_index`, `/_find`)
- Attachments (put/get/delete)
- Changes feed (`/_changes`, including `include_docs`)
- Helpful exceptions with status + response body

## Getting Started

Target framework: `net9.0`

```csharp
using WDK.API.CouchDb;
using System.Text.Json.Nodes;

using var client = CouchDbClient.CreateDefault(
    baseUrl: "http://127.0.0.1:5984/",
    username: "<username>",
    password: "<password>");

await client.CreateDatabaseAsync("exampledb");
await client.PutDocumentAsync("exampledb", "doc1", new JsonObject
{
    ["type"] = "demo",
    ["value"] = 1
});
```

## Examples

### Attachments

```csharp
var created = await client.PutDocumentAsync("exampledb", "doc-with-attach", new { type = "attachment" });

var put = await client.PutAttachmentAsync(
    databaseName: "exampledb",
    documentId: "doc-with-attach",
    attachmentName: "hello.txt",
    contentBytes: System.Text.Encoding.UTF8.GetBytes("hello"),
    contentType: "text/plain",
    revision: created.Rev);

var (bytes, contentType) = await client.GetAttachmentAsync("exampledb", "doc-with-attach", "hello.txt");
```

### Changes Feed

```csharp
var changes = await client.GetChangesAsync<JsonObject>(
    databaseName: "exampledb",
    parameters: new[]
    {
        new KeyValuePair<string, string>("since", "0"),
        new KeyValuePair<string, string>("include_docs", "true"),
        new KeyValuePair<string, string>("limit", "100")
    });
```

### View Query

```csharp
var result = await client.GetDesignViewAsync<JsonObject>(
    databaseName: "exampledb",
    designDocName: "MyDesignDoc",
    viewName: "byType",
    parameters: new[]
    {
        new KeyValuePair<string, string>("include_docs", "true"),
        new KeyValuePair<string, string>("limit", "50")
    });
```

## Tests

Integration tests run against a CouchDB instance you control.

```bash
dotnet test WDK.API.CouchDb.sln -c Release
```

Configure the test connection via environment variables:

```bash
export COUCHDB_URL="http://127.0.0.1:5984/"
export COUCHDB_USER="<username>"
export COUCHDB_PASS="<password>"
```

using System;
using System.Net.Http;
using System.Text.Json;

namespace WDK.API.CouchDb
{
    public sealed class CouchDbClientOptions
    {
        public Uri BaseUri { get; set; } = new Uri("http://localhost:5984/");

        public string Username { get; set; }

        public string Password { get; set; }

        public HttpClient HttpClient { get; set; }

        public JsonSerializerOptions Json { get; } = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            WriteIndented = false
        };

        public bool DisposeHttpClient { get; set; } = true;
    }
}

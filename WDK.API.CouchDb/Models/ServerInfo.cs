using System.Text.Json.Serialization;

namespace WDK.API.CouchDb.Models
{
    public sealed class ServerInfo
    {
        [JsonPropertyName("couchdb")]
        public string CouchDb { get; set; }

        [JsonPropertyName("version")]
        public string Version { get; set; }
    }
}

using System.Text.Json.Serialization;

namespace WDK.API.CouchDb.Models
{
    public sealed class CouchDbOkResponse
    {
        [JsonPropertyName("ok")]
        public bool Ok { get; set; }

        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("rev")]
        public string Rev { get; set; }

        [JsonPropertyName("error")]
        public string Error { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }
}

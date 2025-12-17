using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WDK.API.CouchDb.Models
{
    public sealed class CouchDbUserDocument
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; }

        [JsonPropertyName("_rev")]
        public string Rev { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; } = "user";

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("roles")]
        public List<string> Roles { get; set; } = new();

        [JsonPropertyName("password")]
        public string Password { get; set; }
    }
}

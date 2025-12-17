using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WDK.API.CouchDb.Models
{
    public sealed class MangoResult<TDoc>
    {
        [JsonPropertyName("docs")]
        public List<TDoc> Docs { get; set; } = new();

        [JsonPropertyName("warning")]
        public string Warning { get; set; }
    }
}

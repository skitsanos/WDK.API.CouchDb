using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WDK.API.CouchDb.Models
{
    public sealed class ViewResult<TRow>
    {
        [JsonPropertyName("total_rows")]
        public int? TotalRows { get; set; }

        [JsonPropertyName("offset")]
        public int? Offset { get; set; }

        [JsonPropertyName("rows")]
        public List<TRow> Rows { get; set; } = new();
    }
}

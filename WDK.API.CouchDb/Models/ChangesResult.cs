using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace WDK.API.CouchDb.Models
{
    public sealed class ChangesResult<TDoc>
    {
        [JsonPropertyName("results")]
        public List<ChangeRow<TDoc>> Results { get; set; } = new();

        [JsonPropertyName("last_seq")]
        public JsonNode LastSeq { get; set; }

        [JsonPropertyName("pending")]
        public int? Pending { get; set; }
    }

    public sealed class ChangeRow<TDoc>
    {
        [JsonPropertyName("seq")]
        public JsonNode Seq { get; set; }

        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("changes")]
        public List<ChangeLeaf> Changes { get; set; } = new();

        [JsonPropertyName("deleted")]
        public bool? Deleted { get; set; }

        [JsonPropertyName("doc")]
        public TDoc Doc { get; set; }
    }

    public sealed class ChangeLeaf
    {
        [JsonPropertyName("rev")]
        public string Rev { get; set; }
    }
}


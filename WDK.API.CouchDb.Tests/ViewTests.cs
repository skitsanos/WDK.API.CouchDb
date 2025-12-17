using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Xunit;

namespace WDK.API.CouchDb.Tests
{
    [Collection(CouchDbCollection.Name)]
    public sealed class ViewTests
    {
        private readonly CouchDbFixture _fx;

        public ViewTests(CouchDbFixture fx)
        {
            _fx = fx;
        }

        [Fact]
        public async Task Design_view_returns_rows_and_docs()
        {
            var ddocJson =
                "{\"language\":\"javascript\",\"views\":{\"byType\":{\"map\":\"function(doc){ if(doc.type){ emit(doc.type, null); } }\"}}}";

            await _fx.Client.PutRawJsonAsync(_fx.DatabaseName, "_design/TestViews", ddocJson);

            await _fx.Client.PutDocumentAsync(_fx.DatabaseName, "v1", new JsonObject { ["type"] = "lane", ["name"] = "A" });
            await _fx.Client.PutDocumentAsync(_fx.DatabaseName, "v2", new JsonObject { ["type"] = "lane", ["name"] = "B" });

            var result = await _fx.Client.GetDesignViewAsync<JsonObject>(_fx.DatabaseName, "TestViews", "byType",
                new List<KeyValuePair<string, string>>
                {
                    new("include_docs", "true"),
                    new("limit", "50")
                });

            Assert.True(result.Rows.Count >= 2);
            var hasDocs = result.Rows.Any(r => r["doc"] is JsonObject);
            Assert.True(hasDocs);
        }
    }
}


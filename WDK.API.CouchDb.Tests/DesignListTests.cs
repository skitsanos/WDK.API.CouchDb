using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Xunit;

namespace WDK.API.CouchDb.Tests
{
    [Collection(CouchDbCollection.Name)]
    public sealed class DesignListTests
    {
        private readonly CouchDbFixture _fx;

        public DesignListTests(CouchDbFixture fx)
        {
            _fx = fx;
        }

        [Fact]
        public async Task Design_list_returns_json_array()
        {
            var ddocJson = "{\"language\":\"javascript\",\"views\":{\"viewAll\":{\"map\":\"function(doc){ emit(doc._id, doc); }\"}},\"lists\":{\"listAll\":\"function(head, req) { start({headers: {'Content-Type':'application/json'}}); send('['); var row; var first=true; while(row=getRow()) { if(!first) send(','); first=false; send(toJSON(row.doc)); } send(']'); }\"}}";
            await _fx.Client.PutRawJsonAsync(_fx.DatabaseName, "_design/TransportLanes", ddocJson);

            await _fx.Client.PutDocumentAsync(_fx.DatabaseName, "a", new JsonObject { ["type"] = "lane", ["name"] = "A" });
            await _fx.Client.PutDocumentAsync(_fx.DatabaseName, "b", new JsonObject { ["type"] = "lane", ["name"] = "B" });

            var resp = await _fx.Client.GetDesignListAsync(
                databaseName: _fx.DatabaseName,
                designDocName: "TransportLanes",
                listName: "listAll",
                viewName: "viewAll",
                parameters: new List<KeyValuePair<string, string>>
                {
                    new("include_docs", "true"),
                    new("limit", "10")
                });

            var json = JsonNode.Parse(resp.Body) as JsonArray;
            Assert.NotNull(json);
            Assert.True(json.Count >= 2);
        }
    }
}

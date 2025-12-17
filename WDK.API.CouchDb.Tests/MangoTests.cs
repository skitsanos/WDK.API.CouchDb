using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Xunit;

namespace WDK.API.CouchDb.Tests
{
    [Collection(CouchDbCollection.Name)]
    public sealed class MangoTests
    {
        private readonly CouchDbFixture _fx;

        public MangoTests(CouchDbFixture fx)
        {
            _fx = fx;
        }

        [Fact]
        public async Task Mango_find_returns_docs()
        {
            await _fx.Client.CreateIndexAsync(_fx.DatabaseName, new JsonObject
            {
                ["fields"] = new JsonArray("type")
            }, name: "type_idx");

            await _fx.Client.PutDocumentAsync(_fx.DatabaseName, "m1", new JsonObject { ["type"] = "mango", ["value"] = 1 });
            await _fx.Client.PutDocumentAsync(_fx.DatabaseName, "m2", new JsonObject { ["type"] = "mango", ["value"] = 2 });

            var res = await _fx.Client.FindAsync<JsonObject>(_fx.DatabaseName, new JsonObject
            {
                ["type"] = "mango"
            }, limit: 10);

            Assert.True(res.Docs.Count >= 2);
        }
    }
}

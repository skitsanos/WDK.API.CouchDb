using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Xunit;

namespace WDK.API.CouchDb.Tests
{
    [Collection(CouchDbCollection.Name)]
    public sealed class ChangesTests
    {
        private readonly CouchDbFixture _fx;

        public ChangesTests(CouchDbFixture fx)
        {
            _fx = fx;
        }

        [Fact]
        public async Task Changes_feed_includes_created_documents()
        {
            await _fx.Client.PutDocumentAsync(_fx.DatabaseName, "c1", new JsonObject { ["type"] = "changes" });
            await _fx.Client.PutDocumentAsync(_fx.DatabaseName, "c2", new JsonObject { ["type"] = "changes" });

            var feed = await _fx.Client.GetChangesAsync<JsonObject>(_fx.DatabaseName, new List<KeyValuePair<string, string>>
            {
                new("since", "0"),
                new("include_docs", "true"),
                new("limit", "100")
            });

            var ids = feed.Results.Select(r => r.Id).ToHashSet();
            Assert.Contains("c1", ids);
            Assert.Contains("c2", ids);

            var c1 = feed.Results.First(r => r.Id == "c1");
            Assert.NotNull(c1.Doc);
            Assert.Equal("changes", c1.Doc["type"]?.GetValue<string>());
        }
    }
}


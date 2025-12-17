using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Xunit;

namespace WDK.API.CouchDb.Tests
{
    [Collection(CouchDbCollection.Name)]
    public sealed class CrudTests
    {
        private readonly CouchDbFixture _fx;

        public CrudTests(CouchDbFixture fx)
        {
            _fx = fx;
        }

        [Fact]
        public async Task PutGetUpdateDelete_document_works()
        {
            var docId = "doc1";

            var create = await _fx.Client.PutDocumentAsync(_fx.DatabaseName, docId, new JsonObject
            {
                ["type"] = "test",
                ["value"] = 1
            });

            Assert.True(create.Ok);
            Assert.Equal(docId, create.Id);
            Assert.False(string.IsNullOrWhiteSpace(create.Rev));

            var loaded = await _fx.Client.GetDocumentAsync(_fx.DatabaseName, docId);
            Assert.Equal("test", loaded["type"]?.GetValue<string>());
            Assert.Equal(1, loaded["value"]?.GetValue<int>());

            loaded["value"] = 2;
            var update = await _fx.Client.PutDocumentAsync(_fx.DatabaseName, docId, loaded);
            Assert.True(update.Ok);
            Assert.Equal(docId, update.Id);
            Assert.NotEqual(create.Rev, update.Rev);

            var deleted = await _fx.Client.DeleteDocumentAsync(_fx.DatabaseName, docId, update.Rev);
            Assert.True(deleted);
        }
    }
}

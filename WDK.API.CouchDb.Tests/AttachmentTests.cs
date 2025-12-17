using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Xunit;

namespace WDK.API.CouchDb.Tests
{
    [Collection(CouchDbCollection.Name)]
    public sealed class AttachmentTests
    {
        private readonly CouchDbFixture _fx;

        public AttachmentTests(CouchDbFixture fx)
        {
            _fx = fx;
        }

        [Fact]
        public async Task PutGetDelete_attachment_works()
        {
            var docId = "doc_with_attachment";
            var create = await _fx.Client.PutDocumentAsync(_fx.DatabaseName, docId, new JsonObject
            {
                ["type"] = "attachment_test"
            });

            var bytes = Encoding.UTF8.GetBytes("hello attachment");
            var put = await _fx.Client.PutAttachmentAsync(
                databaseName: _fx.DatabaseName,
                documentId: docId,
                attachmentName: "hello.txt",
                contentBytes: bytes,
                contentType: "text/plain",
                revision: create.Rev);

            Assert.True(put.Ok);
            Assert.False(string.IsNullOrWhiteSpace(put.Rev));

            var (downloaded, contentType) = await _fx.Client.GetAttachmentAsync(_fx.DatabaseName, docId, "hello.txt");
            Assert.Equal("text/plain", contentType);
            Assert.Equal("hello attachment", Encoding.UTF8.GetString(downloaded));

            var del = await _fx.Client.DeleteAttachmentAsync(_fx.DatabaseName, docId, "hello.txt", put.Rev);
            Assert.True(del.Ok);
        }
    }
}


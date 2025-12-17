using Xunit;

namespace WDK.API.CouchDb.Tests
{
    [CollectionDefinition(Name)]
    public sealed class CouchDbCollection : ICollectionFixture<CouchDbFixture>
    {
        public const string Name = "couchdb";
    }
}

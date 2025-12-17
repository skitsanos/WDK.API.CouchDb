using System;
using System.Threading.Tasks;
using Xunit;

namespace WDK.API.CouchDb.Tests
{
    public sealed class CouchDbFixture : IAsyncLifetime
    {
        public CouchDbClient Client { get; private set; }

        public string DatabaseName { get; } = "wdk_api_couchdb_v2_test_" + Guid.NewGuid().ToString("N");

        public async Task InitializeAsync()
        {
            Client = CouchDbClient.CreateDefault(TestConfig.CouchDbUrl, TestConfig.CouchDbUser, TestConfig.CouchDbPass);
            await Client.CreateDatabaseAsync(DatabaseName);
        }

        public async Task DisposeAsync()
        {
            try
            {
                await Client.DeleteDatabaseAsync(DatabaseName);
            }
            finally
            {
                Client?.Dispose();
            }
        }
    }
}

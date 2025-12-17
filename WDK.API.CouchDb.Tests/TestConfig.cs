using System;

namespace WDK.API.CouchDb.Tests
{
    internal static class TestConfig
    {
        public static string CouchDbUrl => Environment.GetEnvironmentVariable("COUCHDB_URL") ?? "http://127.0.0.1:5984/";
        public static string CouchDbUser => Environment.GetEnvironmentVariable("COUCHDB_USER") ?? "admin";
        public static string CouchDbPass => Environment.GetEnvironmentVariable("COUCHDB_PASS") ?? "admin";
    }
}

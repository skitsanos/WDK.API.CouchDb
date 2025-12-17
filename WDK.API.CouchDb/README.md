# WDK.API.CouchDb

Async-first CouchDB client for modern .NET (rewrite).

## Quick start

```csharp
using WDK.API.CouchDb;

using var client = CouchDbClient.CreateDefault(
    baseUrl: "http://127.0.0.1:5984/",
    username: "<username>",
    password: "<password>");
await client.CreateDatabaseAsync("exampledb");

await client.PutDocumentAsync("exampledb", "doc1", new { type = "demo", value = 1 });
var doc = await client.GetDocumentAsync("exampledb", "doc1");
```

## Tests

Integration tests expect a local CouchDB (default `http://127.0.0.1:5984/`).

```bash
dotnet test WDK.API.CouchDb.sln -c Release
```

Configure test connection:

```bash
export COUCHDB_URL="http://127.0.0.1:5984/"
export COUCHDB_USER="<username>"
export COUCHDB_PASS="<password>"
```

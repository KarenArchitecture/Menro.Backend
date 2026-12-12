# Running Menro on .NET 10

Install a serviced .NET 10 SDK for development. For an IIS deployment, install the ASP.NET Core 10 Hosting Bundle. Railway uses the repository Dockerfile and listens on PORT (8080 by default). Preserve existing environment variables and the persistent media volume mounted at the application's wwwroot/media directory.

From the repository root:

    dotnet tool restore
    dotnet test tests/Menro.Food.Tests/Menro.Food.Tests.csproj -c Release
    dotnet publish Menro.Web/Menro.Web.csproj -c Release
    dotnet list Menro.sln package --vulnerable --include-transitive

No schema migration is included in this upgrade. Before deploying, start the application against a restored staging copy of the existing SQL Server database with the deployment's migration files. Check startup and seeding logs, sign in, place an order, verify the Redis-backed hub when enabled, and verify existing media URLs. The automated host test replaces database initialization and does not send SMS or charge a payment provider.

## Billable banner impressions

Run [the additive SQL script](sql/restaurant-ad-impressions.sql) against an existing
Menro database before releasing the API. If you manage schema through local EF
migrations, apply the local migration that creates this table instead. Keep the
SQL and EF schema changes on separate deployment paths so the table is created once.
Deploy the backend before the frontend.

The API issues a short-lived token when serving a per-view banner. The token is
bound to the authenticated account or a server-issued, HttpOnly guest cookie.
SQL Server records at most one billable view per visitor identity and campaign in
any rolling 24-hour period. The browser provides the visibility signal, so the
token verifies delivery, not human attention. Clearing a guest cookie creates a
new anonymous identity. A per-IP endpoint limit slows automated refresh loops,
but shared IPs are not used as a unique visitor key.

For multiple API replicas, share the ASP.NET Core Data Protection key ring and
application discriminator so any replica can validate tokens issued by another.

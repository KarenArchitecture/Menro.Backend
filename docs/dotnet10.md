# Running Menro on .NET 10

Install a serviced .NET 10 SDK for development. For an IIS deployment, install the ASP.NET Core 10 Hosting Bundle. Railway uses the repository Dockerfile and listens on PORT (8080 by default). Preserve existing environment variables and the persistent media volume mounted at the application's wwwroot/media directory.

From the repository root:

    dotnet tool restore
    dotnet test tests/Menro.Food.Tests/Menro.Food.Tests.csproj -c Release
    dotnet publish Menro.Web/Menro.Web.csproj -c Release
    dotnet list Menro.sln package --vulnerable --include-transitive

No schema migration is included in this upgrade. Before deploying, start the application against a restored staging copy of the existing SQL Server database with the deployment's migration files. Check startup and seeding logs, sign in, place an order, verify the Redis-backed hub when enabled, and verify existing media URLs. The automated host test replaces database initialization and does not send SMS or charge a payment provider.

# Local development setup

## API endpoints

The Kestrel endpoints for the `Project` launch profiles are configured in one place:

- `Menro.Web/appsettings.Development.json`
  - HTTPS: `https://localhost:15001`
  - HTTP: `http://localhost:5096`

The `http` and `https` Project profiles in `Menro.Web/Properties/launchSettings.json` intentionally do not define `applicationUrl`, so they cannot override the Kestrel endpoints above.

Media URLs in Development are generated from the active API request origin. The media provider therefore uses the actual scheme and port receiving the request; there is no second development BaseUrl to keep in sync. Production uses the explicit `MediaStorage:BaseUrl` value in `appsettings.Production.json`.

## Local secrets

JWT signing keys and SMS provider API keys must not be committed to source control. The Web project has a `UserSecretsId`; configure these values once on each developer machine.

Run the following in PowerShell from the repository root to generate a fresh development JWT key and store it locally:

```powershell
$project = ".\Menro.Web\Menro.Web.csproj"
$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$jwtSecret = [Convert]::ToBase64String($bytes)

dotnet user-secrets set "JwtSettings:Secret" $jwtSecret --project $project
dotnet user-secrets set "SmsSettings:ApiKey" "YOUR_DEVELOPMENT_SMS_API_KEY" --project $project
```

Replace the SMS placeholder with the development API key. User Secrets are stored outside the repository and override the corresponding appsettings values.

The previously committed development JWT key must be considered compromised because removing it from the current files does not remove it from Git history. Generate a new key as shown above. If that old key was ever used by any shared or production environment, rotate it there as well.

## Run and test

```powershell
dotnet run --project .\Menro.Web\Menro.Web.csproj --launch-profile https
dotnet test .\tests\Menro.Food.Tests\Menro.Food.Tests.csproj --configuration Release
```

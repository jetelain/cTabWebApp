# AGENTS.md

## Solution Layout

- `cTabWebApp.sln` — solution containing only:
  - `cTabWebApp/cTabWebApp.csproj` — ASP.NET Core (`net8.0`) web application (depends on `Arma3TacMapLibrary` NuGet package from NuGet.org)
  - `cTabWebAppTest/cTabWebAppTest.csproj` — xUnit (`net8.0`) unit tests
- `setup/` — Linux deployment scripts and configuration templates (`setup.sh`, `kestrel-ctab.service`, `apache2-http.conf`, placeholder `appsettings.Production.json`)

## Build Configurations

- `Debug` / `Release`: single-user standalone mode (no `CLOUD` define).
- `DebugCloud` / `ReleaseCloud`: multi-user cloud mode (`CLOUD` preprocessor constant enabled). Registers `PlayerStateService`, `ImageService`, `RecordingStorageService`, and `RecordingStorageCleanupService` instead of the single-user / no-op implementations.
- `cTabWebAppTest` maps both `DebugCloud`/`ReleaseCloud` solution configs to `Debug`/`Release` respectively.

## Iframe Embedding Constraint

`cTabWebApp` is designed to be embedded inside iframes (e.g. tactical map / mission portals).
- Keep cookie settings compatible with iframe/cross-site embedding (e.g. `SameSite=None; Secure` where required).
- Do **not** add `X-Frame-Options: DENY` / `SAMEORIGIN` or restrictive CSP `frame-ancestors` headers.

## Build & Test Commands

```bash
dotnet restore cTabWebApp.sln
dotnet build cTabWebApp.sln -c Release
dotnet build cTabWebApp.sln -c ReleaseCloud
dotnet test cTabWebApp.sln -c Release
```

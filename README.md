# cTabWebApp

Standalone web application and unit test suite for **cTab IRL**, spun off from [`jetelain/cTab`](https://github.com/jetelain/cTab).

- **Origin:** `jetelain/cTab` `master` @ `755ef7addc4738d476bddf4c824fc03e608ff768`
- **Dependency:** [`Arma3TacMapLibrary`](https://www.nuget.org/packages/Arma3TacMapLibrary) on NuGet.org
- **License:** MIT (see [LICENSE](LICENSE))

## Repository Layout

- `cTabWebApp/` — ASP.NET Core web application (`net8.0`)
- `cTabWebAppTest/` — xUnit test project (`net8.0`)
- `setup/` — Linux deployment baseline (`setup.sh`, systemd service, Apache2 config, placeholder `appsettings.Production.json`)

## Build Configurations

- `Debug` / `Release` — standalone single-user mode (`SinglePlayerStateService`, `NoImageService`, `NoRecordingStorageService`)
- `DebugCloud` / `ReleaseCloud` — multi-user cloud mode (defines `CLOUD`; enables `PlayerStateService`, `ImageService`, `RecordingStorageService`, `RecordingStorageCleanupService`)

## Build & Test

```bash
dotnet restore cTabWebApp.sln
dotnet build cTabWebApp.sln -c Release --no-restore
dotnet build cTabWebApp.sln -c ReleaseCloud --no-restore
dotnet test cTabWebApp.sln -c Release --no-build
```

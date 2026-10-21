# PersonRepository

PersonRepository is a local-first Team Directory application for keeping people, teams, skills, and notes organized.

## Features

- Search people by name, team, or skill.
- Sort the directory by name, team, skills, or latest note.
- Paginate the directory with five rows per page.
- Add and edit people and teams.
- Add and remove skills for a person.
- Edit recent notes directly in the person dialog.
- Store data locally in SQLite.
- Use an About dialog for release and project information.

## Technology

- .NET 10
- .NET MAUI Hybrid
- Blazor Web UI
- Entity Framework Core
- SQLite

## Local data storage

The application stores its data in a local SQLite database. The database location is configured through `appsettings.json`:

```json
{
  "DatabasePath": "personrepo.db"
}
```

Relative paths are resolved relative to the application directory. An absolute path can be used when a specific database location is required. Do not commit a real database or machine-specific `appsettings.json` to the repository.

## Build and run

Install Visual Studio with the .NET MAUI workload and the .NET 10 SDK.

```powershell
dotnet restore .\PersonRepository.slnx
dotnet build .\PersonRepository.slnx -c Release
```

Run the Windows target from Visual Studio, or use:

```powershell
dotnet run --project .\PersonRepository.csproj -f net10.0-windows10.0.19041.0
```

## Windows release build

The first release is intended to be distributed as a framework-dependent Windows x64 ZIP archive. The target machine must have a compatible .NET 10 desktop runtime installed. Publish the existing Windows target to a clean directory with:

```powershell
dotnet publish .\PersonRepository.csproj `
  -f net10.0-windows10.0.19041.0 `
  -c Release `
  --self-contained false `
  -o .\artifacts\release\windows-v0.1.0-no-rid
```

Create the ZIP after publishing:

```powershell
Compress-Archive `
  -Path .\artifacts\release\windows-v0.1.0-no-rid\* `
  -DestinationPath .\artifacts\release\PersonRepository-v0.1.0-windows-x64-framework-dependent.zip `
  -Force
```

Before distributing the ZIP, stop the running app, publish to a clean output directory, replace any machine-specific `appsettings.json` with the contents of `appsettings.example.json`, and include the complete output directory. The Windows project is currently configured as an unpackaged MAUI app; MSIX packaging and signing require a configured publisher identity and certificate.

## Contributing

Contributions and improvements are welcome. Please open an issue or pull request at:

<https://github.com/Gellifree/PersonRepository>

Contributor credit:

- Boglárka Mádli - UI/UX Designer
- Norbert Kovács - Medior Application Developer

## License

This project is licensed under the GNU General Public License v3.0. See [LICENSE](LICENSE).

# Desktop Recipe Organizer

Creates recipes with ingredients, steps, calories and food groups, supports scaling, deletion and filtering in UWP.

## Implemented behavior and limitations

Creates recipes with ingredients, steps, calories and food groups, supports scaling, deletion and filtering in UWP.

Recipes are held in memory; requires legacy Windows UWP development tools. Desktop UI interaction was not manually verified.

## Technology and architecture

- Language: C#.
- Framework: UWP / Windows XAML.
- Application type: Windows desktop application.
- Target framework(s): UAP (see project file).
- Build system: Visual Studio MSBuild.

The entry point and supporting classes implement the behavior directly; no separate backend is included.

Entry points: `App.xaml`, `App.xaml.cs`, `MainPage.xaml`.

## Important structure

- `Recipe_Prog_Application.csproj`
- `Recipe_Prog_Application.sln`
- `Models/`
- `Util/`
- `Assets/`

## Prerequisites and setup

Install Visual Studio 2022 with the UWP workload and the Windows SDK specified in the project. Windows is required. Clone the repository and run commands from its root.

### Restore dependencies

```powershell
MSBuild "Recipe_Prog_Application.csproj" -t:Restore
```

Declared dependencies:

Only framework-provided libraries are declared.

### Build

```powershell
MSBuild "Recipe_Prog_Application.csproj" -restore -p:AppxPackageSigningEnabled=false
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

Open the supplied solution in Visual Studio, select x86 and Local Machine, then Start Debugging.

## Environment and local configuration

No required environment variables are read by the implemented code.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

## Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.

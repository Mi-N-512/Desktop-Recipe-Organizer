<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/banner-dark.png">
    <img src="docs/images/banner-light.png" width="820" alt="Recipe Organizer: Creates recipes with ingredients, steps, calories and food groups, supports scaling, deletion and filtering in UWP.">
  </picture>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-512bd4?logo=dotnet&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/UWP-6e7681" alt="UWP">
</p>

<p align="center">
  <a href="#see-it-in-action">See it in action</a> ·
  <a href="#main-features">Features</a> ·
  <a href="#build-and-run">Build and run</a>
</p>

Creates recipes with ingredients, steps, calories and food groups, supports scaling, deletion and filtering in UWP.

## See it in action

<p align="center">
  <img src="docs/images/demo.webp" width="760" alt="Animated walkthrough of the screens shown below">
</p>

<table>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/start.png" width="400" alt="Start: Build a recipe on the left; find, scale, delete and filter on the right."></td>
    <td align="center" width="50%"><img src="docs/screenshots/fill.png" width="400" alt="Add ingredients: Name, quantity, unit, calories and food group."></td>
  </tr>
  <tr>
    <td align="center"><b>Start.</b> Build a recipe on the left; find, scale, delete and filter on the right.</td>
    <td align="center"><b>Add ingredients.</b> Name, quantity, unit, calories and food group.</td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/saved.png" width="400" alt="Save: The finished recipe with its total calories."></td>
    <td align="center" width="50%"><img src="docs/screenshots/show.png" width="400" alt="Open a recipe: Type its name to see it again. Saved recipes are listed at the bottom."></td>
  </tr>
  <tr>
    <td align="center"><b>Save.</b> The finished recipe with its total calories.</td>
    <td align="center"><b>Open a recipe.</b> Type its name to see it again. Saved recipes are listed at the bottom.</td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/scaled.png" width="400" alt="Scale it: A doubled copy, saved as its own recipe. The amounts double, but the calories stay the same."></td>
    <td align="center" width="50%"><img src="docs/screenshots/filter.png" width="400" alt="Filter: Find recipes by ingredient, food group or calories."></td>
  </tr>
  <tr>
    <td align="center"><b>Scale it.</b> A doubled copy, saved as its own recipe. The amounts double, but the calories stay the same.</td>
    <td align="center"><b>Filter.</b> Find recipes by ingredient, food group or calories.</td>
  </tr>
</table>

<details>
<summary><b>About these pictures</b></summary>

- The pictures come from the real program, run on a separate hidden desktop with sample input.
- The app's own page and code were run in a small test window, because installing a UWP app needs Windows Developer Mode. The message boxes are drawn by that test window, so they may look slightly different in the installed app.
- The recipes are made up.

</details>

## Main features

Creates recipes with ingredients, steps, calories and food groups, supports scaling, deletion and filtering in UWP.

Recipes are held in memory; requires legacy Windows UWP development tools.

## Build and run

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

<details>
<summary><b>Technical notes</b></summary>

### Technology and architecture

- Language: C#.
- Framework: UWP / Windows XAML.
- Application type: Windows desktop application.
- Target framework(s): UAP (see project file).
- Build system: Visual Studio MSBuild.

The entry point and supporting classes implement the behavior directly; no separate backend is included.

Entry points: `App.xaml`, `App.xaml.cs`, `MainPage.xaml`.

### Important structure

- `Recipe_Prog_Application.csproj`
- `Recipe_Prog_Application.sln`
- `Models/`
- `Util/`
- `Assets/`

### Environment and local configuration

No required environment variables are read by the implemented code.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

### Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

### Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

### Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.

</details>

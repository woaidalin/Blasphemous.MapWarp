# Map Warp

`Map Warp` is a Blasphemous 1 Mod built with ModdingAPI. It shows the room code of the room under the map cursor and teleports there on demand. The root project contains the Mod, the adjacent Automated Test Project verifies its metadata without starting the game, and a Verification Mod project can provide manual in-game checks when it is present.

## Features

- **Room code on the map.** While the map is open, the code of the room under the cursor (`D08Z01S01`, for example) is shown in the map header.
- **Teleport to the selected room.** Hold `Ctrl` and press the submit key (Enter by default) on the map to load that room immediately.
- **Vanilla behaviour is preserved.** Without `Ctrl`, the submit key still places map marks exactly as it does in the base game.
- **Whole map is selectable.** Opening the map temporarily reveals every cell so unexplored rooms can be picked. The reveal is reverted before the map closes, so the save file keeps the real exploration progress and the completion percentage stays correct.
- **No checkpoint side effects.** The teleport uses the level's own `DEBUG_Start Point` (falling back to the level's first Prie Dieu), so the Prie Dieu checkpoint stored in the save file is left untouched.

## Usage

1. Start the game and open the map (`MAP`, or the map entry in the pause menu).
2. Move the cursor with the D-pad or arrow keys; the room code follows the cursor.
3. Hold `Ctrl` and press the submit key to warp to that room.

## Requirements

### Development prerequisites

- Windows
- .NET SDK 10
- Git and an authenticated GitHub remote with permission to push release tags

Verify the SDK in PowerShell:

```powershell
dotnet --version
```

The first version number must be `10`.

### In-game testing prerequisites

- Blasphemous 1
- BepInEx installed for Blasphemous 1
- Blasphemous ModdingAPI 3.0.1

These requirements apply only to manual in-game testing. The Automated Test Project does not require Blasphemous, Unity, or BepInEx.

## Build and test

Run these commands from the repository root in order:

```powershell
dotnet restore Blasphemous.MapWarp.sln
dotnet build Blasphemous.MapWarp.sln --no-restore
dotnet test Blasphemous.MapWarp.sln --no-build
```

The Automated Test Project is a `net48` xUnit project that references the real `net35` Mod assembly.

The formatting helper changes tracked source files, so review and commit any resulting changes deliberately:

```powershell
.\dotnet_format.bat
```

It restores the solution before applying whitespace and style fixes. Pass a solution or project path as its first argument when more than one exists.

CI formatting verification is read-only validation and fails when it would change files. Run these commands after restore:

```powershell
dotnet format whitespace Blasphemous.MapWarp.sln --no-restore --verify-no-changes
dotnet format style Blasphemous.MapWarp.sln --no-restore --severity warn --verify-no-changes
```

## Development deployment

Development deployment is opt-in and is disabled by default. To copy the Mod into an existing game Modding folder, provide both deployment properties and quote the folder path:

```powershell
dotnet build Blasphemous.MapWarp.sln -p:DeployToGame=true -p:DevFolder="C:\path\to\Blasphemous\Modding"
```

The target Modding folder must already exist. Files are copied only when deployment is enabled, a path is provided, and the target folder exists; otherwise the build can succeed without copying anything.

After the build, visually confirm that `plugins/MapWarp.dll` and the expected resources are present under the target folder. A successful command does not by itself prove that deployment copied the current artifacts.

## Resources and Mod Package

Place resources for the Mod under `resources/`; every file under `resources/` is packaged with its path relative to that directory, including `.gitkeep` when `resources/` is otherwise empty.

A build of the main solution creates the Mod Package at `publish/MapWarp.zip`. The package contains `plugins/MapWarp.dll` as the Mod entry assembly and the resource files with their relative directory layout preserved. Automated Test Project outputs are not included. Dependency DLLs are not included.

CI releases the same `publish/MapWarp.zip` package that the documented local build produces.

## Verification Mod

If `Blasphemous.MapWarp.TestMod/Blasphemous.MapWarp.TestMod.csproj` exists, `Blasphemous.MapWarp.TestMod` is a separate `net35` project. Building the main solution also creates its archive at `Blasphemous.MapWarp.TestMod/publish/Blasphemous.MapWarp.TestMod.zip`. That archive contains both `plugins/Blasphemous.MapWarp.TestMod.dll` and `plugins/MapWarp.dll`.

To check in game, close Blasphemous, extract the Verification Mod archive into the game Modding folder, start the game, and look for `STARTUP_READY` in the BepInEx output. This startup check is manual in-game verification; the Automated Test Project does not prove that the game loads, links, or runs either plugin.

No Verification Mod directory is expected when that project file is absent.

## CI and releases

Validation is defined by the local [Build workflow](.github/workflows/build.yml), and tag handling is defined by the [Release workflow](.github/workflows/release.yml).

Validation runs on Windows with .NET 10 for pull requests targeting `main` and pushes to `main`. It restores the solution, builds in Release with game deployment disabled, runs tests, performs the read-only formatting verification above, and enforces CRLF line endings for tracked C# files.

An eligible SemVer tag, with or without a leading `v`, must point to a commit reachable from remote `main`. From a local `main` branch containing the target commit, publish that branch first, create the tag, and push the tag:

```powershell
git push origin main
git tag 1.2.3
git push origin 1.2.3
```

An eligible tag creates a draft release. If that tag already has a draft, the workflow replaces the asset in an existing draft. An already published release is refused. The draft contains only the main Mod Package. The optional NuGet and Discord integrations emit a warning and skip when their configuration is missing.

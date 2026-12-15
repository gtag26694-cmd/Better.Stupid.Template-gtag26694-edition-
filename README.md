# Eclipse Hyperion

**Eclipse Hyperion** is a purple-and-black Gorilla Tag menu project based on the Better Stupid Template.

## Current implementation

- Eclipse Hyperion plugin name, identifier, description, and version.
- Deep black/purple menu background with violet button accents.
- Floating view-relative panel with an Eclipse-ring title treatment.
- Home and About pages.
- Local settings for menu hand, notifications, FPS display, and the standard disconnect button.
- Q keyboard shortcut and the template's controller menu input.
- The plugin loads only the menu update patch; unrelated template Harmony patches are not activated.

## Scope and safety

This branch is focused on menu presentation and local quality-of-life controls. It intentionally does not expose movement advantages, player targeting, report evasion, anti-cheat bypasses, or network manipulation. The original template source files may still exist in the repository, but they are not listed as active menu options.

Use mods only where permitted by the game and community rules.

## Build notes

The project targets the game and BepInEx assemblies installed on the build computer. `Directory.Build.props` currently points to:

```
C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag
```

Open `StupidTemplate.sln` in Visual Studio with the required .NET SDK and game/BepInEx dependencies available, then build the project. The resulting DLL has **not yet been compiled or tested in-game**. A successful source update is not proof that the plugin builds or runs.

## Development branch

Active work is on `eclipse-hyperion`. The original `master` branch is left unchanged.
# Eclipse Hyperion

**Eclipse Hyperion** is a purple-and-black Gorilla Tag menu project based on the Better Stupid Template.

## Current implementation

- Eclipse Hyperion plugin name, identifier, description, and version.
- Floating view-relative menu with an Eclipse-ring title treatment.
- Hold **Q** on desktop to show the menu; release to hide it.
- Existing controller input for the VR menu.
- Home, Settings, Appearance, and About pages.
- Appearance options for Eclipse Purple, Midnight Blue, and Crimson Night themes.
- Menu opening animation choices: Soft Pop, Quick Pop, and Off.
- Font selection from fonts currently loaded by the game.
- English and Spanish (Español) menu button labels.
- Local settings for menu hand, notifications, FPS display, and the standard disconnect button.
- Only the menu and appearance patches are activated; unrelated template patches are not enabled.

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

## Download

[**Download the Eclipse Hyperion source ZIP**](https://github.com/gtag26694-cmd/Better.Stupid.Template-gtag26694-edition-/archive/refs/heads/eclipse-hyperion.zip)

This downloads a ZIP snapshot of the `eclipse-hyperion` branch. It contains the project source files, not a compiled or ready-to-run plugin.

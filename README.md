# Eclipse Hyperion

**Eclipse Hyperion 1.1.0** is a purple-and-black Gorilla Tag menu project based on the Better Stupid Template.

## Menu

Eclipse Hyperion uses a **floating rectangular 3D panel**. It is not a ring menu.

- Hold **Q** on desktop to show the menu; release Q to hide it.
- In VR, hold **Y on the left controller** to show the menu; release to hide it.
- On desktop, use the mouse to click menu buttons.
- In VR, point the selected hand's menu pointer at a button to select it.
- The menu includes Home, Settings, Appearance, and About pages.
- Page labels show the current section and page count.

## Settings and appearance

- Choose which hand positions the VR menu.
- Toggle local notifications and the FPS counter.
- Show or hide the standard disconnect button.
- Choose Eclipse Purple, Midnight Blue, or Crimson Night.
- Cycle through fonts already loaded by the game.
- Choose Soft Pop, Quick Pop, or no opening animation.
- Switch menu labels between English and Spanish.
- Menu and appearance preferences are saved locally with Unity PlayerPrefs.

## Scope

This branch focuses on the menu interface and local presentation/quality-of-life settings. It does not enable movement advantages, player targeting, report evasion, anti-cheat bypasses, or network manipulation. Other template source files may remain in the repository, but the plugin entry point only activates the menu and its appearance patch.

Use mods only where permitted by the game and community rules.

## Build requirements

- Visual Studio with the **.NET desktop development** workload.
- A .NET SDK capable of targeting **.NET Standard 2.1** (the project uses the SDK-style project format).
- Gorilla Tag installed on the build computer.
- BepInEx installed for Gorilla Tag.

The project references the game's managed assemblies and BepInEx assemblies directly. `Directory.Build.props` currently expects the Steam install at:

```
C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag
```

If Gorilla Tag is installed somewhere else, update `GamePath` in `Directory.Build.props` before building.

## Build steps

1. Open `StupidTemplate.sln` in Visual Studio.
2. Allow NuGet package restore to finish.
3. Select **Release** and **Any CPU**.
4. Build the solution.
5. If the configured game and BepInEx paths are correct, the build target copies the resulting plugin DLL into `BepInEx\plugins`.

The expected output is under `bin\Release\netstandard2.1\`. The source has been updated, but this revision has **not yet been compiled or tested in-game**. A successful GitHub commit is not proof that the plugin builds or runs.

## Development branch

Active work is on `eclipse-hyperion`. The original `master` branch is left unchanged.

## Download

[**Download the Eclipse Hyperion source ZIP**](https://github.com/gtag26694-cmd/Better.Stupid.Template-gtag26694-edition-/archive/refs/heads/eclipse-hyperion.zip)

This ZIP contains the project source files, not a precompiled plugin DLL.

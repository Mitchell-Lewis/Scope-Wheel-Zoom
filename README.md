# Thagomizer-ScopeWheelZoom

Use the mouse wheel to adjust magnification while aiming through a native continuously adjustable scope, without changing your character's movement speed.

## Requirements

- SPT 4.1.6 with EFT 0.16.9.5.40743.
- The BepInEx client mod loader included with SPT.
- An optic that supports the game's native continuous magnification adjustment.

This is a client mod. It does not require SPT-Telemetry, EngineFixes, or a server mod. Other game/SPT versions have not been validated.

## Installation

1. Close Escape from Tarkov.
2. Extract this ZIP to a temporary folder.
3. Copy the extracted `BepInEx` folder into your SPT game folder: the folder containing `EscapeFromTarkov.exe`.
4. Allow the folders to merge. If upgrading this mod, replace its existing DLL.
5. Confirm the installed file is at:

   `BepInEx/plugins/ScopeWheelZoom/ScopeWheelZoom.dll`

6. Start the game normally through your SPT launcher.

Do not install this in `SPT/user/mods` or the launcher/runtime folder. Windows and Linux/Wine use the same relative installation path. Avoid keeping multiple copies of the plugin DLL under `BepInEx/plugins`.

## Controls

- Aim through a supported scope in first person.
- Scroll up to increase magnification; scroll down to decrease it.
- Alt is not required with the default settings. Alt+wheel also works.
- Movement speed is protected while adjusting the scope, including at its zoom limits.
- Stop aiming to use the normal wheel movement-speed controls again.

The mod leaves Ctrl+wheel, R+wheel and C+wheel combinations to the game. It also leaves normal input in place when the inventory is open, the cursor is visible, or the game is unfocused. Existing non-wheel scope controls are retained.

## Configuration

After the first launch, settings are stored in:

`BepInEx/config/com.thagomizer.scopewheelzoom.cfg`

If you have an F12 configuration manager installed, open it and select **Thagomizer-ScopeWheelZoom**. Otherwise, close the game and edit the configuration file with a text editor.

| Setting | Default | Purpose |
| --- | --- | --- |
| Enabled | true | Enable or disable the mod. |
| Invert wheel | false | Reverse the wheel's zoom direction. |
| Require Alt | false | Require Alt+wheel instead of wheel alone. |
| Zoom speed multiplier | 1 | Multiply the game's optic sensitivity; range 0.1–5. |

No configuration file is included in this package, so installation preserves existing settings.

## Supported sights and compatibility

The mod uses the currently selected optic's native continuous zoom handler. It does not add continuous adjustment to fixed scopes or sights that only switch between preset magnifications. Third-party optics must expose the same native adjustable-optic data and zoom handler.

The functional fix was confirmed in game with a SIG Tango6T 1–6x on the initial test installation running Linux/Wine. The 1.0.5 cleanup passed 24 offline input-policy checks; every optic and mod combination has not been tested. Windows runtime behavior has not been independently tested. Mods that change scope zoom or mouse-wheel input may conflict. Fika multiplayer compatibility has not been independently validated.

## Troubleshooting

If scrolling still changes walking speed while scoped:

1. Check that the optic supports native continuous zoom, rather than only preset magnification switching.
2. Check that **Enabled** is true and **Require Alt** matches the controls you intend to use.
3. Check for duplicate copies of this DLL and other mods that override scope or wheel input.
4. Read `BepInEx/LogOutput.log`. A successful load includes `Thagomizer-ScopeWheelZoom 1.0.5 loaded`.

Routine wheel diagnostic logging has been removed. Startup confirmation and error reporting remain. If a runtime error occurs, the mod disables its handling for that session and restores vanilla input behavior.

For a bug report, include your SPT/EFT versions, optic name, relevant configuration, other input/scope mods, and the relevant log excerpt. Remove personal information before sharing logs.

## Updating or uninstalling

Close the game before replacing or removing the DLL.

To update, replace `BepInEx/plugins/ScopeWheelZoom/ScopeWheelZoom.dll` with the new version. Existing configuration is retained.

To uninstall, delete the `BepInEx/plugins/ScopeWheelZoom` folder. Optionally delete `BepInEx/config/com.thagomizer.scopewheelzoom.cfg` to discard its settings.

## Build on Linux with Mono

Build requirements: Python 3, Mono's `mcs` compiler, .NET Framework 4.7.2 reference assemblies, and your own SPT 4.1.6 / EFT 0.16.9.5.40743 installation. These are development requirements, not additional requirements for players using the compiled mod.

From this directory, run:

```bash
python3 build.py --spt-root "/path/to/SPT" --test
```

If your Mono netstandard facade is elsewhere, supply `--netstandard /path/to/netstandard.dll`.

The result is `build/ScopeWheelZoom.dll`. The script does not install it or edit your game. With the game closed, copy the DLL to `BepInEx/plugins/ScopeWheelZoom/ScopeWheelZoom.dll` under your SPT installation.

Game, Unity, BepInEx, and Harmony assemblies are referenced from your installation and are not included in this source archive. The build helper was tested on Linux; a Windows build workflow is not provided.

## Validation

The tests exercise the compiled plugin's input policy. They do not launch Unity or prove compatibility with every optic or mod combination.

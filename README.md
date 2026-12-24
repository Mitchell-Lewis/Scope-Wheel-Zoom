# Scope-Wheel-Zoom
Variable Zoom without changing movement speed - SPT 4.1.6

This mod allows you to change the zoom on scopes with continuously adjustable zoom using the mouse wheel without changing you movement speed.
Just aim down sight and scroll to change zoom.

# Scope Wheel Zoom 1.0.4 — source

This package contains the exact C# source used for the installed 1.0.4 release.

- `Plugin.cs`: BepInEx configuration, scope detection, and Harmony input hooks.
- `Policy.cs`: input eligibility and zoom calculation.
- `Tests.cs`: 24 input-policy checks.
- `build.py`: portable-path version of the Mono build helper.
- `MOD-README.md`: installation, controls, compatibility, and troubleshooting.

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

The tests exercise the compiled plugin's input policy. They do not launch Unity or prove compatibility with every optic or mod combination. Version 1.0.3's input behavior was confirmed in game; 1.0.4 removes diagnostics while retaining that behavior.

# Portal Placement Preview

![Gameplay demonstration of red and green portal placement indicators](portal-demo.gif)

**Stop guessing where to build your next teleport portal!**

A lightweight quality-of-life mod for Kingdom Two Crowns, tested with the Pharaoh Lands DLC.

## Features

- 🟢 Green ring — estimated valid portal placement.
- 🔴 Red ring — estimated invalid portal placement.
- Real-time feedback while selecting your teleport destination.
- Original ring size, shape and animations preserved.
- No additional menus or hotkeys.
- No changes to construction rules.

## Requirements

- Kingdom Two Crowns on Windows x64.
- [BepInEx 6 IL2CPP build 793](https://builds.bepinex.dev/projects/bepinex_be).
- [Compatible Cpp2IL fix patch](https://www.nexusmods.com/kingdomtwocrowns/mods/74) for the tested game version.

## Installation

Once a compiled release is available, place `PortalPlacementPreview.dll` in `BepInEx/plugins/PortalPlacementPreview/` inside your game directory. Launch the game and use a teleport portal.

## Build from source

Install BepInEx and its compatibility patch, then launch the game once to generate the interop assemblies. Install .NET SDK 6 or later. Run from the repository root:

```powershell
dotnet build Source/PortalPreview.csproj -c Release '-p:GamePath=C:\Games\Kingdom Two Crowns' -o Build
```

Adjust GamePath to match your installation. Copy only the resulting PortalPlacementPreview.dll to the plugin directory.

## Compatibility and limitations

Experimental v0.1.0 beta. Tested with Pharaoh Lands (Unity 6000.3.8f1). Other DLCs and multiplayer are unverified. The placement check is heuristic; the game's actual construction rules remain authoritative.

## Uninstallation

Remove PortalPlacementPreview.dll from the BepInEx plugins directory.

## Credits

Thanks to the BepInEx, Harmony, Il2CppInterop and Cpp2IL developers.

## License

MIT.

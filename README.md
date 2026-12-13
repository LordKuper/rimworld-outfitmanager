# rimworld-outfitmanager

[![RimWorld 1.6 and 1.7](https://img.shields.io/badge/RimWorld-1.6%20%7C%201.7-green.svg)](https://rimworldgame.com/)
[![License: CC BY-NC-SA 4.0](https://img.shields.io/badge/License-CC%20BY--NC--SA%204.0-blue.svg)](https://creativecommons.org/licenses/by-nc-sa/4.0/)

Outfit Manager adds a work-type score to RimWorld's apparel selection so colonists prefer clothing suited to their assigned work.

## Install

Enable versions of [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) and [LordKuper.Common](https://steamcommunity.com/sharedfiles/filedetails/?id=3531352422) that match your game version. Load Harmony first, then LordKuper.Common, then Outfit Manager. RimWorld loads the matching `1.6` or `1.7` folder.

For RimWorld 1.7, if your Workshop copy of LordKuper.Common only supports earlier versions, use the `About` and `1.7` folders from the [upstream repository](https://github.com/LordKuper/rimworld-common) in a single `Mods/LordKuper.Common` folder. Enable that copy in RimWorld.

## Build for RimWorld 1.7

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). In PowerShell, set `RIMWORLD_DIR` to the RimWorld 1.7 installation containing `Assembly-CSharp.dll`, `UnityStubs.dll` and `Waylith.dll`. Set `LORDKUPER_COMMON_DIR` to the upstream folder containing `1.7/Assemblies/LordKuper.Common.dll`.

```powershell
$env:RIMWORLD_DIR = 'C:\Games\RimWorld'
$env:LORDKUPER_COMMON_DIR = 'C:\Projects\rimworld-common'
dotnet build Source/OutfitManager.slnx -c Debug
dotnet build Source/OutfitManager.slnx -c Release
```

Run the commands from the repository root with your own paths. Both configurations write to `1.7/Assemblies`, so build the configuration you want to use last.

## License

Assets are licensed under [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/).

# SPT Leaderboard v2 — Client Plugin

BepInEx client plugin for [SPT (Single Player Tarkov)](https://www.sp-tarkov.com/) that collects player statistics, raid data, and profile information for the SPT Leaderboard v2 system. Sends data to the PHP backend for ranking and display.

## What Changed (v2 Modernization)

Forked from [SPT-Leaderboard/Client](https://github.com/SPT-Leaderboard/Client) and modernized:

- **SDK-style .csproj** — migrated from legacy .NET Framework 4.7.2 to `netstandard2.1` with NuGet-based BepInEx
- **Namespace renamed** — `SPTLeaderboard` → `SPTLeaderboardV2Client`
- **New GUID** — `com.sptleaderboard.v2.client`
- **Data paths** — `SPT-Leaderboard` → `SPT-Leaderboard-v2` (with automatic migration from v1 token)
- **Bug fixes:**
  - `ConsoleScreenPatch`: Fixed logic condition (`||` → `&&`) that caused the patch to almost always trigger
  - `NetworkApiRequestModel`: Fixed hash dedup URL (`/v2/v2.php` → uses `GlobalData.ProfileUrl`) so success hashes actually record
  - `NetworkApiRequestModel`: Fixed retry log message ("five tries" → actual retry count)
  - `EncryptionModel`: Removed stray `$` prefix in string interpolation
  - `OnStartRaidPatch`: Added missing `PauseModInterop.OnRaidStart()` call
- **File-scoped namespaces** — modern C# style throughout all 60+ files
- **Removed legacy artifacts** — `.snk` strong naming, post-build PowerShell scripts, `Properties/AssemblyInfo.cs`, Beta config

## Installation

1. Build: `dotnet build -p:GamePath="D:/Games/SPT 2026"`
2. Copy output to `BepInEx/plugins/SPT-Leaderboard-v2/`

## Requirements

- SPT 4.0.5+
- BepInEx 5.x
- .NET SDK (build only, targets `netstandard2.1`)

## Credits

Original authors: **Harmony**, **Katrin0522**, **yuyui.moe**, **RuKira**

## License

MIT — see [LICENSE](LICENSE)

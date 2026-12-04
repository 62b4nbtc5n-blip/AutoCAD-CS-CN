# AutoCAD-CS — Simplified Chinese build (unofficial)

A rebuilt, localized edition of [mihonder/AutoCAD-CS](https://github.com/mihonder/AutoCAD-CS) v1.1.0:
Counter-Strike 1.6 played through AutoCAD's vector renderer on Dust 2, 5 vs 5 against bots.

> Fan prototype. Not a Valve or Autodesk product.

[中文](README.md) | [Русский (upstream)](README.upstream.ru.md)

## What this build changes

### 1. Simplified Chinese interface (all four modules)

- Press `L` in game: `1` Russian / `2` English / `3` Chinese
- Default language follows the system language; Chinese Windows starts in Chinese
- Covered: HUD, buy menu, difficulty, team menu, scoreboard, round results, kill feed, death and spectator screens, plan legend
- Chinese text uses the system font `simhei.ttf`, falling back to Microsoft YaHei and then SimSun
- Implemented as `src/Chinese.cs`, a translation table keyed by the English strings; unknown strings fall back to English

### 2. Team colours (classic)

| Side | Colour |
| --- | --- |
| Counter-Terrorists (CT, defenders) | blue `#2F7BD8` |
| Terrorists (T, attackers) | red `#D8453A` |

Colour follows the team, not friend/foe: you are red on T, and switching to CT with `M` turns you blue.
The draft (line-art) renderer that the plugin actually draws with has its own shading — silhouettes stay dark,
outlines brighten — so the two teams read instantly on black paper. Scoreboard headings and names, and the
spectator plan markers, use the same colours. See `src/TeamColors.cs`.

### 3. Unchanged

Map geometry, weapon stats, AI, hit detection, round rules and render coordinates are untouched.

## Compatibility

| AutoCAD | Module runtime | Autodesk API |
| --- | --- | --- |
| 2020 | .NET Framework 4.7 | 23.1 |
| 2021–2024 | .NET Framework 4.8 | 24.0 |
| 2025–2026 | .NET 8 | 25.0 |
| 2027 | .NET 10 | 26.0 |

Full AutoCAD on Windows x64. AutoCAD LT, macOS, 32-bit and third-party CAD (ZWCAD / GstarCAD / TArch) are not supported.

## Install

1. Download `CS16-v1.2.0-AutoCAD2020-2027-Chinese.zip` from [Releases](../../releases)
2. Extract it anywhere (spaces in the path are fine)
3. In AutoCAD create a blank drawing and type `_APPLOAD`
4. Select `CS16.lsp` from the archive root, click Load, then Close
5. Type `CS16` and press Enter, then `F6` to take keyboard and mouse control

## Controls

F6 capture/release · Esc back or pause, hold to release · WASD move · Shift walk · Ctrl crouch · Space jump ·
LMB fire · RMB scope · 1/2/3 or wheel switch weapon · B buy · R reload · G drop · E pick up ·
H bot difficulty · M choose team · L language · Tab scoreboard · F5 new round · `DUSTSTOP` quit.

## Match rules

5 minutes per round with a 3-second warmup; a round ends when one side is wiped out; if time runs out the CT side wins.
No round limit or match point; winners get +3250, losers +1400, cap 16000.

## Build

Requires .NET SDK 8 (net47 / net48 / net8.0) and .NET SDK 10 (net10.0):

```bash
dotnet build src/CadDustLab.csproj -c Release
```

The Autodesk .NET API comes from the `AutoCAD.NET` NuGet package (plus `AutoCAD.NET.Core` / `AutoCAD.NET.Model`),
so AutoCAD does not have to be installed. Build a single version with `-f net8.0-windows` and so on.
.NET SDK 8 is enough for AutoCAD 2020–2026; the 2027 module (net10.0) needs .NET SDK 10.

Game logic can be checked without AutoCAD:

```bash
cd tests/preview
dotnet run -f net8.0 -c Release -- --language
dotnet run -f net8.0 -c Release -- --draft
```

## Credits and licensing

This repository ships no LICENSE file, matching upstream, and follows the rules in [THIRD-PARTY.txt](THIRD-PARTY.txt): this is a fan prototype, not a Valve or
Autodesk product; Counter-Strike / Dust 2 geometry, character and weapon assets remain with their rights holders
and are not redistributable under this project. This fork only changes code (language resources, team colours).

- Original project by [mihonder](https://github.com/mihonder/AutoCAD-CS)
- Team-colour blending approach referenced from [XT512/AutoCAD-CS-CN](https://github.com/XT512/AutoCAD-CS-CN)

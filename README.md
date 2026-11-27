<p align="center">
  <img src="docs/banner.png" alt="Vivi — Among Us Mod Menu" width="100%" />
</p>

<h1 align="center">Vivi</h1>

<p align="center">
  <strong>Two complete Among Us mod menus. One clean DLL. Powered by Delete.</strong><br/>
  Built on BepInEx 6 (IL2CPP) — radar, ESP, host tools, cosmetics, and more.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/game-Among%20Us%202026.9.29-e11d48" alt="game" />
  <img src="https://img.shields.io/badge/BepInEx-6%20IL2CPP%20be.735-8B5CF6" alt="BepInEx" />
  <img src="https://img.shields.io/badge/version-1.0.0-4F46E5" alt="version" />
  <img src="https://img.shields.io/github/license/Lusilusi123/Vivi?color=A6A9BF" alt="license" />
</p>

<p align="center">
  <table>
    <tr>
      <td align="center" width="33%"><a href="#install"><img src="docs/readme/nav-install.svg" width="240" alt="Install" /></a></td>
      <td align="center" width="33%"><a href="#features"><img src="docs/readme/nav-features.svg" width="240" alt="Features" /></a></td>
      <td align="center" width="33%"><a href="#menu-guide"><img src="docs/readme/nav-guide.svg" width="240" alt="Menu Guide" /></a></td>
    </tr>
  </table>
</p>

---

## Why Vivi

Among Us mod menus usually make you choose. Vivi doesn't. It merges the two most feature-complete open-source menus — the **Hydra core** and the **Malum core** — into a single assembly with one shared identity, one violet look, and one key: **Delete** opens, closes, and flips between both windows. Chat stays vanilla unless you turn something on, the game's own mod stamp is hidden, and there is no update nag, no lockout screen, no Discord required.

## Features

<table>
<tr>
<td width="50%"><img src="docs/readme/feature-self.svg" width="100%" alt="Self" /></td>
<td width="50%"><img src="docs/readme/feature-visuals.svg" width="100%" alt="Visuals" /></td>
</tr>
<tr>
<td width="50%"><img src="docs/readme/feature-host.svg" width="100%" alt="Host" /></td>
<td width="50%"><img src="docs/readme/feature-chat.svg" width="100%" alt="Chat" /></td>
</tr>
<tr>
<td width="50%"><img src="docs/readme/feature-outfits.svg" width="100%" alt="Outfits" /></td>
<td width="50%"><img src="docs/readme/feature-utility.svg" width="100%" alt="Utility" /></td>
</tr>
</table>

## Menu Guide

Vivi ships two windows. **Delete** opens whichever you closed last; the **Switch** button or Delete again flips between them.

<details>
<summary><strong>Vivi window — Hydra core</strong> (14 sections)</summary>

| Section | What's inside |
|---|---|
| **General** | Menu settings, UI scale, live online counter |
| **Self** | Speed, NoClip, vent anywhere, auto-complete tasks |
| **Troll** | Fake events, phantom cues, disco party |
| **Host** | Force start, end game, no kill cooldown, kill all, eject, teleport |
| **Roles** | Role reveal, role assignment tools |
| **Players** | Live player list with select / host actions |
| **Visual** | Radar with real maps (Skeld, Mira, Polus, Airship, Fungle), ESP boxes, fullbright, zoom |
| **Protections** | Anticheat alerts, host-guards |
| **Anticheat** | Detection logging for known server-side checks |
| **Blacklist** | Per-player blocking |
| **Spoofer** | Identity spoofing tools |
| **Themes** | Custom chat & menu themes |
| **Config** | Presets, keybinds |
| **Info** | Version, online players, GitHub link, credits |

</details>

<details>
<summary><strong>Vivi window — Malum core</strong> (16 tabs)</summary>

| Tab | What's inside |
|---|---|
| **Self** | Speed, NoClip, vents, tasks, outfit clone/randomize |
| **ESP** | Player boxes, tracers, distance labels, dead-player ghosting |
| **Roles** | Reveal roles, impostor tools |
| **Level** | XP and level display tools |
| **Ship** | Sabotage repair, door logs, map tools |
| **Schizo** | Phantom cues and fake scenario effects |
| **Lobbies** | Lobby tools and quick-game helpers |
| **Chat** | Timestamps, dark mode, whispers, color tags — all off by default (vanilla chat) |
| **Players** | Player list with per-player actions |
| **Outfits** | Unlock all cosmetics, randomize each game, presets |
| **Console** | In-game command console |
| **Host** | Force start, end game, no kill cooldown, kill all, eject, teleport all |
| **Votekick** | Server-authoritative group kick with vote counting |
| **Config** | Presets and settings |
| **Themes** | Custom themes |
| **Info** | Version, GitHub link, credits |

</details>

## Install

Download from the [latest release](https://github.com/Lusilusi123/Vivi/releases/latest):

| You have... | Download | Do this |
|---|---|---|
| **Steam, no mods yet** | `Vivi-1.0.0-Steam.zip` | Extract into the Among Us folder (the one with `Among Us.exe`) — BepInEx included |
| **Epic Games, no mods yet** | `Vivi-1.0.0-EpicGames.zip` | Extract into the Among Us folder — BepInEx included |
| **BepInEx 6 already installed** | `ViviMenu.dll` | Drop into `BepInEx/plugins/` |

Steps:

1. Close Among Us completely.
2. Extract the zip for your platform into the game folder (merge when asked). The folder should end up with `winhttp.dll`, `doorstop_config.ini`, `BepInEx/` and `dotnet/` next to `Among Us.exe`.
3. Launch the game through Steam / Epic as usual.
4. Press **Delete** in the main menu.

> Built for Among Us **2026.9.29**. The first launch takes longer (BepInEx generates interop assemblies). Other game versions may work but are untested.

## Controls

| Key | Action |
|---|---|
| `Delete` | Open / hide the menu — toggles between the two windows |
| `Switch` button | Jump to the other window |
| `↑` / `↓` | Move between sections (Hydra core window) |
| `Page Up` / `Page Down` | Fast section jump |

## Build from source

```powershell
dotnet build ViviMenu/ViviMenu.csproj -c Release
```

Output: `ViviMenu/bin/Release/net6.0/ViviMenu.dll`

Requires the .NET SDK (6.0+). NuGet feeds (nuget.org, BepInEx, samboy) are pre-configured in the csproj.

## FAQ

<details>
<summary><strong>The menu doesn't open when I press Delete</strong></summary>

Check `BepInEx/LogOutput.log` after launching. If it doesn't mention `Vivi`, BepInEx isn't injecting — make sure `winhttp.dll` and `doorstop_config.ini` sit next to `Among Us.exe`, and that your game version is 2026.9.29. Also check the keybind in `BepInEx/config/Vivi/`.
</details>

<details>
<summary><strong>Is this safe to use online?</strong></summary>

It's a cheat menu. Using it in public lobbies can get you banned from community servers and may violate Innersloth's ToS. Play responsibly — ideally host your own lobbies with friends.
</details>

<details>
<summary><strong>Antivirus flags the DLL</strong></summary>

Game mod menus are commonly false-flagged. Build from source yourself if you don't trust the release binaries — the whole repo compiles with one command.
</details>

<details>
<summary><strong>Where are the config files?</strong></summary>

`BepInEx/config/Vivi/` — keybinds, presets, and per-menu settings live there. Delete the folder for a factory reset.
</details>

## Credits

Vivi stands on the shoulders of giants:

- **[MalumMenu](https://github.com/scp222thj/MalumMenu)** by [scp222thj](https://github.com/scp222thj) & [astra1dev](https://github.com/astra1dev)
- **[Hydra](https://github.com/MrDiamond64/Hydra)** by [MrDiamond64](https://github.com/MrDiamond64)
- **[Hydralum](https://github.com/NewTabGames/Hydralum)** by [NewTabGames](https://github.com/NewTabGames)

## License

Vivi is licensed under **GPL-3.0**. Fork it, mod it, share it — keep it open.

## Disclaimer

This project is for **educational purposes** and private use. Using mods in online games can violate the game's Terms of Service and may result in account suspension. Use at your own risk.

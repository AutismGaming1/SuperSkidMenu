# Palladium Menu

Palladium Menu is an Among Us mod menu built with [BepInEx](https://github.com/BepInEx/BepInEx) for IL2CPP. It combines host tools, quality-of-life tweaks, visual overrides, protections and an anticheat in a redesigned, modern interface.

It is a community fork of **Hydra**, the classic Among Us mod menu originally created by **MrDiamond64**, rebuilt with a new UI and extended with networked clone tools.

## Features

### Redesigned interface
- Dark rounded window with a live header that shows your current state (`HOST` / `CLIENT`, `LOBBY` / `IN GAME` or `MAIN MENU`)
- Modern sidebar navigation, section descriptions, pill switches, rounded buttons, sliders, cards and toast notifications with a lifetime bar
- Configurable accent color, window opacity and UI scale
- **Lite GUI mode** for weaker PCs: flat compact window with a colored top bar, two-row horizontal tab strip, cached styles, solid 1×1 textures, no rounded corners/gradients/shadows and no notification animations — switch it on in **Menu → Appearance → Lite GUI** (saved as `LiteMode` in config)
- Draggable window, arrow-key tab switching and mobile support (floating **S** button, three-finger tap, touch scrolling)

### Host tab — including Self Clones
- **Self Clones**: spawn networked copies of yourself that every player in the lobby can see — works in the lobby and during a round
  - Grid formation of up to 50 clones
  - **Spawn Text**: form letters and words out of clones, with support for Russian Cyrillic (`А–Я`, `Ё`, `Й`, `Щ`, `Ъ`, `Ы`, `Ь`, `Э`, `Ю`, `Я`), Latin letters, digits and `! ? . , - :`
  - Long words are split and multi-word phrases wrap onto up to 3 centered lines so clones always keep a readable distance from each other instead of being squeezed together
  - Clones are spawned gradually (0.14 s per clone) and removed in safe packet-sized chunks so the vanilla anticheat does not kick the host for exceeding packed-message limits
  - Clones are cleared automatically when the round starts, when the game ends or when you disconnect
  - Host-only (in normal lobbies the server does not allow non-hosts to spawn net objects)
- Lobby and match controls: force start, revive, kill everyone, force win, temp-ban everyone, lobby/map spawner and despawner
- Meeting controls, shapeshift controls and color controls (including Disco Party)

### Other tabs
- **General** — auto-rejoin, chat logger and notification tools
- **Self** — immortality, task animations, unlimited meetings, avatar randomizer and restore, medbay scan animations
- **Troll** — blackout, lobby crash, auto report/expose, glitterbomb, vent teleports, door troller, Nullstorm (originally by Kawasaki) and more
- **Sabotage** — trigger or fix sabotages, close/unlock doors
- **Roles** — vent as crewmate, no sabotage cooldown, no kill checks, phantom/shapeshift tweaks, role changer
- **Players** — inspect players, teleport, murder, copy avatar, reports, votes, kicks, game-option modifiers, color/level changes
- **Movement** — noclip, speed modifier, teleport locations
- **Visual** — fullbright, ghosts, ghost chat, anonymous/realtime votes, Hide & Seek animation skips
- **Chat** — send emojis and custom messages to the lobby: in server-authoritative lobbies emojis are sent as safe Unicode text (rendered as EmojiOne sprites for Palladium Menu users), while host-authoritative / Modded Protocol (+25) lobbies send real emoji sprites visible to all clients
- **Protections** — anti-crash, anti-overload, anti-kick, DTLS enforcement, server update filters
- **Anticheat** — Palladium Menu Anticheat: configurable RPC checks, spoofed-platform detection, notifications and punishments
- **Spoofer** — version, level and platform spoofing
- **Menu** — theme, opacity, scale, configs and eject

## Installation

1. Install **BepInEx 6 (IL2CPP)** into your Among Us folder (the folder containing `Among Us.exe` and `GameAssembly.dll`). See the [BepInEx installation guide](https://docs.bepinex.dev/) if you need help.
2. Download `PalladiumMenu.dll` from the [Releases](https://github.com/AutismGaming1/PalladiumMenu/releases) page or build it from source (see below).
3. Copy `PalladiumMenu.dll` into `Among Us/BepInEx/plugins/`.
4. Launch Among Us. A terminal window will open while BepInEx loads; the Palladium Menu window can then be opened with `Insert` (or the on-screen **P** button on Android).

Configs are stored in `BepInEx/config/PalladiumMenu/PalladiumMenu.json`.

## Usage

- Press **Insert** (default key, can be changed in the config / `Menu` section) to toggle the menu.
- Use the sidebar or the **Up / Down** arrow keys to switch tabs.
- Most features apply immediately when toggled. Host-only features are placed in the **Host** tab.
- If the game lags while the menu is open on a weaker PC, enable **Lite GUI** in **Menu → Appearance**. Lite mode uses a compact flat layout (640×520), a two-row tab bar on top instead of the sidebar, and pre-built cached styles with no animations.
- Notifications appear in the bottom-right corner and show their remaining lifetime.

### Self Clones tips
- Type a message into the text box in **Host → Self Clones** and press **Spawn Text**. The clones appear below your character (multi-line text is centered slightly below you); walk away after spawning to make the word fully readable.
- Long words are split into balanced chunks and phrases wrap onto multiple lines, so Latin and Cyrillic text keep the same comfortable clone spacing.
- Short words (for example `ПРИВЕТ` or `HELLO`) spawn in roughly 10–15 seconds because each clone is sent separately to stay within server rate limits.
- Spawning a new grid or text replaces the previous clones, cleaning up old clones first in chunks of at most 8 per packet.
- **Clear Clones** removes the current clone army.

## Building from source

Requirements:
- .NET SDK 6.0 or newer
- Among Us Steam game libs matching the version referenced in `src/PalladiumMenu.csproj` (`AmongUs.GameLibs.Steam`)

```powershell
git clone https://github.com/AutismGaming1/PalladiumMenu.git
cd PalladiumMenu
dotnet build PalladiumMenu.sln -c Release
```

The built plugin is placed at `src/bin/Release/net6.0/PalladiumMenu.dll`. If your Among Us version differs, update the `AmongUs.GameLibs.Steam` package version in `src/PalladiumMenu.csproj` and rebuild.

## Credits

- **MrDiamond64** — creator of the original **Hydra** mod menu, which Palladium Menu is forked from.
- **Kawasaki** — creator of the mod menu where the **Nullstorm** feature originated; Nullstorm in Palladium Menu was taken from his menu.
- **DeepSeek V4.1 Flash 1214** - AI used in the process of making UI re-design, self clone feature, and porting Nullstorm to Palladium Menu.

## Disclaimer

Palladium Menu is not affiliated with Among Us or Innersloth LLC, and the content contained therein is not endorsed or otherwise sponsored by Innersloth LLC. Portions of the materials referenced are property of Innersloth LLC. © Innersloth LLC.

Use the menu responsibly: prefer private lobbies with consenting friends, and follow the Innersloth Code of Conduct. Abusing mods in public lobbies may result in sanctions against your Among Us account. You use Palladium Menu at your own risk.

## License

Licensed under the GNU General Public License v3.0 — see [LICENSE](LICENSE).

# The Loom of Recollection · 织忆圣所

[简体中文](README.md) | **English**

[![Latest release](https://img.shields.io/github/v/release/passionsugar/silksong-godhome)](https://github.com/passionsugar/silksong-godhome/releases/latest)
[![License](https://img.shields.io/github/license/passionsugar/silksong-godhome)](LICENSE)

A Godhome for *Hollow Knight: Silksong*: revisit 56 boss fights at their statues, run five pantheons, and raise the stakes with difficulty tiers and bindings.
If *Hollow Knight* is installed too, the lobby, the Hall of Gods and the pantheon doors are the original Godhome scenes.

A BepInEx 5 plugin. Unofficial fan work, not affiliated with Team Cherry.

![The door of the fifth pantheon, the Pantheon of Pharloom (on Hollow Knight's Godhome roof)](docs/img/readme/banner-pantheon-of-pharloom.jpg)

## Quick start

1. Download the archive from the [latest release](https://github.com/passionsugar/silksong-godhome/releases/latest), extract all of it and close the game. On Windows, double-click `install.bat`; for macOS and Linux, see [Install](#install).
2. Start the game, pick an **empty save slot** on the main menu and choose "The Loom of Recollection" in the play mode menu. You start with every ability, tool and crest.
3. Walk up to a statue and press Up, pick a difficulty and fight. You come back to the statue afterwards. For a boss rush, go to a pantheon door.

Your normal saves are not touched: the mod only changes things inside this save.

## Screenshots

| | |
|:---:|:---:|
| ![Statues in the Hall of Gods](docs/img/readme/workshop-statues.jpg) | ![Picking a difficulty at a statue](docs/img/readme/statue-challenge.jpg) |
| **Hall of Gods**: every statue is a Silksong boss fight | **Challenge panel**: pick a difficulty at the statue |
| ![Pantheon challenge](docs/img/readme/pantheon-challenge.jpg) | ![A boss fight](docs/img/readme/boss-fight.jpg) |
| **Pantheons**: any mix of the four bindings | **The fight**: in the boss's own arena; afterwards you are back at the statue |
| ![The summary board](docs/img/readme/boss-board.jpg) | ![The Loom's statue gallery](docs/img/readme/loom-gallery.jpg) |
| **Summary board**: every boss, with a mark for the ones you have beaten | **Without Hollow Knight**: a statue gallery built from Silksong's assets |

Screenshots are from the Chinese version of the game. All but the last one show Hollow Knight's Godhome, used when *Hollow Knight* is installed.

## Features

- **56 boss fights**, including six from Sea of Sorrow. Three difficulty tiers:
  - **Plain Weave**: the original difficulty.
  - **Double Weave**: you take double damage.
  - **Severed Thread**: one hit and you die.
- **Five pantheons**: the Needle, the Performer, the Singer and the Watcher have 12 fights each, with a rest stop after the sixth. Clear all four to open the fifth, the Pantheon of Pharloom: 48 fights with a rest stop every six. A results screen at the end shows the crest from your last fight, the bindings you used and your time, with a mark for a hitless run.
- **Four bindings**, as in Hollow Knight's Godhome:
  - **Needle**: the needle's level is capped.
  - **Masks**: your masks are capped.
  - **Tools or crest**: pick one in the game's Game settings. With tools, every tool stops working; with crest, the yellow and blue slots are sealed.
  - **Silk**: your silk spool is capped.

  Pick them at a pantheon door. The binding stand just inside the Hall of Gods (or the Loom's statue gallery) applies them to single statue fights as well.
- **Godhome battle music**: as in Hollow Knight's Godhome, Pinstress, Shakra, and Garmond & Zaza fight to a Godhome battle track here. In the game's Sound settings you can also pick All (every boss without a theme of its own gets the Godhome track) or go back to Original. With All, the music works as in Hollow Knight's Godhome: it starts as you enter the arena and plays on through wins and transitions until a boss with its own theme or a rest stop. With Godhome, the track also carries over when two consecutive pantheon fights share it.
- **Hollow Knight's Godhome (optional)**: if *Hollow Knight* is installed on the same PC, this save uses the original Godhome scenes: the lobby, the Hall of Gods, the pantheon doors, the rest-stop spa, and the pantheon transition effects and sounds. They are read at runtime from your own copy of the game. Without *Hollow Knight*, you get the Loom sanctum, built from Silksong's assets. In the Windows version of the game the sanctum also uses Hollow Knight's transitions between fights; that small piece comes with the mod (see [License](#license)).
- **Play as the Knight**: with the [Knight in Silksong](https://github.com/MCXGK3/KnightInSilkSong) mod installed, you can take the Knight to the statues and the pantheons. Bindings work on him as in *Hollow Knight*: nail damage and masks are capped, charms stop working, and soul is limited to 33. Switch in the lobby, in fights or at pantheon rest stops. Each character keeps their own health and resources. Finish actions such as casting, swimming or resting before switching.
- **Safe saves**: during a fight the game saves your state from before the fight, and you return to it whether you win or die. No Steam achievements are unlocked in this save.

## Install

**One-click install**: download the archive from [Releases](https://github.com/passionsugar/silksong-godhome/releases), extract all of it and close the game:

- **Windows**: double-click `install.bat`. To uninstall, double-click `uninstall.bat`. For a game installed elsewhere, run `install.ps1 -GameDir "<game folder>"`.
- **macOS / Linux** (including SteamOS; Linux support is experimental and untested): open Terminal in the extracted folder and run `bash install.sh`. Uninstall with `bash install.sh --uninstall`; pass `--game-dir "<game folder>"` if the game is installed elsewhere. Then set Steam's Launch Options to:
  - Intel Mac, Linux native: `./run_bepinex.sh %command%`
  - Apple Silicon (M-series): `arch -x86_64 ./run_bepinex.sh %command%`. `BepInExPack_Silksong`'s `libdoorstop.dylib` is `x86_64`-only, so the game has to run through Rosetta 2 with `arch -x86_64`.
- **r2modman, Gale and other mod managers**: do not run the one-click installer. Install the dependencies in your manager, then copy `BepInEx/plugins/Godhome` from the archive into that profile's `BepInEx/plugins` (see Manual install in the archive's `README.txt`).

The installer finds the game in your Steam libraries, installs BepInEx and the dependency plugins from Thunderstore if they are missing (including UnitySceneRepacker even without *Hollow Knight*), then copies the mod to `BepInEx/plugins/Godhome`. It never touches your saves or the game's own files. **To update**, extract the new archive into a new, empty folder and run the installer again.

You need (the installer sets these up):

- *Hollow Knight: Silksong* 1.1.33339 (the Sea of Sorrow update) or later (tested on 1.1.33502). For the old game version 1.0.30000, use 0.14.0.
- BepInEx 5 (`silksong_modding-BepInExPack_Silksong` 1.0.3)
- Dependency plugins (on Thunderstore): `silksong_modding-DataManager` 1.2.2, `silksong_modding-I18N` 1.1.1 and `jakobhellermann-UnitySceneRepacker` 0.3.0
- To use the original Godhome, install *Hollow Knight* on the same computer. Steam installs are found automatically; otherwise set `Experimental.Hk1GameDir` in `BepInEx\config\local.silksong.godhome.cfg` to the *Hollow Knight* game folder.

## FAQ

- **"The Loom of Recollection" is missing from the play mode menu.** BepInEx is most likely not starting. If MelonLoader is installed, the game starts only MelonLoader while it is there, and MelonLoader 0.7 and later also overwrite BepInEx's loader `winhttp.dll`. On Windows, run the one-click installer again and let it disable MelonLoader: its loader file is moved into `BepInEx\Godhome-backup`, while the MelonLoader folder and its mods stay. Move the file back to use MelonLoader again (this mod will then not load). Without MelonLoader, open an [issue](https://github.com/passionsugar/silksong-godhome/issues) with `BepInEx\LogOutput.log` and the install log `BepInEx\Godhome-install.log`.
- **I have *Hollow Knight*, but I still get the Loom sanctum.** Check that UnitySceneRepacker 0.3.0 is installed. If *Hollow Knight* is not in Steam's default location, set `Experimental.Hk1GameDir` in the config. If it still does not work, open an [issue](https://github.com/passionsugar/silksong-godhome/issues) with your `BepInEx\LogOutput.log`.
- **I don't want Hollow Knight's Godhome.** Set `Experimental.Hk1Godhome` to `false` in the config to use the Loom sanctum built from Silksong's assets.
- **Does it affect my normal saves?** No. The mode only works inside its own save; in your normal saves the mod changes nothing.
- **Does the mod go online?** It asks GitHub once per game start whether a newer version is out, and if so shows two small lines under the version number at the bottom left of the main menu. It only reads the public release page and sends no save or personal data. Set `General.CheckForUpdates` to `false` in the config and it never goes online.
- **How do I report a problem?** Close the game and open an [issue](https://github.com/passionsugar/silksong-godhome/issues) with `BepInEx\LogOutput.log` attached. Say which version you use, which boss and difficulty, and what happened right before (for example, you had just died, just won, or just paused). Screenshots help.

## Build from source

- You need the .NET SDK (developed and tested with 10.0; the project uses the latest C# language version, so older SDKs may fail).
- Game references: there is no `Silksong.GameLibs` for game 1.1 (Sea of Sorrow) yet, so generate them from a game with BepInEx installed:
  `powershell -File scripts/make-reflibs.ps1 -Game <game folder> -Out <output folder>` (`pwsh` on macOS/Linux),
  then set `<SilksongRefDir>output folder</SilksongRefDir>` in `src/Godhome/SilksongPath.props` (not tracked by git), or pass `-p:SilksongRefDir=<output folder>`.
- `dotnet build src/Godhome/Godhome.csproj -c Release`
- To install into the game right after building, add `-p:SilksongPluginsFolder=<game folder>\BepInEx\plugins`, or put a `SilksongPath.props` (not tracked by git) in `src/Godhome/`.
- To build the release archive: `powershell -File scripts/package.ps1` (or `pwsh -File scripts/package.ps1` on macOS/Linux). The script's paths are in `scripts/env.ps1`; put anything that differs on your machine in `scripts/env.local.ps1` (not tracked by git).

## Documentation

- [`CHANGELOG.md`](CHANGELOG.md): what changed in each version (English and Chinese)
- The rest is in Chinese:
  - `PROGRESS.md`: development log (what was done at each step, how it was tested, code reviews and fixes)
  - `docs/design.md`, `docs/v2-design.md`, `docs/pantheon-design.md`: design
  - `docs/hk1-port.md`, `docs/hk1-godhome-research.md`: the Hollow Knight Godhome port
  - `docs/boss-inventory.md`, `data/bosses.json`: boss list and arena data

## License

The source code is under the MPL 2.0, see [`LICENSE`](LICENSE) and [`NOTICE.md`](NOTICE.md). Version 0.28.3 and earlier are MIT. *Hollow Knight*, *Hollow Knight: Silksong* and their assets belong to Team Cherry and are not covered by the license. The mod includes one small piece of *Hollow Knight* material: the effects and sounds of the transitions between fights (`src/Godhome/Hk1/gg_battle_transitions.bundle.gz`, built into `Godhome.dll`), used in the Loom sanctum, or when the copy from your own *Hollow Knight* cannot be read, in the Windows version of the game only. The statue pictures (`src/Godhome/statues/`) were repainted with AI from the boss art of *Hollow Knight: Silksong*, in the style of Hollow Knight's statues. Apart from that, this repository and the release archives contain no game files. Screenshots are only here to show what the mod does.

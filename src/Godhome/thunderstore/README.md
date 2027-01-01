# The Loom of Recollection · 织忆圣所

A boss-revisit and pantheon boss-rush mod for *Hollow Knight: Silksong*. Unofficial fan work, not affiliated with Team Cherry.

《空洞骑士：丝之歌》的 Boss 重温 / 万神殿连战模组。非官方粉丝作品，与 Team Cherry 无关。

## Features

- **A separate save**: on the main menu pick an empty save slot, then choose "The Loom of Recollection" in the play mode menu. You start with every ability, tool and crest. Your normal saves are not touched: the mod only changes things inside this save.
- **Boss revisits**: 56 boss fights (six from Sea of Sorrow), entered through a dream gate; you come back to the statue afterwards. Three difficulty tiers.
- **Pantheons**: five pantheons, four bindings (needle, masks, silk, and tools or crest, picked in the game's Game settings), rest stops and a results screen. The fifth pantheon unlocks after the first four.
- **Godhome battle music**: as in Hollow Knight's Godhome, Pinstress, Shakra, and Garmond & Zaza fight to a Godhome battle track. The game's Sound settings can extend it to every boss without a theme of its own (All), or turn it off (Original). With All, it starts as you enter the arena and plays on through wins and transitions in a pantheon, until a boss with its own theme or a rest stop.
- **Hollow Knight's Godhome (optional)**: if *Hollow Knight* is installed on the same PC and `jakobhellermann-UnitySceneRepacker` is installed, the lobby and pantheon scenes come from the original Godhome. They are read at runtime from your own copy of the game. Without it the mod builds its own sanctum from Silksong's assets; in the Windows version of the game the sanctum also uses Hollow Knight's transitions between fights, which are included in this package.

## Install

Install with a Thunderstore-compatible mod manager (r2modman / Gale / Thunderstore Mod Manager); BepInEx, DataManager, I18N and UnitySceneRepacker are installed as dependencies. Do not also install the GitHub release archive into the same game: use one or the other.

- **Optional Hollow Knight's Godhome**: install *Hollow Knight* on the same machine. Non-Steam installs can be configured via `Experimental.Hk1GameDir` in `BepInEx/config/local.silksong.godhome.cfg`.
- **macOS (Apple Silicon)**: `BepInExPack_Silksong`'s `libdoorstop.dylib` is `x86_64`-only; launch via Rosetta 2 (`arch -x86_64 ./run_bepinex.sh %command%`).
- **MelonLoader**: while MelonLoader is in the game folder, the game starts only MelonLoader and not BepInEx, so this mod does not show up. Move its loader file (`winhttp.dll`, `version.dll` or `winmm.dll` from MelonLoader) out of the game folder.

使用 r2modman / Gale / Thunderstore Mod Manager 安装，前置（BepInEx、DataManager、I18N、UnitySceneRepacker）会自动装上。不要再用 GitHub 压缩包往同一个游戏里装一份，二选一。

想用前作神居场景的，还需在同一台电脑装好《空洞骑士》（非 Steam 版可在 `BepInEx/config/local.silksong.godhome.cfg` 的 `Experimental.Hk1GameDir` 中手动填写目录）。macOS Apple Silicon 需通过 Rosetta 2 启动（`arch -x86_64 ./run_bepinex.sh %command%`）。游戏文件夹里有 MelonLoader 时，游戏只启动 MelonLoader、不启动 BepInEx，模式选择里就没有织忆圣所：把 MelonLoader 的启动文件（它的 `winhttp.dll`、`version.dll` 或 `winmm.dll`）挪出游戏文件夹。

## Links

- Source, release archives with a one-click installer, issues: https://github.com/passionsugar/silksong-godhome
- License: MPL 2.0 (0.28.3 and earlier: MIT); source code at the GitHub link above. *Hollow Knight* and *Hollow Knight: Silksong* and their assets belong to Team Cherry and are not covered by it. This package includes one small piece of *Hollow Knight* material (the effects and sounds of the transitions between fights, inside `Godhome.dll`); the statue pictures (`statues/`) were repainted with AI from Silksong's boss art. Apart from that it contains no game files.

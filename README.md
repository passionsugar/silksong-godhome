# silksong：godhome（自制+更改）

> [!IMPORTANT]
> **来源与修改范围声明：本项目基于他人开源源码修改，并非从零原创。**
>
> 原项目为 **passionsugar 的「织忆圣所 / The Loom of Recollection」**： [原作者仓库](https://github.com/passionsugar/silksong-godhome) · [本版使用的源码仓库](https://github.com/zheasher01/silksong-godhome)。保留原作者署名及 MIT 许可。
>
> **本版的玩法修改仅限第五门部分 Boss 的原生失心状态及颅骨暴君场景；其余游戏玩法沿用原项目，未作更改。** 前四门、其他 Boss 和雕像挑战保持原项目行为。安装路径适配与来源说明见文档。

基于 [zheasher01/silksong-godhome](https://github.com/zheasher01/silksong-godhome) 的本地修改版，原项目作者为 passionsugar，遵循原 MIT 许可。

本版仅强化第五门：支持游戏原生黑线机制的首领必定失心；蕾丝与加蒙德保留原版各阶段战斗。没有原生失心版本的首领保持原样。

- 45 场战斗、7 个休息点，仍需完成前四门解锁。
- 颅骨暴君改用支持失心的 Bone_15 场景；双苔母、远野兽蝇、荒沼翼主、末代裁决者、卢戈利与失心加蒙德使用原生失心组件。
- 保留一见蕾丝、二见蕾丝、失心蕾丝，以及一见加蒙德（加蒙德与扎扎）、失心加蒙德，各一场、顺序不变。
- 前四门和雕像单挑保持原行为。

Windows 安装包在[本仓库 Releases](https://github.com/zheasher01/silksong-godhome/releases) 中。解压到非 C 盘后运行 `install.bat`；手动安装时复制包内的 `BepInEx/plugins/Godhome`，并按下方原项目说明安装前置插件。

**验证状态：** Release 编译 0 警告、0 错误；22 项范围测试通过，已核对原生场景组件与安装文件。尚未进行游戏内实测。本版安装器限制自身临时文件和安装位置为非 C 盘，但不会重定向 Unity 或 Steam 的存档、日志和缓存。

修改详情与测试方法见 [docs/p5lost.md](docs/p5lost.md)。发布包只含模组，不含游戏本体、游戏存档、导出的游戏素材或开发工具缓存。

---

# 织忆圣所 · The Loom of Recollection

**简体中文** | [English](README.en.md)

《空洞骑士：丝之歌》的 Boss 重温 / 万神殿连战模组（BepInEx 5 插件）。非官方粉丝作品，与 Team Cherry 无关。

## 能做什么

- **单独的神居存档**：主菜单选一个空存档槽 →「模式选择」里选「织忆圣所」。一开始就有全部能力、工具和纹章。普通存档不受影响：模组的改动只在神居存档里生效。
- **重温 Boss**：50 场 Boss 战，从梦境入口进场，打完回到雕像前；三档难度（素织、重织、断丝）。
- **万神殿**：五个万神殿，四种束缚（织针、面具、丝、工具），中途有休息点，打完有结算。第五个万神殿要先通关前四个。
- **神居战斗音乐**：像前作神居那样，针姬、沙克拉、加蒙德与扎扎、失心加蒙德在神居里放神居战斗曲；游戏“声音”设置里可以换回原版。
- **前作神居（可选）**：同一台电脑装了《空洞骑士》时，神居存档的大厅、手办屋、万神殿的门、休息点的温泉、连战的转场特效和音效，直接用前作神居的场景。这些场景在运行时从你本机的前作游戏文件里读取，仓库和安装包里不含任何游戏文件。没装前作，就用丝之歌素材搭的圣所。

## 安装

**一键安装**：下载 [Releases](https://github.com/passionsugar/silksong-godhome/releases) 里的压缩包，整个解压出来，关掉游戏：

- **Windows**：双击 `install.bat`（卸载双击 `uninstall.bat`；游戏装在别处用 `install.ps1 -GameDir "<游戏文件夹>"`）。
- **macOS**：在终端进入解压目录运行 `bash install.sh`（卸载用 `bash install.sh --uninstall`；游戏装在别处用 `bash install.sh --game-dir "<游戏文件夹>"`）。安装后在 Steam 启动选项填 `./run_bepinex.sh %command%`；Apple Silicon（M 系列）因 `BepInExPack_Silksong` 的 `libdoorstop.dylib` 仅支持 `x86_64`，需通过 Rosetta 2 启动（启动选项填 `arch -x86_64 ./run_bepinex.sh %command%`，或在访达对 `Hollow Knight Silksong.app` 勾选「使用 Rosetta 打开」）。

安装脚本会自动找到 Steam 里的游戏，缺 BepInEx 和前置插件的从 Thunderstore 下载装好（本机有前作时连 UnitySceneRepacker 一起装），再把模组复制进 `BepInEx/plugins/Godhome`。不碰存档和游戏原文件。详细说明和手动安装见压缩包里的 `README.txt`。

需要（一键安装会自动装）：

- 正版《空洞骑士：丝之歌》（测试用的版本 1.0.30000）
- BepInEx 5（`silksong_modding-BepInExPack_Silksong` 1.0.3）
- 前置插件（Thunderstore 上有）：`silksong_modding-DataManager` 1.2.2、`silksong_modding-I18N` 1.1.1
- 想用前作神居的，再装：`jakobhellermann-UnitySceneRepacker` 0.3.0，以及《空洞骑士》本体。Steam 版会自动找到；装在别处的，在 `BepInEx\config\local.silksong.godhome.cfg` 的 `Experimental.Hk1GameDir` 里填游戏目录。

## 从源码构建

- 需要 .NET SDK（开发和测试用的是 10.0；项目用最新的 C# 语言版本，旧的 SDK 可能编不过）。游戏的引用来自 NuGet 包 `Silksong.GameLibs`，构建不需要游戏目录。
- `dotnet build src/Godhome/Godhome.csproj -c Release`
- 想构建完直接装进游戏：构建时加 `-p:SilksongPluginsFolder=<游戏目录>\BepInEx\plugins`，或者在 `src/Godhome/` 放一个 `SilksongPath.props`（不进 git）。
- 打安装包：`powershell -File scripts/package.ps1`（macOS / Linux 用 PowerShell 7：`pwsh -File scripts/package.ps1`）。脚本的路径在 `scripts/env.ps1`，和默认值不一样的，写进 `scripts/env.local.ps1`（不进 git）。

## 文档

- `PROGRESS.md`：开发日志（每一步做了什么、怎么实测、代码审查和修复）
- `docs/design.md`、`docs/v2-design.md`、`docs/pantheon-design.md`：设计
- `docs/hk1-port.md`、`docs/hk1-godhome-research.md`：前作神居的移植
- `docs/boss-inventory.md`、`data/bosses.json`：Boss 清单和场地数据

## 许可

MIT，见 [`LICENSE`](LICENSE)。《空洞骑士》《空洞骑士：丝之歌》和它们的素材归 Team Cherry 所有；本仓库和安装包不含任何游戏文件。

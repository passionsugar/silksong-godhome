# 第五门失心强化版 0.12.8-p5lost.1

## 行为

仅在第五门的战斗加载或战斗期间，对当前 Boss 本体已有的 BlackThreadState 生效。通过游戏自身的 SetupThreaded 初始化失心外观、生命倍率和攻击；不向其他 Boss 添加失心组件。普通小怪、其他场景中的同名物体、休息区和雕像挑战不会被这个补丁强制失心。

第五门的颅骨暴君由入侵骸底镇版本替换为有原生失心组件的 Bone_15 版本。保留原版一见蕾丝、二见蕾丝、失心蕾丝，以及一见加蒙德（加蒙德与扎扎）、失心加蒙德，各一场、顺序不变；不将普通战斗替换成独立失心战。

场次数、休息点和第五门解锁条件保留。临时 blackThreadWorld 状态沿用原模组的战斗快照还原机制。

为避免显式配置后仍扫描其他盘符，设置 Hk1GameDir 时直接验证该目录，不再继续自动搜索。

## 验证

使用 .NET SDK 10.0.404 构建，0 警告、0 错误。ScopeChecks 链接生产代码，使用小型 Unity 替身验证 22 项选择范围与补丁参数检查。已额外核对原游戏的原生失心组件、第五门数据和安装文件哈希。

```powershell
dotnet build src/Godhome/Godhome.csproj -c Release --configfile src/Godhome/nuget.config
dotnet run --project tests/ScopeChecks.csproj -c Release
```

尚未进行游戏内实测；替身测试不能证明 Harmony 补丁和所有 Boss 转场在实际游戏中均正常。

## 安装与运行检查

Windows 安装器需从非 C 盘运行，显式游戏目录也必须在非 C 盘。安装器下载和解压文件位于自身的 .install-cache 目录。前置版本沿用原项目：BepInExPack_Silksong 1.0.3、DataManager 1.2.2、I18N 1.1.1，可选 UnitySceneRepacker 0.3.0。

启动游戏后，选空存档槽，在模式选择中进入“织忆圣所”。第五门仍需完成前四门解锁。BepInEx/LogOutput.log 中的 `[P5Lost] native lost boss prepared` 表示该场已启用原生失心状态。

安装器不会启动游戏。Unity 和 Steam 运行时仍可能写入 C 盘的默认用户数据目录；本版不保证游戏运行过程零 C 盘写入。

## 许可与来源

原项目版权及 MIT LICENSE 原样保留。安装包不包含《空洞骑士》或《丝之歌》的游戏本体和存档。未修改的原项目安装脚本和文档仍保留在源码中；本版 Windows 发布包使用 packaging/install.ps1。

基础提交：[5bb043a](https://github.com/zheasher01/silksong-godhome/commit/5bb043a5d7e562b80ab22aae10fbb6fbaa30a1ee)。

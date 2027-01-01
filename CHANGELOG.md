# Changelog

Newest first. Release archives and full notes: https://github.com/passionsugar/silksong-godhome/releases

## 0.28.5 (2027-01-02)

With the Godhome battle music set to All, the track now plays straight through as in Hollow Knight's Godhome. The in-game texts were rewritten too (PR #37 by Nanagokyuu). Saves need no changes.

- **Battle music set to All: no more stopping and starting.** The music starts as you enter the arena and carries on when you win and move to the next fight. Before, it usually waited for the boss's roar, stopped when you won and often started over at the next boss. It still changes at a boss with its own theme, at a rest stop and back in the hall. Godhome (the default) and Original work as before.
- **Rewritten texts in Chinese and English (PR #37 by Nanagokyuu).** Messages and the descriptions of difficulties, bindings and pantheons are shorter and more direct.

「神居战斗音乐」选「全部」时，音乐改成像前作神居那样一直放。界面文案也重新写过（PR #37，Nanagokyuu）。存档不用动。

- **选「全部」时，音乐不再断断续续。** 一进场就开始放，打赢、换到下一场都接着放。以前多半要等 Boss 吼完才响，打赢就停，到下一场常常又从头放。遇到有专属曲的 Boss、到了休息点、回到大厅，还是会换。「神居」（默认）和「原版」没有变。
- **中英文文案重新写过（PR #37，Nanagokyuu）。** 提示，还有难度、束缚、万神殿的说明，都更短、更直接。

## 0.28.4 (2027-01-01)

Fixes Disgraced Chef Lugoli flying out of the arena, and changes the license from MIT to MPL 2.0. Saves need no changes.

- **Lugoli no longer flies out of the arena in his second phase** (issue #35). In one small stretch right of the middle, none of the three cauldrons was at a suitable distance for his jump. The base game doesn't handle that, so he flew off the left side of the screen, and after that he might also ignore being stunned. He now skips the jump there and uses a different attack.
- **The code and data files are now under MPL 2.0.** Version 0.28.3 and earlier are still under MIT. The details are in `NOTICE.md`.

修了失格大厨卢戈利会飞出场地的问题，许可证从 MIT 换成了 MPL 2.0。存档不用动。

- **大厨进第二阶段后不会再飞出场地了**（issue #35）。场地中间偏右有一小段，站在那里三口锅都不合适他跳。原版没处理好，他就朝屏幕左边飞出去，之后把他打晕也可能没反应。现在他遇到这种情况就不跳了，换别的招。
- **代码和数据文件改用 MPL 2.0。** 0.28.3 和以前的版本还是 MIT。详细的写在 `NOTICE.md` 里。

## 0.28.3 (2027-01-01)

One fix. Saves need no changes.

- **Plasmified Zango: finishing him with the Needle Phial now counts as a win.** Drawing the last of his plasmium kills him in the base game without the usual death signal, so the fight never ended and you stayed in the arena.

修复一个问题，存档不用动。

- **生质异化的赞戈：用储液针管把他抽死，现在也算打赢了。** 抽最后一次时他会直接死，但原版在这里不发平常的死亡信号，所以这一场一直不结束，人会留在场地里。

## 0.28.2 (2026-12-31)

Three bosses start sooner, and the health display is right again with the mask binding (PR #34 by TwilightLZH). Saves need no changes.

- **Lost Lace: you now drop in from above, as in the game's own rematch,** and she appears once you land. You can move about 4.5 seconds sooner. If you play as the Knight, you see him fall.
- **Tormented Trobbio starts about 3.5 seconds sooner, Grand Mother Silk about 2 seconds.** Only the waiting is shorter; the shows themselves are complete. The first Trobbio fight is unchanged.
- **Barbed Bracelet with the mask binding:** no more thorns on masks you cannot use. They also flickered when you were hit.
- **Egg of Flealia:** its icon no longer keeps glowing when you are hurt or low on silk after changing equipment.
- **Entering the Lifeblood state while swimming in a hot spring** takes effect at once and no longer interrupts the swimming.
- Blue masks that were used up by the Lifeblood state should no longer stay on screen. We never saw this happen ourselves.

三场 Boss 更快开打，面具束缚下的血条显示也对了（PR #34，TwilightLZH）。存档不用动。

- **失心蕾丝：现在从上面落下来进场，和原版再战时一样，** 落地后她才现身，大约早 4.5 秒能动手。用小骑士玩，看到的就是小骑士落下来。
- **痛苦的特罗比奥大约早 3.5 秒开打，崇高圣母灵丝大约早 2 秒。** 只缩短了等待，演出都是完整的。第一次打的特罗比奥没有变。
- **棘刺手环加面具束缚：** 用不了的面具上不再多出刺，以前挨打时还会闪。
- **蚤母卵：** 受伤或者丝不够的时候换装备，图标不会再一直亮着。
- **在温泉里游泳时进入蓝血状态，** 马上生效，也不再打断游泳。
- 进入蓝血状态时用掉的蓝面具，应该不会再留在屏幕上了。这个问题我们自己没有碰到过。
## 0.28.1 (2026-12-30)

Two fixes for Hornet. Saves need no changes.

- **One bind no longer heals twice when a pantheon changes rooms.** If the next fight was loaded just as a bind was finishing, the game took the bind for interrupted and healed you a second time, sometimes to full health. A bind that really is cut short still heals you.
- **You can clash with Lace's ground combo in the tower fight again after hitting her.** The first hit used to switch clashing off for that attack until the end of the fight. Her first and last fights never had this problem.

两处修复，都是大黄蜂的。存档不用动。

- **万神殿换场时，一次缚丝不会再回两份血。** 以前缚丝快收尾的时候正好进下一场，游戏会当成缚丝被打断，再补一次血，有时直接回满。真的没来得及回血就换场的，照旧补上。
- **高塔的蕾丝，打中她以后，平地连斩也能拼刀了。** 以前打中她一次，这一招整场都拼不上。初见和失心的蕾丝没有这个问题。
## 0.28.0 (2026-12-29)

Switch between Hornet and the Knight in the middle of a fight. Most of this version is about playing with the Knight in Silksong mod; the last two fixes in the list are for everyone. Saves need no changes.

- **You can now switch characters in fights, in pantheons and at rest stops** (PR #32 by TwilightLZH). Before, it was only possible in the lobby. Hornet and the Knight each keep their own health, silk or soul, also from one pantheon fight to the next. The bindings you picked apply to both. While you are being hit, casting, swimming, resting or changing rooms, the switch is refused; press the key again afterwards.
- **Switching twice in quick succession is safe.** The Knight mod could then load one of its scenes twice, and after that no boss could be entered until you restarted the game. This no longer happens.
- **Fixes for playing as the Knight** (PR #32): the seat on benches, the delay of the statue menu, getting stuck in the hot spring, the exit to the roof, talking and reading after a fight, unwanted healing between pantheon fights, leftover white masks and the order of the blue ones. His crystal dash stops when you change rooms, and he cannot be hurt during the intro of Garmond & Zaza and the ending of Crust King Khann.
- Sitting on a bench no longer changes the Knight's number of masks to Hornet's.
- If a later version of the Knight mod changes something this mod relies on, usually only the feature concerned is turned off, while deaths and save protection keep working.
- **Hornet's challenge shout no longer fails in fights** (PR #32). Now and then the key did nothing: the game still took her to be in a challenge spot of the story, or her last shout had been cut short.
- **The Windows installer no longer reports a failed installation** just because it could not read the version of the file it had installed (PR #32). It still compares every file with the package.

Known: after a switch, the Knight's masks take about three seconds to appear. The Knight mod does this by itself.

战斗中途也能在大黄蜂和小骑士之间切换了。这一版大部分改的是和小骑士模组（Knight in Silksong）一起用的地方，列表最后两条修复对所有人都有用。存档不用动。

- **战斗、万神殿和休息点里都能切换角色**（PR #32，TwilightLZH）。以前只能在大厅切。两个角色各有各的血、丝和灵魂，万神殿里换场以后也各自接着用；选好的束缚对两个人都有效。挨打、放法术、游泳、坐着休息和换场的时候不能切，等动作结束再按一次。
- **连着快切两次也没事了。** 小骑士模组这时可能会把自己的一个场景加载两遍，之后哪场 Boss 都进不去，要重开游戏。现在不会了。
- **用小骑士玩时的修复**（PR #32）：长椅坐偏、雕像菜单出来得慢、卡在温泉里、屋顶出口、打完以后不能对话和阅读、万神殿换场时多回血、残留的白面具、蓝面具的排列。换场时他的超冲会停下；加蒙德与扎扎进场、壳王卡汗收尾的演出里他不会受伤。
- 小骑士坐长椅，面具数不再变成大黄蜂的。
- 以后小骑士模组改了本模组要用到的东西，一般只会关掉对应的那一项功能，死亡处理和存档保护照常。
- **战斗里按「挑战」键，大黄蜂不会再喊不出话**（PR #32）。以前偶尔按了没反应：游戏还当她站在剧情的挑战区里，或者上一次喊到一半被打断了。
- **Windows 安装脚本不会再误报没装好**（PR #32）。以前装完读不出主文件的版本号就会报错。每个文件照样和安装包核对。

已知：切过去以后，小骑士的面具要三秒左右才显示出来，这是小骑士模组自己的表现。

## 0.27.3 (2026-12-28)

Hollow Knight's Godhome is harder to break. Saves need no changes.

- **Hollow Knight's Godhome stays available when Hollow Knight itself is not** (PR #33 by Nanagokyuu). If you uninstall Hollow Knight, or switch it back to an old version for its own mods, the mod keeps using the rooms it prepared earlier on this computer. On Linux, visit Hollow Knight's Godhome once after updating, while the native Hollow Knight is still installed; rooms prepared by older versions of the mod are not used there.
- **Damaged room files no longer leave you on a black screen.** The mod checks its prepared rooms before going in. If a file is missing or cut short, it prepares them again, which takes a few seconds. If it can't, you go to the Loom sanctum. If the check finds only the blue room damaged, just its door stays shut, and the mod repairs the room the next time you start the game with Hollow Knight installed.
- **A room that fails to load no longer hangs on a black screen.** The mod tries again, or takes you back to a lobby that works. If no lobby can be loaded, you go back to the title screen.
- On macOS, the same game folder is no longer listed twice by the installer (PR #33).

前作神居更不容易坏了。存档不用动。

- **没有《空洞骑士》时也能继续用前作神居**（PR #33，Nanagokyuu）。卸载了前作，或者为了玩一代模组换回了旧版本，本模组会接着用以前在这台电脑上准备好的房间。Linux 上更新以后，要趁原生版前作还装着，先进一次前作神居；旧版本模组准备的房间在 Linux 上不会用。
- **房间文件坏了，不再停在黑屏里。** 进去之前会先检查，少了文件或者文件不完整，就重新准备一次，要几秒钟。准备不了就去织忆圣所。如果查出来只有蓝血房坏了，就只有那扇门打不开；前作还装着的话，下次启动游戏时会修。
- **房间加载失败，不再一直停在黑屏里。** 会再试一次，或者送你回能进的大厅；大厅都进不去，就回到标题画面。
- macOS 上，安装脚本不会再把同一个游戏文件夹列两次（PR #33）。

## 0.27.2 (2026-12-28)

One fix for a problem a player reported. Saves need no changes.

- **Falling into the sea at the start of the Captain Blueblood fight on Hatchery Rock no longer traps you below the island.** The sea takes about two and a half seconds to rise to the island top. If you fell off before that, you came back on a ledge far below, under the rising water, and drowned there again and again while the captain could still be heard above. Now you are brought back to the island top, for the usual one mask of damage.

修好玩家反馈的一个问题。存档不用动。

- **孵育崖打蓝血船长，刚开场就掉进海里，不会再困在下面。** 海水要两秒半左右才涨到岛顶。在这之前掉下去，会在很下面的岩台上复活，海水再涨上来，就一遍遍淹死、一次次黑屏，只听得见上面船长的声音。现在会回到岛顶，照常扣一格血。

## 0.27.1 (2026-12-27)

Two fixes for problems players reported, and one for playing on another system. Saves need no changes.

- **The lifeblood state is no longer lost between pantheon fights** (issue #30). The endings of Widow, Nyleth, Skarrsinger Karmelita and Crust King Khann clear the effects on Hornet, and the state went with them. It now carries on to the next fight; resting on a bench still ends it.
- **Tension music no longer plays under the whole fight** (issue #29) against Shrine Guardian Seth, Dreadclaw and Groal the Great. It is meant for the walk up to the boss. Here the signal that stops it came before the music had started, so it went on until the fight was over.
- **A Hollow Knight made for another system is skipped** (PR #31 by Nanagokyuu). Silksong for Linux cannot draw the graphics of the Windows version of Hollow Knight, and the screen turned magenta. The mod now looks for a matching Hollow Knight, and uses the Loom's own sanctum if there is none. Checked on Windows only.

修好玩家反馈的两个问题，以及一个换了系统才有的问题。存档不用动。

- **万神殿里换场不再丢蓝血状态**（issue #30）。黑寡妇、尼莱斯、斯卡尔歌后卡梅莉塔、壳王卡汗的收尾演出会清掉大黄蜂身上的效果，蓝血状态也跟着没了。现在会带到下一场；坐长椅还是会结束它。
- **圣所守卫者赛斯、恐怖之爪、伟大的格洛，战斗里不再一直垫着紧张音乐**（issue #29）。那段音乐是走向 Boss 的路上放的；神居里让它停下的信号来得比它还早，等它响起来就一直放到打完。
- **给别的系统用的《空洞骑士》会跳过**（PR #31，作者 Nanagokyuu）。Linux 版丝之歌画不出 Windows 版前作的画面，屏幕会变成洋红色。现在会另找一份系统对得上的前作，没有就用织忆圣所。我们只在 Windows 上验证过。

## 0.27.0 (2026-12-27)

**The Loom of Recollection now works with the Knight in Silksong mod** (by MCXGK3; tested with 0.7.1). Without that mod nothing changes. Saves need no changes.

- **Dying as the Knight no longer leaves you stuck.** Before, he came back to the lobby dead and invisible, and the fight counted as given up. Now it counts as a death and he wakes at the statue or the pantheon door, as Hornet does.
- **Nothing is lost in a fight.** Geo, soul vessels, fragile charms and everything else about the Knight are put back when you return to the lobby, and saves made during a fight keep the state from before it.
- **All four bindings work on him:** nail damage is capped at 13, masks at 5, charms stop working, and soul is limited to 33 with no spare vessels. Only the mask binding worked before.
- **Being hit as the Knight ends a no-hit pantheon run.**
- **He no longer stays invisible after Widow falls.** Her ending hides the player and then shows only Hornet again, so in the first pantheon he went into the Phantom fight unseen.
- **Falling out of the lobby map no longer leaves him lying on the ground** until you press a key. That key press could also be the one meant to open a pantheon door, and the door then stayed shut.
- He starts each statue fight and each pantheon with full soul, and hot springs and benches give soul back.
- **In this save you can only switch characters in the lobby,** not during a fight or a pantheon. The two have separate health, so switching midway was a second life; and with 0.7.1, switching while dying or changing rooms could leave the Knight stuck.

**织忆圣所可以和小骑士模组（Knight in Silksong，作者 MCXGK3）一起用了**，按它的 0.7.1 实测。没装它的话什么都不变，存档不用动。

- **用小骑士死了不再卡住。** 以前回到大厅人是死的、看不见、动不了，战斗还算成中途放弃。现在算战斗中死亡，和大黄蜂一样在雕像前或万神殿门前醒来。
- **战斗里不会丢东西。** 吉欧、魂瓶、易碎护符等等，回到大厅都恢复成开战前的样子；战斗中存档，存的也是开战前的状态。
- **四种束缚对他都有效：** 骨钉伤害最高 13，面具最多 5 格，护符失效，灵魂上限 33、没有备用魂瓶。以前只有面具束缚有效。
- **用小骑士挨了打，万神殿就不算无伤。**
- **打完寡妇不会再一直隐形。** 她倒下的演出会把玩家藏起来，放完只恢复大黄蜂，所以第一万神殿里接着打幽影时看不见小骑士。
- **掉出大厅地图以后不再躺在地上等按键。** 以前要按一下才起身；如果按的是开万神殿的门，门就打不开。
- 每次雕像战、每座万神殿开始时灵魂是满的，温泉和长椅也会回灵魂。
- **神居存档里只能在大厅切换角色，** 战斗和万神殿途中不能切。两个角色各有各的血，中途切换等于多一条命；而且 0.7.1 在死亡或换场时切换，小骑士可能就卡住了。

## 0.26.4 (2026-12-26)

- **The update notice on the main menu no longer overlaps other mods' text.** Modlist adds the number of mods to the game's version number and lists names on the line below (for example DebugMod). The notice now goes below whatever text is already there.

- **主菜单的新版本提示不再和别的模组的字叠在一起。** Modlist 会在游戏版本号后面写模组数量，下一行再列名字（比如 DebugMod），正好压在提示上。现在提示会排在这些字的下面。

## 0.26.3 (2026-12-26)

Boss entrances, medals for all three Lace fights, and a fix for silk skills. A community contribution (PR #28 by TwilightLZH). Saves need no changes.

- **Silk skills after the Knight's inscription.** Once you had read it in the Hall of Gods, silk skills and the taunt no longer worked. They do now. The taunt could also fail now and then after a change of room; that is fixed too.
- **Lace's statue shows three medals**, one for each of her three fights. It used to show only two of them at a time.
- **Skull Tyrant (The Marrow) wakes up by itself** half a second after you arrive. The Pantheon of Pharloom now uses this fight as its third, the same as the first pantheon. The Bone Bottom invasion is still there as a statue fight.
- **Some bosses come out sooner:** Groal the Great about 4.5 seconds earlier, Dreadclaw about 1.5 seconds.
- **Some give you more time to get ready:** The Unravelled and Lugoli about 1.5 seconds more, Watcher at the Edge about 1 second. Dreadclaw and the Watcher now wait until you can move.

Boss 出场时间的调整，蕾丝三场各有奖牌，修好丝技用不了的问题。来自社区贡献（PR #28，TwilightLZH）。存档不用动。

- **读完小骑士碑文后能放丝技了。** 以前在手办屋读过碑文，丝技和挑战动作就一直用不了。换房间以后偶尔做不出挑战动作，也一起修好了。
- **蕾丝的雕像有三枚奖牌**，三场各一枚。以前一次只看得到其中两枚。
- **颅骨暴君（髓骨洞窟）会自己醒**，进场半秒后就开始。纺络万神殿第 3 场也改用这一场，和第一殿一样；入侵骸底镇的那场仍可在雕像单挑。
- **出场变快的：** 伟大的格洛快了约 4.5 秒，恐怖之爪快了约 1.5 秒。
- **多留准备时间的：** 失缚怨魂和卢戈利多约 1.5 秒，边陲守望者多约 1 秒。恐怖之爪和守望者会等你能操作了才开始。

## 0.26.2 (2026-12-26)

- **Godhome works even when another mod fails as a room loads.** If another mod threw an error at that moment, Unity stopped telling everything after it that the room had loaded, including this mod and the game's own scripts. The pantheon doors kept shaking and would not open, empty spots offered "Talk" and led to a black screen, and the Hall of Gods was black or showed Hollow Knight's own bosses. (Issue #27) After dying in one of the memory arenas (Skarrsinger Karmelita, Crust King Khann, Nyleth, Clover Dancers, Palestag) the screen could stay black. Mods that keep a list of the game's sprite collections by name run into this in Hollow Knight's Godhome, because the two games share some names.
- In a Godhome save, a mod that fails is now skipped and everything else still gets the message. `LogOutput.log` names the mod that failed. Your normal saves are left as they were.

- **别的模组出错时，神居也能正常用。** 进房间的那一刻，如果别的模组出了错，Unity 就不再往后通知“房间加载好了”，我们和游戏自己的脚本都收不到。结果是：万神殿的门一直震动打不开，空白处能“交谈”、交互后黑屏，手办屋全黑或者还是一代的 Boss（issue #27）；在回忆类的场地（卡梅莉塔、壳王卡汗、尼莱斯、苜蓿舞者、苍白雄鹿）死了以后，画面可能一直是黑的。按名字登记游戏图集的模组，一进前作神居就容易这样，因为两代游戏有几个图集重名。
- 现在在神居存档里，谁出错就只跳过谁，其余照常收到通知。`LogOutput.log` 里会写明是哪个模组出的错。普通存档不改动。

## 0.26.1 (2026-12-25)

- **The statues are painted now.** In 0.26.0 they were drawn by the game from the lines of each boss's picture, and bosses with many fine lines turned into a tangle. All 55 statues have been repainted one by one (with AI, from Silksong's boss art) in the style of Hollow Knight's statues: black stone, a few soft light strokes, and faces you can recognise. Poses, sizes and places are the same as before.
- **Nothing is carved any more.** The pictures come with the mod, so there is no wait on your first visit to the Hall of Gods. The download is larger, about 9 MB instead of 7. Statues carved by older versions are removed from the cache after a few days.

- **石像改成画好的。** 0.26.0 的石像是游戏按 Boss 原画的线条现画的，线条多的 Boss 会糊成一团。现在 55 尊全部照丝之歌的原画、按一代雕像的画法用 AI 逐张重画：黑色的石头，几道柔和的亮边，脸也认得出来。姿势、大小和位置都没变。
- **不用再雕石像。** 图随模组一起装好，第一次进手办屋不用等。安装包大了一些，从约 7 MB 变成约 9 MB。以前版本雕好、存在缓存里的石像，过几天会自动清掉。

## 0.26.0 (2026-12-25)

- **The statues look like Hollow Knight's.** They are drawn the way the statues in Hollow Knight's Hall of Gods are painted: solid black bodies, a dark outline, and broad pale brush strokes along the lit edges. The flat grey, embossed look is gone. The Loom's own statue gallery uses the same style. The statues are also sharper.
- **New version notice.** When a newer version is out on GitHub, two small lines under the version number at the bottom left of the main menu say so, in the game's own lettering. The mod asks GitHub once each time the game starts, and only reads the public release page. If you are offline, nothing shows. To turn it off, set `General.CheckForUpdates` to `false` in `BepInEx\config\local.silksong.godhome.cfg`.
- **Carving no longer freezes the picture.** Because the look changed, all statues are carved again once, on your first visit after this update. That now happens in the background while you walk around.

- **雕像换成一代的质感。** 照着《空洞骑士》手办屋的雕像重新画：身体纯黑，外面一圈黑描边，迎光的边上是宽宽的灰白笔触。以前那种灰扑扑、像压花的样子没有了。织忆圣所的长廊也是同一种画法。石像也更清晰了。
- **有新版本时会提示。** GitHub 上有更新的版本时，主菜单左下角的版本号下面会多两行小字，和游戏自己的字一样。模组每次开游戏问一次 GitHub，只读公开的发布页；没联网就什么都不显示。不想要的话，在 `BepInEx\config\local.silksong.godhome.cfg` 里把 `General.CheckForUpdates` 改成 `false`。
- **雕石像不再卡画面。** 样子变了，所以更新后第一次进手办屋会把石像全部重雕一次。现在是在后台雕，你可以照常走动。

## 0.25.4 (2026-12-25)

- **Disgraced Chef Lugoli comes down right away.** The gong used to ring by itself, and the boss took about ten seconds to arrive. The gong is gone now: the pipe shakes briefly, and the boss is down with its name in under two seconds. You start a little to the left instead of right under it.
- **Crawfather comes down right away.** The court's own name and the crowd's roar before the fight are skipped, and so is the pause after them. The boss lands and its name shows about two seconds after you arrive, down from about ten. You start further from where it lands.
- **The Hall of Gods no longer stutters after an update.** Every new version of the mod or the game used to carve all the statues again on your first visit. The statues you already have are now kept, including the ones carved by 0.25.3 and earlier, so this update does not carve them again either.

Clear times for both fights are shorter by the time you no longer wait. This applies to single fights and pantheons.

- **失格大厨卢戈利马上下来。** 以前钟自己响一声，要等十秒左右 Boss 才下来。现在钟收掉了：管道抖一小会，不到两秒 Boss 就砸下来，同时出名字。入场的位置也从它正下方往左挪了一些。
- **鸦虫教父马上下来。** 开打前“鸦人法庭”的名字、全场吼叫和后面的停顿都跳过。以前要等十秒左右，现在进场约两秒它就落地，同时出名字。入场的位置离它的落点远了一些。
- **更新以后进手办屋不再卡。** 以前每次更新模组或游戏，第一次进手办屋都要把全部石像重新雕一遍。现在雕好的石像一直留着用，0.25.3 及以前雕好的也接着用，所以这次更新也不用重雕。

两场的通关用时会少掉这段等待，单场和万神殿都生效。

## 0.25.3 (2026-12-25)

- **The Unravelled appears right away.** The name used to show in the corner long before the boss did. The waiting is gone: the ground shakes as soon as you arrive, and the boss and its name come up together. Applies to single fights and pantheons. Clear times are shorter by the time you no longer wait.

- **失缚怨魂一进场就出来。** 以前右下角先出名字，过很久 Boss 才现身。现在这段等待去掉了：一进场地面就开始震，Boss 钻出来的同时弹出名字。单场和万神殿都生效。通关用时会少掉这段等待。

## 0.25.2 (2026-12-24)

Hot spring and rest room fixes, and lower health for nine late bosses. Mostly a community contribution (PR #26 by TwilightLZH). Saves need no changes.

- **Lifeblood cocoon in Hollow Knight's hot spring.** Swings at the cocoon and at the lifeseeds could miss or do nothing. One hit breaks the cocoon now, and the lifeseeds' hit area follows their animation.
- **Rest room without Hollow Knight.** You now walk in standing next to the bench instead of waking up on it, and keep your lifeblood and what your crest has built up. Health and silk are filled on arrival, and red tools as in the hot spring. Everything else, such as the Fractured Mask, is refilled when you sit down, which still clears lifeblood.
- **Shell shard counter.** Opening the inventory while the counter was rolling made it roll again at the next bench, even with a full 800. It now shows only what you really gained.
- **Lower health for nine bosses**, in single fights and pantheons. Back to the base game's value: Nyleth 1500 → 1250, Crust King Khann 1800 → 1650, Skarrsinger Karmelita 1700 → 1500, Watcher at the Edge 1000 → 900, Lost Lace 2100 → 1800, Dreadclaw 1250 → 1100. Still above it: Grand Mother Silk 2000 → 1800 over six phases, Clover Dancers 750 → 650 per phase. Below it: Abersham 1000 → 850. Phase changes move along.

修好温泉和休息屋的几处问题，下调九场后期 Boss 的血量。主要来自社区贡献（PR #26，TwilightLZH）。存档不用动。

- **前作温泉里的蓝茧。** 以前打蓝茧和蓝虫有时打不中、没反应。现在一下就能打破蓝茧，蓝虫的受击范围跟着动画走。
- **没装前作时的休息屋。** 进来时站在长椅旁边，不再从长椅上醒来；蓝血和纹章攒的状态都留着。到场补满血和丝，红工具照温泉的规则补。裂痕面具这类别的工具要坐长椅才补，坐下照旧会清掉蓝血。
- **甲壳碎片的计数。** 数字滚到一半打开背包，下次坐长椅时会再滚一遍，哪怕已经是满的 800。现在只显示真正补了多少。
- **九场 Boss 血量下调**，单场和万神殿都生效。回到原版的：尼莱斯 1500 → 1250，壳王卡汗 1800 → 1650，卡梅莉塔 1700 → 1500，边陲守望者 1000 → 900，失心蕾丝 2100 → 1800，恐怖之爪 1250 → 1100。仍比原版高的：崇高圣母灵丝六阶段共 2000 → 1800，三叶草舞者每阶段 750 → 650。比原版低的：阿伯沙姆 1000 → 850。换阶段的血线按比例跟着变。

## 0.25.1 (2026-12-22)

Pantheon changes, mostly a community contribution (PR #25 by TwilightLZH). Saves need no changes.

- **Lifeblood enemies heal again in pantheons.** Plasmidia recovers a little health at some points of the fight while you are not hitting it, as in the base game, with or without bindings. Plasmalax itself does not heal in the base game either. This was switched off in 0.13.2 because Plasmified Zango could be too hard for some loadouts; Zango has not been in the pantheons since 0.21.0. Single fights always worked this way.
- **Your crest keeps its state between pantheon fights.** Leaving a memory arena, or any later fight after you had changed your loadout at a rest stop, cleared what the crest had built up, such as the Hunter crest's focus. Getting hit and timers still end it as usual.
- **Voltvessels keep the form you chose.** If you switched their form at a rest stop, it went back to the old one after a single fight. It now lasts for the rest of the run, like other loadout changes.

万神殿的几处改动，主要来自社区贡献（PR #25，TwilightLZH）。存档不用动。

- **万神殿里的生命血敌人又会回血了。** 生质迪娅照原版，在战斗的某些时候、没挨打时回一点血，开不开束缚都一样。生质拉克斯本体原版就不回血。0.13.2 关掉回血，是因为有些配装打不过生质异化的赞戈；0.21.0 起赞戈已经不在万神殿里。单场挑战一直是原版回血。
- **连战换场时，纹章攒的状态不再清空。** 以前从忆境场地离开，或者在休息点换过配装以后，每次换场都会清掉猎手纹章的专注这类状态。受伤和计时照旧会让它们结束。
- **Voltvessels 保留你选的形态。** 以前在休息点切换形态只管一场，再下一场就变回去了；现在和别的配装一样，管到这次连战结束。

## 0.25.0 (2026-12-22)

Fixes bugs that could end a pantheon run or lock the game, and moves Moorwing to the gate of Bellhart. Based on a community contribution (PR #24 by TwilightLZH). Saves need no changes.

- **Pantheons: spikes right after a win.** If you touched spikes while the screen was fading to white after a won fight, the run stopped and you were back in the lobby. The run now waits until you are back on your feet and goes on to the next fight with the health you have left. A hit that kills you still ends the run.
- **The Knight's statue in Hollow Knight's Hall of Gods.** Inspecting it locked the game: no moving, no pausing. The inscription can be read now, and you get control back as soon as it closes.
- **Moorwing** is now fought in its arena at the gate of Bellhart. Its health is unchanged.
- **Battle music in pantheons.** With "Godhome" or "All", the track keeps playing when two fights in a row use the same one, unless there is a rest stop in between. Lost Garmond keeps his own music with "Godhome"; "All" still replaces it. The default is still "Godhome".
- **"All" in single fights.** Watcher at the Edge had no battle music and Dreadclaw's was too quiet.
- **Pantheon rest stops.** If Hollow Knight's hot spring could not be loaded, the run was dropped. You now rest in the bench room instead and go on.
- **Quitting right after the last boss of a pantheon.** The clear is now recorded, as it already was for single fights.
- **Sent to the Loom sanctum although Hollow Knight is installed.** Switching windows while the save loaded could do this, and Hollow Knight's Godhome then stayed off until you restarted the game.
- **`install.sh` on Linux.** Giving `--game-dir` the path of the game's executable no longer makes it say that the game is running.

修好几个会中断万神殿连战、或让游戏卡死的问题，翼主换到钟心镇门口打。主要来自社区贡献（PR #24，TwilightLZH）。存档不用动。

- **万神殿里刚打赢就踩到刺。** 打赢以后画面变白的那一小段里踩到刺，连战会直接中断、回到大厅。现在会等你站起来，带着剩下的血量接着打下一场。这一下要是致命，还是算输。
- **前作手办屋的小骑士雕像。** 以前检查它会卡死，不能动也不能暂停。现在能读碑文了，读完马上能动。
- **荒沼翼主** 换到钟心镇门口的场地打，血量没变。
- **万神殿里的战斗音乐。** 选“神居”或“全部”时，相邻两场用同一首曲子就接着放，中间有休息点时除外。失心加蒙德在“神居”下放他自己的曲子，“全部”下照样换。默认还是“神居”。
- **单场挑战选“全部”。** 天涯守望者以前没有战斗音乐，恐怖之爪的偏小，都修好了。
- **万神殿的休息点。** 前作的温泉加载不出来时，以前连战会直接作废；现在改去长椅房间休息，接着打。
- **万神殿最后一场刚打赢就退出到标题。** 现在照样记完成，和单场挑战一样。
- **装了前作却进了织忆圣所。** 读档时切换窗口可能会这样，而且要重启游戏才能再用前作神居，修好了。
- **Linux 的 `install.sh`。** `--game-dir` 写成游戏程序的路径时，不再误报“游戏正在运行”。

## 0.24.3 (2026-12-22)

The installer now handles MelonLoader. The mod itself is unchanged; saves need no changes.

- **No "The Loom of Recollection" in the menu when MelonLoader is installed.** While MelonLoader is in the game folder, the game starts only MelonLoader and never BepInEx, so the mod does not load. MelonLoader 0.7 and later also overwrite BepInEx's loader `winhttp.dll`. The installer used to report "All done" anyway. It now explains this and asks whether to disable MelonLoader: it moves only MelonLoader's loader file into `BepInEx\Godhome-backup` (MelonLoader and its mods stay; move the file back to use it again) and puts BepInEx's `winhttp.dll` back if it was overwritten. If BepInEx still cannot start, or is switched off in `doorstop_config.ini`, the installer says the mod is not ready. On macOS and Linux, `install.sh` only shows a warning.

一键安装现在会处理 MelonLoader。模组本身没改，存档不用动。

- **装了 MelonLoader，模式选择里没有「织忆圣所」。** MelonLoader 在游戏文件夹里的时候，游戏只启动 MelonLoader，不启动 BepInEx，模组就不加载；MelonLoader 0.7 起还会把 BepInEx 的启动文件 `winhttp.dll` 盖掉。以前一键安装照样说“全部装好了”。现在会说明原因，问你要不要停用 MelonLoader：只把它的启动文件挪进 `BepInEx\Godhome-backup`（MelonLoader 和它的模组不动，挪回来就能再用），被盖掉的 `winhttp.dll` 换回 BepInEx 的。BepInEx 还是启动不了，或者在 `doorstop_config.ini` 里被关掉时，会明确说没装好。macOS 和 Linux 的 `install.sh` 只提醒。

## 0.24.2 (2026-12-21)

Fixes the icons of tools that get used up in a fight. Saves need no changes.

- **Fractured Mask and Reserve Bind.** After you died in a fight or left one halfway, the icon next to the health bar still showed the Fractured Mask as broken and the Reserve Bind as empty, even after resting on a bench in Hollow Knight's Godhome. The tools themselves had been restored and worked; only the icons were wrong.
- **Pantheons.** The same icons now refresh when you rest on the hot spring's bench. After some fights that take place in a memory, a used Reserve Bind was shown as full in the next fight; it now shows as empty.

修好战斗里会用掉的工具的图标。存档不用动。

- **裂痕面具和储备缚丝。** 战败或中途离开以后，血条旁边的图标还停在面具碎了、储备缚丝空了的样子，在前作神居里坐长椅也不变。工具本身其实已经恢复，能正常用，只是图标不对。
- **万神殿。** 在温泉的长椅上休息，这两个图标现在也会刷新。有些在忆境里的战斗打完以后，用掉的储备缚丝到下一场会显示成满的，现在照实显示空的。

## 0.24.1 (2026-12-19)

Fixes the mouse pointer in the panels where you start a fight or a pantheon. Saves need no changes.

- **Flickering pointer.** In the Loom sanctum, the mouse pointer flickered in the middle of the screen and could not be moved while a pantheon door, statue, bindings stand or challenge record panel was open. The bindings stand in the Hollow Knight workshop did the same. With a controller the pointer now stays hidden.
- **Mouse in these panels.** Move the mouse and the pointer appears, as in the pause menu. You can now click the buttons, which did not work before.

修好开战面板和万神殿开始界面上的鼠标指针。存档不用动。

- **指针闪烁。** 在织忆圣所里打开万神殿的门、雕像、束缚台或挑战记录的面板时，鼠标指针会在屏幕中心闪，还推不动；前作手办屋的束缚台也一样。现在用手柄时指针一直藏着。
- **这些面板能用鼠标了。** 动一下鼠标，指针就出来，和暂停菜单一样，也能点按钮了；以前点不了。

## 0.24.0 (2026-12-19)

Without Hollow Knight, the Loom sanctum now has the transitions, return points, bindings stand and record board that Hollow Knight's Godhome already had. Based on a community contribution (PR #22 by TwilightLZH). Saves need no changes; pantheon records carry over.

- **Transitions between fights (Windows version).** The sanctum now uses Hollow Knight's white light and chimes instead of a plain fade. This small piece of Hollow Knight material comes with the mod; see the license section of the README. The native macOS and Linux versions keep the plain fade.
- **Where you wake after dying.** In the sanctum you now wake at the statue or pantheon door you started from instead of at the bench. Your bench save is not touched.
- **Bindings stand and challenge records.** Both are just inside the statue gallery. The stand puts bindings on single fights until you leave the gallery; the board lists your best difficulty for every fight.
- **Chimes.** In both lobbies, wherever these transitions play, the chimes at the end of a pantheon and when you return to a statue now play through the scene change, follow the sound effects volume and stop while the game is paused.
- **Bell Eater.** The fight used to count as won while the head or tail was still attacking. It now ends once both have left.

没装前作时用的织忆圣所，补齐了前作神居已有的连战转场、死后落点、束缚台和挑战记录。基于社区贡献（PR #22，TwilightLZH）。存档不用动，万神殿纪录照常保留。

- **连战转场（Windows 版）。** 圣所现在也放前作的白光和钟声，不再是普通的淡入淡出。这一小段前作素材随模组附带，见 README 的许可一节。macOS 和 Linux 原生版照旧是淡入淡出。
- **死后在哪醒来。** 在圣所里战败，现在回到开战的那尊雕像或那扇万神殿门前，不再回长椅。长椅存档不会被改动。
- **束缚台和挑战记录。** 都在忆像长廊进门处。束缚台给单场挑战套上束缚，离开长廊就解开；记录牌列出每一场打过的最高难度。
- **钟声。** 两种大厅里，放这套转场时，万神殿打完和回到雕像前的钟声现在能跨过换场放完，跟着音效音量走，暂停时也会停。
- **噬钟者。** 以前头或尾还在攻击就判胜了，现在等两边都离场才算打完。

## 0.23.1 (2026-12-18)

Fixes sounds in Godhome that still ignored the volume settings. Saves need no changes.

- **Sound effects volume.** In the Hollow Knight Godhome, some sounds followed the master volume but not the sound effects volume: the chime when you find a hidden area or break a hidden wall, the lock icons on the pantheon doors, and the map update at a bench. With sound effects turned down they still played at full volume. They now follow it like everything else.
- **Music volume.** In the Voltvyrm fight, one layer of the music ignored the music volume and kept playing even at zero. This comes from the base game. In Godhome it now follows the music volume; the fight in a normal save is unchanged.
- **Pausing.** The ambience in the Hollow Knight rooms kept playing while the game was paused or the inventory was open. It now stops, as the rest of the game's sounds do.

修好神居里剩下几种不受音量设置管的声音。存档不用动。

- **音效音量。** 前作神居里有几种声音只跟主音量走，不跟音效音量走：发现隐藏区域或打通暗墙的提示音、万神殿门上锁图标的声音、坐长椅更新地图的声音。把音效调低，它们还是满音量。现在都跟着音效音量走。
- **音乐音量。** 伏特维姆那一战里有一层音乐不跟音乐音量走，拉到 0 还在响。这是游戏原本的问题，现在在神居里会跟着走，普通存档里的那一战没有改。
- **暂停。** 暂停或者打开物品栏时，前作房间的环境声还一直响。现在和游戏里别的声音一样会停下。

## 0.23.0 (2026-12-17)

A new pantheon results screen, a fix for Deep Pearl with the Mask binding, and no more slow motion before Groal the Great appears. Based on a community contribution (PR #18 by TwilightLZH). Saves need no changes; pantheon records carry over.

- **New results screen.** It shows the crest you wore in the last fight, with the four bindings arranged above it like on the door. Only the bindings from this run light up. A hitless run gets a golden glow and its own mark. The screen stays for four seconds before a key press closes it. Bindings you earned earlier still show on the door itself.
- **Deep Pearl with the Mask binding.** The shield could appear on a mask hidden by the binding, so you saw an extra empty shield or none at all. This happened between fights, after benches and after healing to full. It now always sits on your last mask.
- **Groal the Great.** The slow motion and sound that end the skipped enemy waves no longer play before Groal appears, so the fight starts about a second sooner.

万神殿换了新的结算画面，修好面具束缚下的深海珍珠，伟大的格洛出场前不再有慢动作。基于社区贡献（PR #18，TwilightLZH）。存档不用动，万神殿纪录照常保留。

- **新的结算画面。** 中间是最后一战装着的纹章，四种束缚照门顶的样子排在上方，只亮这一次带上的。无伤通关有金色光晕，另外标出“无伤”。画面停留 4 秒后才能按键关掉。以前拿到过的束缚，照旧在门顶上看。
- **面具束缚下的深海珍珠。** 护盾会跑到被束缚藏起来的面具上，看起来多出一个空护盾，或者护盾不见了。换场、坐长椅和回满血后都可能出现。现在护盾总在最后一格血上。
- **伟大的格洛。** 前面的小怪已经跳过，但小怪战结束的慢动作和音效还会在格洛出场前放一遍。现在去掉了，开场少等大约 1 秒。

## 0.22.0 (2026-12-16)

Pantheons II–V have a new order, ten fights have more health, and the shortcut to the rooftop hot spring opens. Based on a community contribution (PR #17 by TwilightLZH). Saves need no changes; pantheon records carry over.

- **Rooftop hot spring shortcut.** In Hollow Knight's Godhome, four needle strikes from the shaft side now open the hidden wall left of the rooftop hot spring (#16).
- **Widow keeps your silk count.** In pantheons, the silk you have left after Widow carries into Phantom instead of being refilled. Statue fights are unchanged.
- **New pantheon order.** Pantheons II, III and IV are reordered, and the Pantheon of Pharloom follows with its usual alternate fights. Summoned Saviour moves to II, Gurr the Outcast to III and Bell Eater to IV. The number of fights and the rest stops are unchanged.
- **More health.** Moss Mother (600, or 400 each for the pair), both Skull Tyrants (750), Fourth Chorus (500), Lace's first fight (750), Great Conchflies (600 shared), Widow (850), Dreadclaw (1,250) and Grand Mother Silk (2,000 over six phases). Phase changes scale along. The same values apply at the statues.
- **Installer.** UnitySceneRepacker is now required and the one-click installer adds it for everyone, even without *Hollow Knight*. If it cannot be downloaded or installed, the installer stops, says why, and leaves your current version of the mod in place. An incomplete copy is repaired, and a newer version is never replaced by an older one. Thunderstore installs get it as a dependency too.

第二到第五万神殿换了出场顺序，十场 Boss 战加了血，屋顶温泉的捷径能打通了。基于社区贡献（PR #17，TwilightLZH）。存档不用动，万神殿纪录照常保留。

- **屋顶温泉的捷径。** 前作神居里，从竖井一侧用织针敲四下，就能打通屋顶温泉左边的暗墙（#16）。
- **黑寡妇之后灵丝照实带走。** 万神殿里打完黑寡妇不再回满灵丝，剩多少就带多少进幽影战。雕像单挑照旧。
- **万神殿换了顺序。** 第二、三、四殿重新排过，第五殿跟着调整，替代战照旧。蒙召救主挪到第二殿，被放逐的格尔挪到第三殿，噬钟者挪到第四殿。场数和休息点不变。
- **血量提高。** 苔藓之母 600（双生各 400），颅骨暴君两个形态各 750，第四圣咏团 500，初见蕾丝 750，巨型螺蝇共用 600，黑寡妇 850，恐怖之爪 1250，崇高圣母灵丝六阶段共 2000。换阶段的血线按比例跟着调。雕像单挑也是这个血量。
- **安装脚本。** UnitySceneRepacker 现在是必需的，没装《空洞骑士》也会一起装上。它下载不了或装不上时，安装会停下并说明原因，模组留在原来的版本。已经装了但文件不全的会重新装好，装着更新版本的不会被换回旧版。从 Thunderstore 安装时也会自动带上。

## 0.21.2 (2026-12-14)

Hollow Knight's Godhome follows your volume settings.

- **Hollow Knight sounds were too loud.** In the Hollow Knight Godhome, sounds that come with Hollow Knight's scenes (the ding when you switch a statue, doors, the hall's ambience) ignored the game's volume settings and always played at full volume. They now go through the same mixing as the game's own sounds, so the master and sound effects volume apply to them too.

前作神居的声音跟着音量设置走。

- **前作的声音太响。** 前作神居里跟前作场景一起来的声音（切换雕像的“叮”、门、大厅的环境声）不受游戏的音量设置管，一直是满音量。现在它们和游戏自己的声音走同一套混音，主音量、音效音量都管得到。

## 0.21.1 (2026-12-14)

The one-click installer is reliable for updates. Before this, it could report success while the game kept loading the old version. The mod itself is unchanged.

- **Checks the package first.** Every file is compared with a list made when the package was built, and the versions must agree. If the zip was extracted over an older copy and some files were not replaced, the installer stops and asks for a fresh folder. It no longer says “installed”.
- **Swaps the whole folder.** The new version is copied to a staging folder and checked, then swapped in as a whole. If a file is in use, nothing changes; if the swap fails, the old version is put back. Before this, a locked file could leave the mod half deleted. DataManager and I18N are updated the same way. Files left over from older versions are removed too. If the old folder holds files that are not part of the mod, the whole old folder is kept in `BepInEx\Godhome-backup`.
- **Old copies.** Other copies of the mod in the game, such as a zip extracted into `BepInEx\plugins` or a renamed DLL, are moved to `BepInEx\Godhome-backup` after asking. Nothing is deleted.
- **Verifies the result.** After installing, the installer confirms that BepInEx will load this version, that every file matches and that the dependencies are there. If not, it says the mod is not ready instead of “All done”.
- **Safer prompts.** When no one can answer (the input ends), every question counts as “no”. Two installers working on the same game at once are refused.
- **More than one game folder.** The installer lists them and asks which one to use, with the one Steam launches first. Before this, it silently used the first one it found. A Steam library on a drive that is no longer there, such as an unplugged USB drive, no longer stops the installer with an error.
- **Downloads first.** Everything is downloaded before the game folder is touched. If UnitySceneRepacker (optional) cannot be downloaded, it is skipped with a note instead of stopping the update. An older DataManager or I18N kept in another folder no longer stops the install either.
- **Clearer messages.** The installer warns about downgrades, games older than 1.1.33339, copies managed by a mod manager, and folders it cannot write to. On Linux, a Windows game folder run through Proton is recognized and explained. On Windows it writes `BepInEx\Godhome-install.log` for bug reports.

一键安装更新时不会再出错。以前它可能提示“装好了”，游戏加载的却还是旧版。模组本身没改。

- **先核对安装包。** 每个文件都和打包时的清单比对，版本也要对得上。解压到装过旧版的文件夹、有文件没覆盖时，安装会停下来，请你解压到新的空文件夹，不再提示“装好了”。
- **整个文件夹一起换。** 新版先复制到暂存区并核对，再整个换进去。有文件被占用时什么都不改，中途失败就换回旧版。以前文件被占用时，模组可能被删掉一半。DataManager、I18N 也这样换。旧版本留下的多余文件一起清掉；旧文件夹里有不是模组的文件时，整个旧文件夹留在 `BepInEx\Godhome-backup`。
- **旧副本。** 游戏里别处的旧副本（比如把压缩包解压进了 `BepInEx\plugins`，或者改了名的 DLL），问过以后挪到 `BepInEx\Godhome-backup`，不删除。
- **装完核对。** 确认 BepInEx 实际会加载的就是这一版，每个文件都和清单一样，前置都在；不是的话明确说“没装好”，不再说“装好了”。
- **提问更稳妥。** 没人回答（输入结束）时一律按“否”处理。两个安装同时改同一份游戏会被拦下。
- **不止一份游戏。** 列出来让你选，Steam 启动的那份排第一。以前直接用找到的第一份。Steam 库在一个已经不在的盘上（比如拔掉的移动硬盘）时，安装不再直接报错停下。
- **先下载。** 要下载的都下好再动游戏文件夹。UnitySceneRepacker（可选）下载不了只提醒一句，不再挡住更新；别的文件夹里有旧版 DataManager、I18N 也不再挡住安装。
- **提示更清楚。** 降级、游戏版本早于 1.1.33339、模组管理器里另有一份、写不进游戏文件夹，都会提醒。Linux 上用 Proton 跑的 Windows 版游戏文件夹会认出来并说明怎么装。Windows 上安装记录写进 `BepInEx\Godhome-install.log`，报问题时可以附上。

## 0.21.0 (2026-12-13)

Pantheons rearranged, the hot springs refill Flea Brew, and fall protection on two high arenas. Based on a community contribution (PR #12 by TwilightLZH). Saves need no changes; pantheon records carry over (best times are kept, so the shorter pantheons are easier to beat).

- **Pantheons rearranged.** Pantheons I–IV now have 12 fights each with a rest stop after the 6th; the Pantheon of Pharloom has 48 fights with a rest stop every 6. Cogwork Clapper, Plasmified Zango and Captain Blueblood's assault on Pharloom Bay are no longer in the pantheons; their statues stay in the Hall of Gods. Boss health is unchanged.
- **Hot springs refill Flea Brew.** Soaking in a spring now refills Flea Brew (uses and reserve) along with red tools. The Lifeblood Syringe is still refilled only on benches, since springs do not clear lifeblood.
- **Fall protection for Pinstress and Abersham.** Falling off the platform during the fight costs one hit, like spikes, and puts you back at the entry point. Abersham's nest no longer has invisible walls, so you can chase it off the edge.
- **Exits sealed more thoroughly** in five open arenas (Skull Tyrant, Moorwing, Watcher at the Edge, Seth, Plasmified Zango).

万神殿重排，温泉补跳蚤秘酿，两处高台加坠落保护。基于社区贡献（PR #12，TwilightLZH）。存档不用动，万神殿纪录照常保留（最快时间不清零，变短的几个万神殿更容易刷新）。

- **万神殿重排。** 前四个万神殿各 12 场，打完第 6 场休息；纺络万神殿 48 场，每 6 场休息一次。机枢击钹者、生质异化的赞戈、蓝血船长（纺络湾袭击）不再在万神殿里，手办屋里的雕像照旧能打。Boss 血量没变。
- **温泉补跳蚤秘酿。** 泡温泉时除了红工具，跳蚤秘酿的次数和储液也补满。血液针剂照旧只在长椅补（温泉不清蓝血）。
- **针姬、阿伯沙姆的坠落保护。** 战斗中从平台掉下去，按尖刺扣一下血，回到入场的位置。阿伯沙姆的鸟巢去掉了两边的空气墙，可以追出平台。
- **五处开放战场的出口封得更彻底**（颅骨暴君、荒沼翼主、边陲守望者、赛斯、生质异化的赞戈）。

## 0.20.0 (2026-12-12)

Sea of Sorrow comes to the Godhome: its six boss fights get statues and join the pantheons. The version jumps from 0.14 to 0.20 for the new content. Needs game version 1.1.33339 or later. Saves need no changes; pantheon records carry over (best times on the longer pantheons are kept as they were).

- **Six new boss fights.** Captain Blueblood (the assault on Pharloom Bay, and the final battle on Hatchery Rock), Dreadclaw, Abersham the Insatiable, Plasmalax and Plasmidia. Plasmidia comes out without the fishing rod. Blueblood's two fights share one statue with a lever.
- **Statues.** The Hall of Gods now has 24 statues on each floor (48 in all), slightly closer together; the Sea of Sorrow statues stand at the end of the upper floor, before Huge Flea and Grand Mother Silk. In the Loom sanctum they are the last statues in the gallery.
- **Pantheons.** The new fights join the pantheons by difficulty: the Performer gains Blueblood's assault and Dreadclaw (14 fights), the Singer gains Abersham and Plasmalax (13), the Watcher gains Plasmidia and Blueblood's final battle just before Lost Lace (12), and the Pantheon of Pharloom now has 51 fights. Rest stops moved with them.
- **Leaving a fight while swimming.** Since 1.1, Hornet could arrive in the lobby unable to move if a fight ended while she was swimming (Plasmalax is fought in deep water). She now leaves the water first.
- **No-hit record.** Some attacks take health without a normal hit, such as Plasmidia's grab. They now count as being hit, so a pantheon run where one of them landed no longer earns the no-hit record.

“悲恸之海”进神居：6 场新 Boss 战有了雕像，也进了万神殿。版本号从 0.14 直接跳到 0.20。需要游戏 1.1.33339 或更新。存档不用动，万神殿纪录照常保留（变长的几个万神殿，最快时间也照旧保留）。

- **6 场新 Boss 战。** 蓝血船长（纺络湾袭击、孵育崖决战两场）、恐怖之爪、贪食者阿伯沙姆、生质拉克斯、生质迪娅。生质迪娅不用钓竿就会出来。蓝血船长两场共用一尊带拉杆的雕像。
- **雕像。** 手办屋上下两层各 24 尊（共 48 尊），间距稍微收窄；悲恸之海的雕像排在上层末尾、巨蚤和崇高圣母灵丝前面。织忆圣所里排在长廊最后。
- **万神殿。** 新 Boss 按难度插进去：伶人万神殿加蓝血船长（纺络湾袭击）和恐怖之爪（14 场），歌者万神殿加阿伯沙姆和生质拉克斯（13 场），守望万神殿加生质迪娅和蓝血船长决战（在失心蕾丝前面，12 场），纺络万神殿变成 51 场。休息点跟着挪。
- **游着泳离开战斗。** 1.1 起，战斗结束时大黄蜂正在游泳的话，回到大厅会动不了（生质拉克斯就在深水里打）。现在离场前先出水。
- **无伤纪录。** 有些招式不走普通的挨打就直接扣血，比如生质迪娅的抓取。现在也算受伤，被这类招式打中的万神殿连战不再记成无伤。

## 0.14.1 (2026-12-12)

Works with the Sea of Sorrow update (game version 1.1.33339). On 1.1.33339, 0.14.0 and earlier do not load at all, so update the mod together with the game; if you stay on the old game version 1.0.30000, keep 0.14.0. Saves need no changes; pantheon records carry over.

- **Updated for game 1.1.33339.** The update changed how Hornet dies, how water surfaces work and how the camera limits are stored. One of the mod's changes no longer found its target, so the game left the whole mod out. The mod now follows the new game code. Statues, pantheons, bindings, the Hollow Knight Godhome and the settings rows work as before.
- **Hollow Knight hot springs.** Hornet still floats in the springs of the Hollow Knight Godhome. The update's fishing does not work in those springs.
- **Sea of Sorrow is not in the Godhome yet.** Its new bosses have no statues or pantheon places so far.
- **Building from source.** There is no Silksong.GameLibs package for 1.1.33339 yet. `scripts/make-reflibs.ps1` generates the game references from your own game; see the README.

适配“悲恸之海”更新（游戏版本 1.1.33339）。在 1.1.33339 上，0.14.0 和更早的版本整个加载不上，游戏更新了 mod 也要一起更新；还在玩旧版 1.0.30000 的，继续用 0.14.0。存档不用动，万神殿纪录照常保留。

- **适配游戏 1.1.33339。** 这次更新改了大黄蜂的死亡、水面和镜头边界的写法。mod 的一处改动找不到目标，游戏就把整个 mod 撇下了。现在跟上了新版的游戏代码。雕像、万神殿、束缚、前作神居和设置菜单里的选项都和以前一样。
- **前作温泉。** 大黄蜂在前作神居的温泉里照样浮在水面上。这次更新加的钓鱼在这些温泉里不能用。
- **悲恸之海还没加进神居。** 新 Boss 暂时没有雕像，也不在万神殿里。
- **从源码构建。** Silksong.GameLibs 还没有 1.1.33339 的版本，`scripts/make-reflibs.ps1` 从你自己的游戏生成引用程序集，见 README。

## 0.14.0 (2026-12-10)

A third choice for the Godhome battle music, and TwilightLZH's crest binding (PR #11) as an option next to the tools binding. Both are rows in the game's own settings menus. Saves need no changes; pantheon records carry over.

- **Godhome battle music: All.** "Godhome Battle Music" in the game's Sound settings now has three choices. Godhome is the default and works as before: Pinstress, Shakra, Garmond & Zaza and Lost Garmond fight to the Godhome battle track. All gives the track to every boss without a theme of its own; bosses that have one, such as Lace, the Last Judge or Grand Mother Silk, keep it. Original turns it off. If you had turned the old switch off, it becomes Original.
- **Third binding: tools or crest.** "Third Binding" in the game's Game settings picks what the third pantheon binding seals. Tools is the default and works as before: every tool falls silent, silk skills still work. Crest is TwilightLZH's crest binding: blue and yellow slots are sealed; the Shaman crest keeps its neutral and up silk skills, the Architect crest its neutral and up red tools, and the other crests one silk skill and one red tool. Empty slots are not refilled. The choice is fixed when a challenge begins. The door panel, the door marks, the binding stand and the results screen show the matching icon, and clear records count both as the same binding.
- **Also from PR #11.** Shell shards are no longer endless: the Godhome save starts with 800, and beginning a challenge or resting at a bench tops them back up to 800, so crafting tools costs shards as usual. Rosaries stay free for the Rosary Cannon. Sister Splinter has 560 health instead of 750. In the Skull Tyrant fight in Bone Bottom you no longer slow to a walk in part of the arena.
- **A tool could be equipped twice while a binding was on.** With the tools binding (since 0.10) and with the crest binding, the inventory treated your equipped tools as unequipped, so the same tool could go into a second slot. The inventory now sees your real loadout; the binding still applies in fights and on the HUD.
- **The Godhome track no longer restarts** when a fight moves from one replaced track to the next.

神居战斗音乐多了第三个选项；TwilightLZH 的纹章束缚（PR #11）成了可选项，和工具束缚二选一。两项都是游戏自己设置菜单里的一行。存档不用动，万神殿纪录照常保留。

- **神居战斗音乐：全部。** 游戏“声音”设置里的“神居战斗音乐”现在有三个选项。“神居”是默认，和以前一样：针姬、沙克拉、加蒙德与扎扎、失心加蒙德放神居战斗曲。“全部”让所有没有专属战斗曲的 Boss 都放神居战斗曲；有专属曲的（比如蕾丝、末代裁决者、崇高圣母灵丝）照放自己的。“原版”就是不换。以前关掉了旧开关的，会变成“原版”。
- **第三种束缚：工具或纹章。** 游戏“游戏”设置里的“第三种束缚”决定万神殿第三种束缚封的是什么。“工具”是默认，和以前一样：所有工具失去作用，丝技照常。“纹章”是 TwilightLZH 做的纹章束缚：黄、蓝槽封住；萨满纹章留无方向和向上的两个丝技，建筑师纹章留这两个方向的红工具，其他纹章各留一个丝技和一件红工具。空槽不递补。挑战开始时定下用哪种。门前面板、门上的记号、束缚台和结算画面都显示对应的图标，完成记录里两种算同一种束缚。
- **PR #11 的其他改动。** 甲壳碎片不再无限：神居存档一开始有 800，开始挑战或坐长椅时补回 800，打造工具照常扣碎片。念珠照旧免费，给念珠炮用。碎裂者长姊的血量从 750 降到 560。骸底镇的颅骨暴君战里，场地的一部分不再把你变成走路。
- **开着束缚时，同一件工具能装进两个槽。** 开工具束缚（0.10 起）或纹章束缚时，物品栏把已经装上的工具当成没装，同一件工具能再装进一个槽。现在物品栏照你真实的配装判断；战斗里和 HUD 上照样受束缚。
- **神居战斗曲不再从头放。** 一场里从一首被换的曲子换到下一首时，神居战斗曲接着放。

## 0.13.2 (2026-12-10)

Three fixes from player feedback. Saves need no changes; pantheon records carry over.

- **Binding as a pantheon fight ends now counts.** If you bound just as a fight was won, the masks you healed, and the tools the Architect crest crafts when you bind, were taken back when the next fight began. They now carry over to the next fight, and the silk the bind cost is spent as usual.
- **The shaft to the fifth door.** Once the fifth door is open, climbing to the top of the shaft on the left of the Hollow Knight Godhome atrium now takes you up to the roof, like the hidden path does. Before, there was nothing up there.
- **Plasmified Zango no longer heals in pantheons.** He heals whenever he goes a moment without being hit, and with the needle binding or a low-damage loadout you could not out-damage it. In pantheons he no longer heals; his statue fight is unchanged.

三处玩家反馈的修复。存档不用动，万神殿纪录照常保留。

- **一场结束时的缚丝算数了。** 万神殿里赶在一场打赢时缚丝，回的面具，还有建筑师纹章缚丝时现场打造的工具，到下一场开始时会被收回。现在会带到下一场，缚丝花的丝照常扣。
- **竖井也通第五扇门。** 第五扇门开了以后，从前作神居前厅左边的竖井爬到顶上也能上屋顶，和隐藏通道一样。以前爬上去什么都没有。
- **万神殿里生质异化的赞戈不再回血。** 他只要一会儿没挨打就回血，开着织针束缚或者配装伤害低时打不过回血。万神殿里他不再回血；雕像单场照原版。

## 0.13.1 (2026-12-09)

Falling off no longer ends Garmond & Zaza's spar. Saves need no changes; pantheon records carry over.

- **Garmond & Zaza keep fighting when you fall off.** In the original game, Garmond calls off the spar when you leave the area around him: he heals to full, walks back and offers the spar again. In the Godhome, falling off the platform into the spikes set this off, so you had to talk to him again and restart the fight against a fully healed Garmond. In the Godhome he now keeps fighting.

掉下平台不再中断加蒙德与扎扎的切磋。存档不用动，万神殿纪录照常保留。

- **掉下平台，加蒙德与扎扎照样接着打。** 原版里你离开了加蒙德身边的切磋范围，他就取消切磋：回满血、走回原位，再问你要不要切磋。在神居里掉下平台、掉进刺坑也会这样，只能重新对话，对着回满血的加蒙德从头打。现在神居里他会接着打。

## 0.13.0 (2026-12-08)

A broad audit and clean-up contributed by Nanagokyuu (PR #10), with one follow-up fix of ours. Saves need no changes; pantheon records carry over.

- **More complete kit.** The Godhome save now also has the Plasmium Gland and the White Flower.
- **No tutorial pop-ups in the Godhome save.** Button reminders (such as "bind to heal") and tool tutorials no longer pop up in the middle of fights. Normal saves are not affected.
- **Lobby benches refill tools and liquids without Hollow Knight too.** This already worked in the Hollow Knight Godhome lobby; the bench in the lobby used when Hollow Knight isn't installed now does it as well.
- **Statue wins are fairer.** A single statue fight is now recorded as won when you leave the arena, about 1.5 seconds after the boss falls. If you go down in that moment, for example together with the boss, it no longer counts as a clear. Quitting to the title after winning still keeps the win.
- **Garmond & Zaza's opening roar.** While they roar at the start of the fight, you can't move and they can't be hit. Before, you could land free hits during the roar.
- **Entering a fight is sturdier.** If the game heads to some other scene while you are on your way into a fight, the fight is cancelled and you go back to the lobby, instead of ending up in the wrong place.
- **Records stay with their own save.** Creating a Godhome save no longer carries over records from the slot you had open before, and records are put back if saving fails on the way to the title screen.
- **Hollow Knight Godhome fixes.** Reading the Knight's statue inscription no longer locks your controls. The copied statues in the Hall of Gods keep their own completion marks. The binding stand, the lever and the summary board look and work right.
- **Finding Hollow Knight.** More install locations are found (GOG, Game Pass, Flatpak and Snap). Hollow Knight must be the current version (built on Unity 6); the Hollow Knight content is cached again once after this update, so the first load takes a little longer.
- **Text without a translation falls back to English** instead of Chinese.
- **Settings.** Internal Debug and Safety entries are hidden from the in-game configuration manager. Debug tools are loaded only when Debug is turned on.
- **Installer.** Downloads are checked against fixed SHA-256 checksums, and BepInEx 6 and the doorstop settings are detected. Uninstalling removes only the mod's own folders and asks before deleting anything else. `install.sh` has experimental Linux/SteamOS support (not yet tested on real hardware).

由 Nanagokyuu 贡献的一次全面检查和整改（PR #10），我们在上面补了一个修复。存档不用动，万神殿纪录照常保留。

- **配装更全。** 神居存档多了血浆腺体和白花。
- **神居存档里不弹教学提示。** 战斗中不再弹按键提醒（比如“缚丝回血”）和工具教学。普通存档不受影响。
- **没装前作时，大厅长椅也补工具和液体。** 前作神居的大厅本来就会补；没装前作时用的那个大厅，长椅现在也补。
- **雕像战判胜更准。** 单个雕像战改成离场时才记胜利（Boss 倒下后约 1.5 秒）。这一下里你倒下了（比如和 Boss 同归于尽），不再算通关；赢了以后回标题，胜利照样保留。
- **加蒙德与扎扎的开场吼叫。** 开打时他们吼叫那一段，你不能动、他们也打不动。以前能趁吼叫白打几下。
- **进场更稳。** 去战场的路上游戏要切到别的场景，这一场就取消、回大厅，不会跑到错的地方去。
- **纪录只跟着自己的存档。** 新建神居存档不再带上之前打开的那个槽的纪录；回标题时存档失败，纪录会还原。
- **前作神居的修复。** 读小骑士雕像的碑文不再锁住操作；手办屋复制出来的雕像各记各的完成标记；束缚台、拉杆和总结板的显示和操作都正常了。
- **找前作。** 能找到更多安装位置（GOG、Game Pass、Flatpak、Snap）。前作要是当前版本（Unity 6）；这次更新后前作的内容会重新缓存一次，第一次加载稍慢。
- **没翻译的文字回落成英文**，以前是中文。
- **设置。** 游戏内配置管理器里不再显示内部的 Debug、Safety 项。调试工具只在打开 Debug 时才加载。
- **安装器。** 下载的文件按固定的 SHA-256 校验，能认出 BepInEx 6 和 doorstop 的设置。卸载只删模组自己的文件夹，别的都先问。`install.sh` 实验性支持 Linux/SteamOS（还没在真机上测过）。

## 0.12.9 (2026-12-06)

Hornet floats in the hot springs. Saves need no changes; pantheon records carry over.

- **Hornet floats in the hot springs** (Hollow Knight Godhome: the atrium, the roof and the pantheon rest stop). The springs only had Hollow Knight's own splashes and healing and no Silksong water surface, so Hornet stood on the bottom, under the water. In the atrium, the lake around the spring also lifted her to the Knight's floating height, and she then sank to the bottom of the lake. Each spring now has a Silksong water surface at its waterline; in the atrium it covers the whole lake. Hornet floats with Silksong's hot-spring animations, can swim and jump out, and still heals while floating. Healing still counts only the spring itself, not the rest of the lake.
- **The atrium lake no longer floods the log with errors.** Anything falling into it used to log more than twenty errors each time.

前作温泉里大黄蜂能浮起来了。存档不用动，万神殿纪录照常保留。

- **大黄蜂浮在温泉水面上**（前作神居：前厅、屋顶和万神殿的温泉休息点）。前作温泉只有前作自己的水花和回复，没有丝之歌的水面，大黄蜂就站在池底，被水盖住。前厅温泉外面那片湖还会把她抬到小骑士浮着的高度，接着她就沉到湖底。现在每处温泉都有一块丝之歌的水面，上沿就是温泉的水面，前厅连整片湖一起铺。大黄蜂用本作温泉的漂浮动画浮着，能游、能跳出来，漂着照样回血。回血范围不变，只算温泉本身，湖里别处不回。
- **前厅的湖不再刷错误日志。** 以前每次有东西落进湖里，日志里都会报二十多条错误。

## 0.12.8 (2026-12-05)

Hornet is no longer dimmed in the Hall of Gods, contributed by Nanagokyuu (PR #6). Saves need no changes; pantheon records carry over.

- **Hornet looks normal in the Hall of Gods** (Hollow Knight Godhome). The hall is lit only by its spotlights, and its ambient light is black. Silksong's shader darkens Hornet by the ambient light, so in the hall she looked much darker: a grey mask and a dull cloak. In dark Hollow Knight rooms like this one, Hornet now ignores the ambient light. The statues and the room keep their dark look, and Hornet goes back to normal as soon as you leave.

手办屋里大黄蜂不再偏暗，由 Nanagokyuu 贡献（PR #6）。存档不用动，万神殿纪录照常保留。

- **手办屋里的大黄蜂恢复正常亮度**（前作神居）。手办屋只靠聚光灯照亮，环境光是纯黑。丝之歌的着色器会按环境光压暗大黄蜂，所以她在手办屋里明显偏暗：面具发灰，披风发暗。现在在这种很暗的前作房间里，大黄蜂不受环境光影响；石像和房间照旧是暗调，一离开就恢复原样。

## 0.12.7 (2026-12-05)

Fixes for statue fights and the Hall of Gods. Saves need no changes; pantheon records carry over.

- **No white screen after First Sinner.** When First Sinner falls, her body flashes the screen white and fades it back a moment later. If the trip back to the Hall of Gods (Hollow Knight Godhome) finished loading during that moment, the white stayed and covered the whole screen. Arriving in the hall now clears it. The white-then-black fade after the Widow is handled the same way.
- **Maggots no longer follow you back.** Returning to the lobby after a fight now clears maggots picked up in the fight. Walking between lobby rooms doesn't clear them, and within a pantheon they still carry over to the next fight, as in the game.
- **The silk spool matches your silk.** After returning from a fight, the spool could keep showing the silk from the fight even though your silk was full again, or keep the length from a Silk binding. The spool is now redrawn from your actual silk and capacity when you arrive in the lobby, when each fight starts (single fights and pantheons), and at the rest stops.
- **The 7 copied statues in the Hall of Gods show their prompt.** Walking up to them showed an empty frame instead of "Challenge". They now show the same prompt as the other statues and open the challenge panel.

雕像战和手办屋的修复。存档不用动，万神殿纪录照常保留。

- **原初罪者打完不再白屏。** 原初罪者倒下时尸体会把整屏闪白，一下子再淡回去。回手办屋（前作神居）的加载正好在这一下里完成时，白幕就留下来盖住整屏。现在到了手办屋会把它掀开。黑寡妇倒下后的淡白再淡黑也一样处理。
- **蛆水不再带回来。** 打完回到大厅，战斗里沾上的蛆水会清掉。在大厅房间之间走门不清；万神殿里照游戏的规矩带到下一场。
- **丝轴和丝对得上了。** 打完回来，丝已经回满，丝轴却可能还停在战斗里的值，或者还是灵丝束缚压过的长度。现在到达大厅、每一场开打（单场和万神殿）、休息点，都按实际的丝和上限重画丝轴。
- **手办屋复制的 7 尊雕像有提示了。** 以前走近只出一个空的提示框，没有“挑战”。现在和其他雕像一样出提示，能打开挑战面板。

## 0.12.6 (2026-12-05)

Godhome battle music, and a fix for Lace's missing music. Saves need no changes; pantheon records carry over.

- **Godhome battle music.** Like Hollow Knight's Godhome, where Oro & Mato, Paintmaster Sheo and the Great Nailsage Sly fight to the Gods & Glory theme instead of a track of their own, four bosses who become opponents without a battle theme of their own now fight to a Godhome battle track in this mod: Pinstress, Shakra, Garmond & Zaza, and Lost Garmond. This applies only to fights started from the mod's Godhome save, never to your normal saves.
- **A setting for it.** The game's Sound settings have a new row under Hero Voice: "Godhome Battle Music: Godhome / Original". It looks and works like the rows above it, and Reset to Defaults sets it back to Godhome. Changing it from the pause menu during a fight switches the track right away. The value is kept in the mod's BepInEx config (`Audio.GodhomeBossMusic`).
- **Lace's first fight has its music again.** Lace starts fighting as soon as you arrive, before the room's own music has started. The room's music then arrived late and replaced her battle theme, leaving the fight silent. A room's music that arrives after a boss has started its battle theme is now ignored, and only during Godhome fights.

神居战斗音乐，修好蕾丝第一战没有音乐。存档不用动，万神殿纪录照常保留。

- **神居战斗音乐。** 前作神居里，奥罗与马托、画师希欧、大师斯莱打的是“神与荣耀”，不是自己的战斗曲。本作也有几位从 NPC 变成对手、没有自己战斗曲的，在神居里改放神居战斗曲：针姬、沙克拉、加蒙德与扎扎、失心加蒙德。只在神居存档开的战斗里换，普通存档不受影响。
- **可以选。** 游戏的“声音”设置里，“主角声音”下面多了一行“神居战斗音乐：神居 / 原版”，样式和操作跟上面几行一样，“重置为默认值”会恢复成神居。战斗中在暂停菜单里改，正在放的马上换过去。设置存在模组的 BepInEx 配置里（`Audio.GodhomeBossMusic`）。
- **蕾丝第一战有音乐了。** 蕾丝一进场就开打，比场景自己的背景乐还早；背景乐晚到，把她的战斗曲顶掉了，整场没有音乐。现在 Boss 已经放了战斗曲之后才到的场景背景乐不再放（只在神居的战斗里）。

## 0.12.5 (2026-12-05)

A fix for statue difficulty tiers. Saves need no changes; pantheon records carry over.

- **Double Weave and Severed Thread now apply to every hit.** Some boss attacks deal damage straight from the boss's script instead of through a normal hit. Examples are Lost Lace's grab-and-slash and cross slash, and Phantom's thrust when the parry misses; frost, bites and damage over time work the same way. These used to ignore the tier and always deal their base damage. They now follow the same rule as other hits: Double Weave doubles them and Severed Thread kills in one hit. This applies to statue fights in both the Hall of Gods and the Loom sanctum.
- If every hit still takes only one mask on Double Weave or Severed Thread, check for another mod that caps damage. One example is NoMore2Damage ("Invulnerable Clamp"), which turns every hit into 1 damage and overrides the tiers.

雕像难度档的修复。存档不用动，万神殿纪录照常保留。

- **重织、断丝对所有伤害都生效。** 有些 Boss 招式不走普通的受伤流程，而是由 Boss 的脚本直接扣血，例如失落的蕾丝抓住你连砍、十字斩，魅影没格挡住的刺穿；冰冻、啃咬和持续伤害也一样。这些伤害以前不看难度档，总是扣原来的量。现在和其他伤害同一个规则：重织翻倍，断丝挨一下就死。手办屋和织忆圣所的雕像挑战都一样。
- 如果选了重织、断丝，每下仍然只扣一格血，请检查有没有装压低伤害的模组。比如 NoMore2Damage（“Invulnerable Clamp”）会把每次伤害都改成 1，难度档就被它盖掉了。

## 0.12.4 (2026-12-04)

Bindings for the Hall of Gods, hot springs and lifeblood, and tougher bosses, contributed by TwilightLZH (PR #4). Saves need no changes; pantheon records carry over.

- **Bindings in the Hall of Gods** (Hollow Knight Godhome). A binding stand now stands just inside the Hall of Gods, between the record plaque and the first statue. It opens the same four-binding panel as the pantheon doors. The bindings you pick apply to every statue fight during this visit, stay set when you return from a fight, and are cleared when you leave the hall or quit the save. The Loom sanctum (used without Hollow Knight) has no stand.
- **The hot springs heal** (Hollow Knight Godhome). Soaking in one of the three springs (atrium, roof and the pantheon rest stop) restores a mask every second and silk at the Sylphsong pace. Each dip also refills your red tools, but not liquid ones, so the springs can't be used to stack lifeblood; liquids refill at benches.
- **The hot-spring rest stop keeps your health.** Arriving there no longer heals you: you keep the health, lifeblood and silk from the last fight, and soak or sit down to recover. Sitting on the bench still heals fully, clears lifeblood, and refills tools and liquids. The bench rest stop (used without Hollow Knight, or when the spring can't load) heals you on arrival as before.
- **Lifeblood for bindings.** Each binding used on a completed pantheon now counts once per door (20 in all). At 8 or more, pantheon rest stops have a lifeblood cocoon; strike it to release 3 lifeblood bugs (4 at 12 bindings, 5 at 16). With Hollow Knight installed, the lifeblood door in the atrium shows the same count and opens to the Blue Room at 8.
- **Tougher bosses.** About 20 bosses have more health in Godhome fights.
- The binding descriptions now say "for this challenge", since bindings also apply to statue fights.

手办屋束缚、温泉和蓝血，Boss 更耐打，由 TwilightLZH 贡献（PR #4）。存档不用动，万神殿纪录照常保留。

- **手办屋可以套束缚**（前作神居）。手办屋进门处、记录牌和第一尊雕像之间多了一个束缚台，打开的是和万神殿门前一样的四锁束缚面板。选好的束缚对这次进屋的所有雕像挑战生效，打完回屋还在，离开手办屋或退出存档时清空。没装前作时用的织忆圣所没有束缚台。
- **泡温泉回血回丝**（前作神居）。前厅、屋顶和万神殿休息点三处温泉，泡在水里每秒回一格血，灵丝照风灵谣的节奏回。每次下水还补一次红工具，药液类不补（免得在温泉里反复喝、泡、叠蓝血），药液在长椅上补。
- **温泉休息点保留血量。** 到温泉休息点时不再直接回满：上一战剩下的血、蓝血和丝都带着，泡温泉或坐长椅再回。坐长椅照旧回满血、清蓝血、补工具和药液。备用的长椅休息点（没装前作，或温泉加载不了时用）到场就回满，和以前一样。
- **束缚换蓝血。** 通关的万神殿里用过的束缚，每扇门每种计一次（共 20）。满 8 个时，万神殿休息点会有一个蓝血茧，打开飞出 3 只蓝虫（12 个 4 只，16 个 5 只）。装了前作时，前厅的蓝血门显示同样的计数，满 8 个打开，通往蓝血房。
- **Boss 更耐打。** 约 20 个 Boss 在神居里的血量调高。
- 束缚说明从“这次万神殿连战”改成“这次挑战”，因为手办屋的雕像挑战也能套束缚。

## 0.12.3 (2026-12-04)

macOS support, contributed by Nanagokyuu (PR #3). Gameplay is unchanged; saves and pantheon records carry over.

- **The archive now includes `install.sh` for macOS.** Open Terminal in the extracted folder and run `bash install.sh`: it installs BepInExPack and the dependencies from Thunderstore (plus UnitySceneRepacker when Hollow Knight is installed), then copies the mod. `bash install.sh --uninstall` removes it, and `--game-dir "<game folder>"` points it at a game installed elsewhere. On Apple Silicon, launch through Rosetta 2 (see the README). Tested on macOS by the contributor. The Windows install is unchanged.
- Hollow Knight is also found in the macOS and Linux Steam libraries and as `hollow_knight.app`. `Hk1GameDir` in the config may now be wrapped in quotes or point at `hollow_knight_Data` itself.
- On macOS the Loom menus use PingFang, Hiragino Sans GB or STHeiti for Chinese text.

支持 macOS，由 Nanagokyuu 贡献（PR #3）。玩法没有改动；存档不用动，万神殿纪录照常保留。

- **压缩包里多了 macOS 用的 `install.sh`。** 在终端进入解压后的文件夹运行 `bash install.sh`：它会从 Thunderstore 装 BepInExPack 和前置插件（有前作时还装 UnitySceneRepacker），再复制模组。卸载用 `bash install.sh --uninstall`，游戏装在别处加 `--game-dir "游戏文件夹"`。Apple Silicon 要用 Rosetta 2 启动（见 README）。macOS 由贡献者实测。Windows 的安装方式没变。
- 找前作时也会查 macOS、Linux 的 Steam 库和 `hollow_knight.app`。配置里的 `Hk1GameDir` 可以带引号，也可以直接填到 `hollow_knight_Data`。
- macOS 上织忆界面的中文用苹方、冬青黑体或华文黑体显示。

## 0.12.2 (2026-12-03)

- **The benches in the Hollow Knight Godhome lobby now restore silk and tools**, like the hot-spring bench at the pantheon rest stops. Sitting down refills your tools at once, and silk comes back one segment at a time at the Sylphsong pace, with its glow and sound. Before, these benches only restored health. Sitting, saving and getting up work as before. The Loom sanctum bench (used without Hollow Knight) already did this and is unchanged.

- **前作神居大厅的长椅现在也会回灵丝、补工具**，和万神殿休息点的温泉长椅一样：坐下后工具马上补满，灵丝照风灵谣的节奏一格一格回满，有光效和音效。以前这几张长椅只回血。坐下、存档、起身和以前一样。没装前作时用的织忆圣所长椅本来就会补，没有变。

## 0.12.1 (2026-12-01)

- **Mask binding caps masks at 5** (0.12.0 set it to 4). Nothing else changed: Bind still heals 3 masks under the silk binding.

- **面具束缚改为最多 5 格**（0.12.0 是 4 格）。其余不变：套着灵丝束缚时缚丝照样回 3 格。

## 0.12.0 (2026-12-01)

Bindings back to their earlier values. Saves need no changes; pantheon records carry over.

- **Silk binding no longer reduces healing.** Bind heals 3 masks again (Multibinder 2 + 2), and Beast and Witch crest heal caps are back to normal. Silk binding only caps the spool at 9 silk, as before 0.10.8.
- **Mask binding caps masks at 4 again** (it was 5 since 0.10.7).
- The silk binding description on the pantheon doors no longer mentions healing.

束缚改回原来的数值。存档不用动，万神殿纪录照常保留。

- **灵丝束缚不再减少回血。** 缚丝又回 3 格（多重缚丝器 2 + 2），兽类、巫类纹章的命中回血上限也恢复原样。灵丝束缚只把丝轴压到 9 格，和 0.10.8 以前一样。
- **面具束缚改回最多 4 格**（0.10.7 起是 5 格）。
- 万神殿门上灵丝束缚的说明去掉了回血的内容。

## 0.11.0 (2026-12-01)

Fix for PCs without Hollow Knight. Saves need no changes.

- **The title screen no longer gets stuck when Hollow Knight is not installed.** Without Hollow Knight the installer skips UnitySceneRepacker, and with 0.10.9 and earlier the title then showed only the logo and the menu never came up. A debug-only part of the mod referenced UnitySceneRepacker types in a way that made the game's own startup scan of all types fail without that plugin. PCs with Hollow Knight installed were not affected.
- If "模式选择" shows only Classic and Steel Soul, with no Loom of Recollection, the mod did not load. A fresh install with the 0.10.4–0.10.8 one-click installer left DataManager missing (fixed in 0.10.9): run this version's install.bat again.
- Packaging now checks the built plugin for such references, and if any plugin type fails to load, the log names it.

没装前作的电脑上的修复。存档不用动。

- **没装前作《空洞骑士》时，标题画面不会再卡住。** 没有前作时安装脚本不装 UnitySceneRepacker。0.10.9 及以前，这时标题画面只有标志，菜单一直出不来：模组里一段调试用的代码引用了 UnitySceneRepacker 的类型，缺了这个插件，游戏启动时扫描全部类型就会出错。装了前作的电脑不受影响。
- 新建存档的“模式选择”里只有“经典”和“钢铁之魂”、没有“织忆圣所”，说明模组没加载上。用 0.10.4–0.10.8 的一键安装在全新电脑上装的，DataManager 没装上（0.10.9 已修）：用这一版的 install.bat 再装一遍。
- 打包时会检查插件里有没有这类引用；插件里万一有类型加载不了，日志会写明是哪个。

## 0.10.9 (2026-11-30)

One-click installer fix, plus small fixes from the 0.10.8 review. Saves need no changes.

- **The one-click installer works on a fresh install again.** Since 0.10.4 it stopped with "DataManager was not installed" on a PC that never had DataManager: that package keeps its DLL at the top level next to a `plugins/languages` folder, and only the folder was copied. If you got around it by placing the DLL by hand, nothing to do.
- **Pantheon times no longer include a stalled load.** When the game freezes for a while during a load (for example after switching windows), that time is no longer added to the pantheon time and best record, and a fight time can no longer come out negative.
- **A stall while a boss's extra scene loads no longer sends you back to the lobby** with an arena error. The other waits (results screen, HUD, hub bench) ignore such stalls too.
- **The arena entry input fallback only steps in when Hornet never gets control after entering.** It no longer cuts short a hit recoil, a Bind or a hard landing in the first seconds of a fight.
- **Hall of Gods (Hollow Knight Godhome):** if you leave the workshop before every statue is carved on the first visit, carving resumes on the next visit, so second-form statues get their own art instead of keeping the first form's.
- The four binding descriptions use the same wording. The installer and readme call the new-game menu "模式选择", as the game does.
- Small robustness fixes: the roof lever and platform, statue pedestals, the rest bench, and boss intro input locks are released before a rest stop.

一键安装修复，以及 0.10.8 审查里的几处小修。存档不用动。

- **一键安装在全新电脑上又能装完了。** 0.10.4 起，没装过 DataManager 的电脑会停在“DataManager 没装上”：这个包的 dll 放在最外层，旁边还有一个 `plugins/languages` 文件夹，以前只复制了那个文件夹。手动放过 dll 绕过去的，不用再动。
- **万神殿用时不再算进加载时卡住的时间。** 加载时游戏卡了一阵（例如切了窗口），这段不再加进万神殿用时和最佳纪录；单场用时也不会再是负数。
- **Boss 的附加场景加载时卡一下，不再报场地出错回大厅。** 结算、HUD、大厅长椅的等待也一样不算这种卡顿。
- **进场后的操作兜底只在大黄蜂进场后一直拿不到操作时才出手**，不再打断开战头几秒里的受击后坐、缚丝和重落地。
- **前作神居手办屋**：第一次进屋没等石像雕完就离开的，下次进屋接着雕，第二形态的雕像会换成自己的石像，不再一直用一形态的。
- 四种束缚的说明统一了写法。安装脚本和说明里的“选择模式”改成游戏里实际显示的“模式选择”。
- 几处健壮性小修：屋顶拉杆和平台、雕像台座、休息点长椅；去休息点前还掉 Boss 开场演出的输入锁。

## 0.10.8 (2026-11-30)

Pantheon routes, boss health and bindings reworked; arena, rest stop and Hall of Gods fixes. Based on a community contribution (PR #2 by TwilightLZH). Saves need no changes; earlier pantheon records carry over to the new routes.

Pantheons:

- **New routes.** Pantheons I–IV now have 12 / 12 / 11 / 10 fights with one rest stop each; Pantheon V has 45 fights and seven rest stops (after fights 6, 12, 18, 24, 30, 35 and 40). Cogwork Clapper joins Pantheons II and V. Pantheon V uses the harder variant where a boss has two (Moss Mother duo, Skull Tyrant invasion, Savage Beastfly rematch).
- **Health adjusted for 14 fights** (statue fights too), with phase thresholds moved to match: Moss Mother 120 → 520, Bell Beast 150 → 540, Lace 250 → 600, Fourth Chorus 500 → 400, Widow 360 → 720, Phantom 650 → 520, Forebrothers 720 / 520 → 648 / 468, Crawfather 1300 → 1100, Garmond and Zaza 460 → 700, Cogwork Clapper 190 → 270 each, Palestag 480 → 600, Crust King Khann 1650 → 1500, Summoned Saviour 500 → 840, Moss Mother duo 350 → 280 each.
- **Needle binding caps the needle's upgrade level at 2** for the run instead of capping damage at 13, so everything that scales with the needle follows.
- **Silk binding also heals one mask less per Bind** (Bind 3 → 2, Multibinder 2 + 2 → 1 + 2, Beast and Witch crest heal caps one lower).
- **Tool uses carry over between fights** and are refilled at rest stops, like health and silk.
- **Rest stops:** health and tools are restored on arrival. Silk is kept from the last fight and comes back while you sit on the bench (Sylphsong). Rest benches never become the respawn point.
- **Grand Mother Silk and Skarrsinger Karmelita start on their own** once you land; the challenge prompt is gone.
- **Phantom ends when its health reaches zero,** without the final parry sequence.
- **Input is held during long boss intros** (First Sinner, Grand Mother Silk, Lost Lace), so Hornet cannot wander into the intro.
- **Arena fixes:** Fourth Chorus and the Savage Beastfly rematch keep you inside the fight area; Fourth Chorus's lava platforms no longer stay in the Beastfly rematch; Garmond and Zaza and Bell Eater start reliably; The Unravelled's hatch is closed on every entry; entry points moved for Lost Garmond, Pinstress, Bell Eater and Lost Lace.
- **Hornet no longer stays frozen after entering an arena** while still moving from the previous fight (dashing or diving out).
- **A pantheon run is no longer dropped as "scene change never finished"** when the game clock jumps after a stall (for example after switching windows during a load). The Godhome transition effect is no longer cut short by the same jump.

Hall of Gods and hub (Hollow Knight Godhome):

- **Loading a save puts you straight into the hub,** on the hub bench you last sat on.
- **The roof shortcut works:** striking the roof lever drops the vine platform, and it stays down.
- **Statues are laid out evenly** in two rows, each standing on its pedestal. Statues appear one by one as they are carved instead of behind a black screen, and are cached on disk, so later visits are instant.
- **Single-form statues no longer show the red dream particles,** and no statue is hidden behind a foreground pillar.
- **Returning from a statue fight** hands the statue back for inspection as soon as you have control.
- **The Godhome save card** in the save list shows the Loom of Recollection name and background.
- **The log no longer reports `Failed to call function SaveGame`** each time you return to a pantheon door.

万神殿路线、Boss 血量和束缚调整；场地、休息点、手办屋修复。基于社区贡献（PR #2，TwilightLZH）。存档不用动，以前的万神殿纪录沿用到新路线。

万神殿：

- **新路线**：前四个万神殿改为 12 / 12 / 11 / 10 场，各有一个休息点；第五万神殿 45 场、七个休息点（第 6、12、18、24、30、35、40 场之后）。机枢击钹者加入第二、第五万神殿。有两个版本的 Boss，第五万神殿用更难的那个（双苔母、颅骨暴君入侵、远野再临的兽蝇）。
- **14 场 Boss 调整血量**（雕像战也生效），阶段线一起调：苔藓之母 120 → 520，钟道兽 150 → 540，蕾丝 250 → 600，第四圣咏团 500 → 400，黑寡妇 360 → 720，幽影 650 → 520，监工兄弟 720 / 520 → 648 / 468，鸦虫教父 1300 → 1100，加蒙德 & 扎扎 460 → 700，机枢击钹者每只 190 → 270，苍白苜鹿 480 → 600，壳王卡汗 1650 → 1500，蒙召救主 500 → 840，双苔母每只 350 → 280。
- **织针束缚改为连战期间织针最高 2 级**，不再是伤害封顶 13：跟着织针等级算的都一起降。
- **灵丝束缚另外每次缚丝少回一格血**（普通缚丝 3 → 2，多重缚丝器 2 + 2 → 1 + 2，兽类、巫类纹章缚丝回血的上限各少一格）。
- **工具的剩余次数跨场携带**，到休息点才补，和血、丝一样。
- **休息点**：到场回血、补工具；丝带着上一场剩下的，坐上长椅后由风灵谣慢慢回。休息点的长椅不会变成复活点。
- **崇高圣母灵丝、斯卡尔歌后卡梅莉塔落地后自动开打**，不用再按“挑战”。
- **幽影血量归零就判胜**，不再打最后那段弹反。
- **较长的 Boss 开场演出期间锁住输入**（原初罪者、崇高圣母灵丝、失心蕾丝），人不会在演出里乱跑。
- **场地修复**：第四圣咏团、远野再临的兽蝇把人留在战斗范围里；兽蝇的场地里不再留着第四圣咏团的熔岩平台；加蒙德 & 扎扎、噬钟者稳定开战；失缚怨魂的门盖每次进场都是关着的；失心加蒙德、针姬、噬钟者、失心蕾丝的入场点调整。
- **进场后不再有一段动不了**：上一场是冲刺、下砸着离场时会这样。
- **不再误判“场景切换一直没完成”而作废连战**：游戏卡顿以后时钟一下子跳一大截（例如加载时切了窗口）会这样。前作的连战转场特效也不再因此被提前撤掉。

手办屋和大厅（前作神居）：

- **读档直接进大厅**，落在上次坐过的大厅长椅上。
- **屋顶的捷径能用了**：敲屋顶的拉杆，藤蔓平台掉下来，以后一直放着。
- **雕像等距排成两排**，都站在台座上。进手办屋不再黑屏等雕刻，石像一尊一尊出现；雕好的存在磁盘上，以后再进马上就有。
- **单形态的雕像不再带梦境版的红色粒子**，也没有雕像被前景的石柱挡住。
- **从雕像的战斗回来**，一拿回操作雕像就能再次交互。
- **存档列表里神居存档的卡片**显示织忆圣所的名字和背景。
- **每次回到万神殿门前，日志里不再报 `Failed to call function SaveGame`**。

## 0.10.7 (2026-11-27)

Fixes and changes from player testing, update recommended. Saves need no changes.

Hall of Gods (Hollow Knight Godhome):

- **Every boss has its own statue.** Seven pairs of unrelated bosses shared a statue, so its lever switched one boss into another. They are split up: the hall now has 43 statues, seven of them copies of Hollow Knight statues placed in empty spots. A lever only switches between forms of the same boss.
- **Levers on every boss with more than one form,** and none on single-form bosses.
- **Single-form statues show one plaque** instead of two.
- **The red glow beside the pedestal** is lit only for the second and later forms, and fades in and out when you switch, as in Hollow Knight.
- **Statue sizes follow the bosses' real sizes** on one common scale. Very tall or wide ones are capped to fit the hall.
- **Statues stay on their pedestals** while the lever lowers and raises them, and no longer jump back before the next form rises.
- **No input after falling out of the map.** If Hornet takes no input for 2 seconds while nothing (cutscene, menu, bench) has taken control, control is restored, the same as pausing and resuming.

Pantheons:

- **Silk skills are no longer blocked by the tool binding,** like spells under Hollow Knight's charm binding.
- **The spool binding redraws the silk spool** at its bound length, so the remaining capacity is visible.
- **Mask binding raised from 4 to 5 masks.** Many Silksong attacks deal two.
- **The binding icons on the pantheon doors** are Silksong's needle, mask, tool and spool icons instead of Hollow Knight's.

修复和调整版本，建议更新，存档不用动。

手办屋（前作神居）：

- **每个 Boss 有自己的雕像**：以前有 7 对不相干的 Boss 共用一尊雕像，推杆会把一个 Boss 换成另一个。现在全部拆开，手办屋共 43 尊，其中 7 尊照前作的雕像复制，放在空位上。推杆只切换同一个 Boss 的不同形态。
- **有多个形态的 Boss 都有推杆**，只有一个形态的没有。
- **单形态的雕像只摆一块牌子**，不再是两块。
- **底座旁的红色光晕**只在第二及以后的形态亮，切换时淡入淡出，和前作一样。
- **雕像按 Boss 的真实大小**、统一比例；特别高或特别宽的压到放得下。
- **推杆升降时雕像不再偏离底座**，下次切换也不会先瞬移回原位。
- **掉出地图后动不了**：没有演出、菜单、长椅等占用控制，却 2 秒不接输入时，自动恢复操作（和暂停再继续一样）。

万神殿：

- **工具束缚不再挡丝技**，和前作护符束缚不挡法术一样。
- **灵丝束缚时丝轴按受限后的长度重画**，看得清实际容量。
- **面具束缚从 4 格改为 5 格**：丝之歌里一次扣两格的攻击很多。
- **万神殿门上的束缚图标**换成丝之歌的织针、面具、工具、丝轴。

## 0.10.6 (2026-11-27)

Fixes from player reports, update recommended. Saves need no changes.

- **Frozen at the start of each pantheon's first fight.** The Hollow Knight challenge door tells Hornet to enter the next room without input, and Hollow Knight hands control back in a cutscene that Godhome skips. You now have control as soon as you land.
- **Cross Stitch equipped by itself after Phantom.** Phantom's defeat grants the parry and equips Cross Stitch; in a pantheon that loadout carried into every later fight. Loadout changes the game makes during a fight are no longer carried over. Changes you make at a rest bench still are.
- **Clover Dancers ended after the first phase.** The win now waits for the second phase.
- **Savage Beastfly (Far Fields rematch) hovering at the side without attacking.** The entry point is inside its wake range, which cut its opening setup short. It now finishes the setup and chases you.
- **Roof of the Hollow Knight Godhome.** Once the first four pantheons are done, strike the lever above the fifth door to open the leaves, as in Hollow Knight. The exits to and from the roof were on a physics layer that Silksong's Hornet never touches, so jumping in did nothing. They work now.

修复版本，建议更新，存档不用动。

- **每个万神殿第一场开始时动不了**：前作的挑战门让大黄蜂“不接输入地进下一个房间”，前作靠一段演出交还操作，神居跳过了那段演出。现在落地就能操作。
- **打完幽影自动装上十字缝**：幽影倒下时游戏给了弹反、自动装上十字缝，万神殿里这套配装一直带到后面各场。现在战斗中游戏自己改的配装不带到下一场；休息点长椅上自己换的照旧带。
- **三叶草舞者第一阶段打完就判胜**：现在要等第二阶段打完。
- **残暴的兽蝇（远野再临）飞到一边停着不打**：入场点在它的开战范围里，开场设置没做完就开打了。现在设置做完、会追着人打。
- **前作神居的屋顶**：前四个万神殿完成后，照前作用骨钉敲第五扇门上方的拉杆，打开叶子。去屋顶和从屋顶回来的出口原来在丝之歌的大黄蜂碰不到的物理层上，跳进去没反应，现在能用了。

## 0.10.5 (2026-11-27)

Bug fixes, update recommended. Saves need no changes.

- **Floating after Grand Mother Silk.** After the win you could stop falling: jumping kept rising, only the glide brought you down. The original ending sequence makes Hornet's body kinematic and hides her, and Godhome left the arena before that was undone. Godhome now ends the fight at her Death Hit, before the ending sequence (her own stop-attack and clear actions still run). Leaving any fight puts Hornet's body, gravity and visibility back. In the lobby, a body left kinematic is fixed as soon as you have control.
- **Rosaries and shell shards no longer run out in the Godhome save.** Rosaries stay at 9999 and shell shards at the game's cap. Spending is waived, so refilling the Rosary Cannon and the Architect crest's crafting can be used freely. Normal saves are not affected, and the tool binding in pantheons works as before.
- **Moss Mother (Weavenest Pair) entry.** The entry point was outside the arena wall and could leave you stuck outside the map. You now arrive on the arena floor. Hazard respawns and retries after a death land on the same spot.

修复版本，建议更新，存档不用动。

- **打完崇高圣母灵丝后浮空**：落不下来，按跳一直往上升，只有滑翔能往下落。原版结局演出会把大黄蜂的刚体设成运动学并隐藏她，神居在还原之前就离开了战场。现在在她的 Death Hit 判胜，不再进入结局演出（她自己的停攻击、清弹幕照常执行）。离开任何一场战斗时都把大黄蜂的刚体、重力和显示改回来；大厅里刚体还是运动学的，一能操作就修好。
- **神居存档里念珠、工具碎片用不完**：念珠保持 9999，碎片保持游戏上限。花费全部免除，念珠炮补弹药、建筑师纹章的现场打造可以随便用。普通存档不受影响，万神殿的工具束缚照旧生效。
- **苔藓之母（织巢双生）入场点**：以前在场地墙外，可能被卡在地图外面。现在直接落在场内地面；危险复活和死亡后重试也落在同一个位置。

## 0.10.4 (2026-11-26)

One-click installer (`install.bat`); fixes from a code audit of 0.10.3: pantheon crest and tool changes at rest benches now last the whole run, blue masks carry over between fights, on-screen notices for errors, the Hollow Knight Godhome victory transition can no longer hang, timer display, Pinstress entry steps.

一键安装（`install.bat`）；按 0.10.3 的代码审计修复：万神殿休息点换的纹章、工具带到连战结束，蓝色面具照实带到下一场，出错时屏幕提示，前作神居胜利转场不再卡住，计时显示，针姬进场步骤。

## 0.10.3 (2026-11-26)

Fixes from player reports: Pinstress invisible, Shakra and Garmond slipping into dialogue mid-fight, First Sinner HUD, Savage Beastfly losing aggro, entry points moved off nine bosses, crest slots, bench and item popups.

玩家反馈修复：针姬隐身、沙克拉和加蒙德打到一半变回对话、原初罪者没有血量显示、残暴的兽蝇丢失仇恨、挪开 9 场的入场点、纹章槽、长椅和获得提示。

## 0.10.2 (2026-11-26)

HUD missing in Godhome saves and after Widow; audio in the Hollow Knight Godhome rooms; Fourth Chorus platforms.

神居存档和打完寡妇后 HUD 不显示；前作神居房间的声音；第四圣咏团的浮台。

## 0.10.1 (2026-11-26)

New Godhome saves go to the Hollow Knight Godhome again; Pantheon of Pharloom name; save-guard and return-to-title fixes.

主菜单新建的神居存档重新直接进前作神居；纺络万神殿改名；存档保护和回标题的修复。

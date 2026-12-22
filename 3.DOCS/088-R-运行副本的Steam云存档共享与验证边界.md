# 088-R 运行副本的 Steam 云存档共享与验证边界

- 时间：2026-12-22 21:35
- 类型：运行副本验证边界澄清、Steam 存档路径核对与文档更正
- 状态：已完成：只读核对与文档更正；图形界面、同意加载 mod 后的实际加载和实际对局未验证。后续已按真实配置完成 GUI 主菜单验证，见 [089-R](089-R-运行副本真实配置部署与GUI验证.md)
- 依据：用户原话 [0124.md](../1.PRD/用户prompt/0124.md)；[087-R](087-R-参考库迁移与111运行副本.md)；[044-M](../2.PLANS/044-M-参考库分类与多版本运行方案.md)
- 提交：主体 `9ef74eb`

## 一、结论

1. **未验证：图形界面和实际对局。** 两个副本只做过 `launch.ps1 -Headless` 无头启动。无头日志确认版本、Steam 初始化和工坊项目发现，不等于确认窗口能显示、主菜单能操作或能进入对局。
2. **确认：`APPDATA` 隔离不隔离 Steam 云存档。** 两个启动器默认保留 Steam；游戏在 Steam 初始化后，会通过 Steam Remote Storage 读写存档。真实游戏和两个副本使用同一 Steam 账号、同一 AppID，因此共享同一份 Steam 云存档。此前“用户数据隔离”的说法只对本地 `%APPDATA%` 成立，对 Steam 云存档不成立。
3. **当前不会直接加载全部已有 mod。** 源安装的 18 个本地 mod 没有复制，两个副本的 `game/mods` 都为空。Steam 工坊的 72 个项目能被发现，但新 `userdata` 尚未同意加载，无头启动中全部被跳过。真实 `%APPDATA%` 下的 mod 配置和 `mod_data` 也没有复制。
4. **不加载 mod 时，读取的是未加载 mod 的云存档。** v0.115.0 副本的无头启动已从 Steam 云复制 123 个未加载 mod 的存档文件，其中包括 265,709 字节的 `profile1/saves/progress.save`。真实游戏当前使用的 `modded/profile1/saves/progress.save` 为 424,912 字节，哈希与 Steam 云缓存一致，但不是这个副本已落盘的未加载 mod 存档。
5. **加载 mod 后，游戏代码会改用 `modded/` 路径。** 代码检查显示，启用 mod 后存档根目录带 `modded`。Steam 云缓存中已有与真实本地哈希相同的 `modded/profile1/saves/progress.save`。因此同意加载并重启后，有依据预期会接续这份 mod 存档；该路径没有实际运行验证。
6. **风险：运行副本保存进度时可能写回共享的 Steam 存档。** 图形界面启动和游戏内保存均未执行。若要让副本接续真实进度，必须先明确这是共享存档，并先做备份和版本兼容确认。

## 二、证据

### 2.1 代码路径

- `STS2-Reference/01-References/STS2/v0.115.0/decompiled/MegaCrit.Sts2.Core.Saves/SaveManager.cs:228-234`：Steam 初始化后，存档写入同时使用 `SteamRemoteSaveStore` 和 `CloudSaveStore`。
- `STS2-Reference/01-References/STS2/v0.115.0/decompiled/MegaCrit.Sts2.Core.Saves/SaveManager.cs:537-596`：启动时执行 `SyncCloudToLocal`，按本地存档路径从云同步。
- `STS2-Reference/01-References/STS2/v0.115.0/decompiled/MegaCrit.Sts2.Core.Saves/UserDataPathProvider.cs:41-47`：加载 mod 时存档根目录增加 `modded`。
- `STS2-Reference/01-References/STS2/v0.115.0/decompiled/MegaCrit.Sts2.Core.Modding/ModManager.cs:112-121`：本地 mod 从可执行文件旁的 `mods` 目录读取，Steam 工坊从 Steam 订阅读取。
- `STS2-Runtimes/STS2-v0.115.0/launch.ps1:34-36` 和 `STS2-Runtimes/STS2-v0.111.1/launch.ps1:34-36`：只替换子进程的 `APPDATA`，设置 `SteamAppId=2868840`，没有替换 Steam 账号或 Steam 用户数据目录。

### 2.2 无头日志与副本落盘

| 副本 | 日志证据 | `userdata/SlayTheSpire2/steam` 落盘 |
|---|---|---|
| v0.115.0 | `logs/godot.log:9` 显示 `Enabled for account: True, app: True`；`:394` 开始 `Syncing cloud save files to the local save directory`；`:395` 起复制云存档 | 123 个文件、9,677,071 字节；只有未加载 mod 的路径，没有 `modded` 目录 |
| v0.111.1 | `logs/godot.log:9` 同样显示 Steam 存档已启用；`:490` 开始从云同步 | 2 个文件、5,588 字节（`settings.save` 和备份）；测试进程在同步完成前关闭，没有落盘进度存档 |

补充核对：

- 两个副本的 `game/mods` 条目数均为 0。
- v0.115.0 无头日志发现 72 个工坊项目、读取失败 0 个；72 个 mod 均因 `user has not yet seen the mods warning` 被跳过。
- 两个副本的真实本地 `%APPDATA%\SlayTheSpire2` 均未改动；2026-12-22 21:30 复查仍为 3,835 个文件、374,213,215 字节。
- 本轮无头日志显示从云复制到本地；检查 Steam `2868840` 的 `remote` 缓存，最新文件时间为 2026-12-20 03:07，早于本轮测试。未发现本轮向 Steam 云写入的证据。

### 2.3 真实存档与 Steam 云缓存

- 真实本地：`%APPDATA%\SlayTheSpire2\steam\<SteamID64>\modded\profile1\saves\progress.save`，424,912 字节，修改时间 2026-12-20 03:07，SHA-256 `6FA55C064CD33FBE0839B5BB0571766CD4191A3D8DC7512B59279475EF4F06A9`。
- Steam 云缓存：`Steam\userdata\<Steam3ID>\2868840\remote\modded\profile1\saves\progress.save`，字节数和 SHA-256 与真实本地完全相同。
- v0.115.0 副本落盘的未加载 mod 存档：`profile1/saves/progress.save`，265,709 字节，修改时间 2026-08-08 01:36，SHA-256 `D99E2CCB1214F98BF2B5F1AC471B0A90920D14BF0193781A3484F22BD4DB3208`。
- Steam 云缓存不是真实本地目录的完整镜像：`modded` 目录云端 318 个文件、26,639,915 字节，真实本地 593 个文件、44,262,127 字节。`profile1/saves` 中 239 个文件哈希相同，2 个备份文件不同，235 个文件不在云端，主要是历史记录备份和零散文件。当前 `progress.save`、`prefs.save` 两份主存档一致。

### 2.4 未复制的本地 mod 与配置

- 源安装 `C:\Game\Steam\steamapps\common\Slay the Spire 2\mods`：18 个本地 mod 目录。
- 真实 `%APPDATA%\SlayTheSpire2` 下的 `mod_config`、`mod_configs`、`mod_data`、`ModConfig` 分别有 2、23、74、4 个文件；副本中没有这些目录。`mod_settings` 目录存在，但文件数为 0。
- 因此，即使副本同意加载工坊 mod，也不会自动带过来本地 mod 的文件和 mod 配置。工坊是否包含与 18 个本地 mod 相同的项目，未逐一核对。

## 三、影响与更正

- [运行副本说明](../../STS2-Runtimes/README.md)、[v0.111.1 RUNTIME.md](../../STS2-Runtimes/STS2-v0.111.1/RUNTIME.md)、[v0.115.0 RUNTIME.md](../../STS2-Runtimes/STS2-v0.115.0/RUNTIME.md) 已更正为：本地 `APPDATA` 独立，Steam 云存档共享。
- [087-R](087-R-参考库迁移与111运行副本.md) 已增加后续更正；[044-M](../2.PLANS/044-M-参考库分类与多版本运行方案.md) 已修正“用户数据完全独立”的表述和风险项。
- 图形界面启动前，需要用户决定使用哪种存档方式：
  1. **接续真实进度。** 复制本地 mod 与配置到副本，同意加载工坊 mod，并接受与真实游戏共享 Steam 云存档。操作前需要备份并确认版本兼容。
  2. **严格隔离。** 使用独立 Steam 账号或独立 Windows 用户，或关闭该副本的 Steam（会失去工坊 mod）。仅替换 `APPDATA` 不足以隔离云存档。
  3. **只验证图形界面。** 使用不启用 Steam 的测试启动方式、新的 `userdata`，不加载 mod，不接触真实存档。当前启动器没有暴露该参数，需要先增加测试开关。

## 四、范围与未做

- 未执行：图形界面启动、实际对局、同意加载 mod 后的启动、工坊 mod 实际加载。
- 未执行：复制 18 个本地 mod 或真实 mod 配置到副本，修改 Steam 订阅，修改真实 `%APPDATA%` 中的存档。
- 未执行：修复两个副本与真实游戏共享 Steam 云存档的问题。是否修复取决于用户要“接续进度”还是“严格隔离”。
- 本报告只记录核对结果和文档更正，不改变任何 mod 产品代码、成品、版本号或发布标签。

## 五、后续验证（2026-12-22 22:27）

用户授权使用与正版游戏相同的配置后，已把真实 AppData 和 18 个本地 mod 复制到两个副本。两个版本都通过图形界面启动到主菜单：v0.111.1 加载 56 / 90 个 mod，v0.115.0 加载 60 / 90 个 mod，profile 均为 `modded/profile1`。

验证发现：当前真实进度是 v0.115.0 的 schema 27，v0.111.1 读取时会触发 `Data scavenging` 并写回 schema 24。该写入进入共享 Steam 云存档；随后已从备份恢复。真实 AppData 和 Steam 云缓存最终与备份一致。详见 [089-R](089-R-运行副本真实配置部署与GUI验证.md)。

## 六、后续实际对局发现（2026-12-22 23:05）

v0.115.0 真实配置的无头 AutoSlayer 对局完成后，逐文件核对发现 Rewind 模组仍写入真实 `%APPDATA%\SlayTheSpire2\rewind_stats.dat`。运行副本的 `userdata-full` 中同名文件没有变化，说明 `APPDATA` 重定向没有隔离这个文件。该文件已从测试前备份恢复；真实 AppData 和 Steam 云缓存最终与备份一致。详见 [090-R](090-R-真实配置无头AutoSlayer对局验证.md)。

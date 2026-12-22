# 089-R 运行副本真实配置部署与 GUI 验证

- 时间：2026-12-22 22:27
- 类型：运行副本真实配置部署、图形界面启动、mod 加载与存档验证
- 状态：已验证：真实配置复制、两个版本 GUI 启动到主菜单、mod 加载与现有 profile 读取；未验证：鼠标交互和实际对局；Steam 云存档已恢复
- 依据：用户原话 [0125.md](../1.PRD/用户prompt/0125.md)；[088-R](088-R-运行副本的Steam云存档共享与验证边界.md)；[044-M](../2.PLANS/044-M-参考库分类与多版本运行方案.md)
- 提交：主体 `3e44558`

## 一、结论

1. **已完成：两个运行副本使用真实配置。** 复制了正版 `%APPDATA%\SlayTheSpire2` 的全部 3,835 个文件和源安装的 18 个本地 mod（263 个文件）。两个副本的 `userdata-full` 和 `game/mods` 与来源逐文件 SHA-256 一致。
2. **已验证：v0.111.1 图形界面启动到主菜单。** 实际窗口进程的标题为 `Slay the Spire 2`，响应状态为 True；日志记录 `Time to main menu: 99,349ms`、`main menu ready` 和 `Loaded 56 mods (90 total)`。存档路径为 `modded/profile1`。
3. **已验证：v0.115.0 图形界面启动到主菜单。** 实际窗口进程响应；日志记录 `Time to main menu: 127,153ms` 和 `Loaded 60 mods (90 total)`。存档路径为 `modded/profile1`。加载数与真实 v0.115.0 基线日志相同。
4. **重要风险：v0.111.1 不能无损读取当前的 schema 27 存档。** 当前真实存档来自 v0.115.0。v0.111.1 读取时报告 `Save version 27 is newer than current 24, attempting recovery`，通过 `Data scavenging` 恢复数据，并在退出时写回 schema 24 的进度。该写入进入了共享的 Steam 云存档。
5. **已恢复真实存档。** 验证前已完整备份真实 AppData 和 Steam 云缓存。测试后使用 SteamRemoteStorage 将原始 schema 27 进度和 RitsuLib 快照写回，Steam 上传成功。最终真实 `%APPDATA%` 和 Steam `remote` 缓存都与备份逐文件一致。
6. **未验证：实际进入对局和鼠标交互。** 桌面控制的应用访问授权请求超时，未取得游戏窗口的截图或输入权限。因此未点击菜单、未开局、未进行战斗。

## 二、真实配置部署

### 2.1 备份

- 备份位置：`STS2-Runtimes/_backup/pre-full-verification-20261222-2207/`。
- 真实 `%APPDATA%\SlayTheSpire2`：3,835 个文件、374,213,215 字节。
- 源安装 `mods`：18 个本地 mod，263 个文件、30,286,423 字节。
- Steam `2868840` 的 `remote` 缓存：461 个文件、36,334,279 字节。
- 三份备份均与来源逐文件 SHA-256 核对，缺失 0、额外 0、不同 0。
- 备份保留在运行根下，未清理。备份内包含原始存档、原始日志和 `after-111-gui` 降级副本。

### 2.2 两个副本的部署

| 位置 | 部署内容 | 核对 |
|---|---|---|
| `STS2-v0.111.1/userdata-full/SlayTheSpire2` | 正版 AppData 的完整副本 | 3,835 个文件，缺失 0、额外 0、哈希不同 0 |
| `STS2-v0.111.1/game/mods` | 源安装的 18 个本地 mod | 263 个文件，缺失 0、额外 0、哈希不同 0 |
| `STS2-v0.115.0/userdata-full/SlayTheSpire2` | 正版 AppData 的完整副本 | 3,835 个文件，缺失 0、额外 0、哈希不同 0 |
| `STS2-v0.115.0/game/mods` | 源安装的 18 个本地 mod | 263 个文件，缺失 0、额外 0、哈希不同 0 |

启动器 `launch.ps1` 已改为默认使用 `full`：

- `-Profile full`：使用 `userdata-full`，即真实配置副本。
- `-Profile legacy`：继续使用旧的 `userdata` 无头测试数据。
- 仍设置 `APPDATA` 和 `SteamAppId=2868840`，默认保留 Steam 与工坊订阅。

## 三、GUI 启动结果

| 项目 | v0.111.1 | v0.115.0 |
|---|---|---|
| 启动时间 | 2026-12-22 22:10:29 | 2026-12-22 22:19:43 |
| 启动到主菜单 | 99,349 ms | 127,153 ms |
| 日志版本 | `v0.111.1` | `v0.115.0` |
| 已加载 mod | 56 / 90 | 60 / 90 |
| 本地 mod | 17 / 18 加载；`CorpseExplosionReplacementMod` 在真实设置中为禁用 | 17 / 18 加载；同一 mod 为禁用 |
| 存档 profile | `modded/profile1` | `modded/profile1` |
| 主菜单日志 | `main menu ready`、`Time to main menu` | `main menu ready`、`Time to main menu` |
| 窗口状态 | 标题 `Slay the Spire 2`，关闭前 Responding=True | 标题 `Slay the Spire 2`，关闭前 Responding=True |

补充：

- 两个副本均读取了 72 个 Steam 工坊项目。本地 mod 的清单来自副本自己的 `game/mods`。
- v0.111.1 日志有 7 条 Steam 分支或最低版本不兼容记录，涉及 `STS1Port`、`Zhs113Fix`、`AncientWaifus_Beta`、`CookieCursor`、`WhaleGirlWuppy`、`Downfall`。
- v0.115.0 的加载数（60/90）与备份中的真实 v0.115.0 日志相同。真实日志记录时间为 2026-12-20，早于本次验证；当时 RitsuLib、Koishi、Mechaneko_Defect 的工坊版本分别为 0.6.23、1.15.54、1.1.5，当前工坊版本为 0.6.26、1.15.55、1.2.0。
- 真实游戏当前安装的是 v0.111.1，存档来自 v0.115.0。上述 v0.111.1 的不兼容记录不是运行副本缺少 mod，而是版本或分支不满足 mod 声明。

## 四、存档风险与恢复

### 4.1 v0.111.1 写入降级存档

- 原始真实进度：`modded/profile1/saves/progress.save`，424,912 字节，schema 27，SHA-256 `6FA55C064CD33FBE0839B5BB0571766CD4191A3D8DC7512B59279475EF4F06A9`。
- v0.111.1 日志显示：`Save version 27 is newer than current 24, attempting recovery...`、`Data scavenging succeeded for SerializableProgress`、`Successfully recovered data from future save version 27`。
- 退出后，Steam 云缓存和副本本地的该进度文件变为 370,699 字节、schema 24，SHA-256 前缀 `E64672A8614CA10D`。字段对比显示移除了 Dread、Blitz 等新字段，角色统计结构也改变。
- Steam `cloud_log.txt` 在 22:13:51 至 22:13:54 记录该文件上传成功。真实 `%APPDATA%` 当时未变，但共享云存档已经被修改。

### 4.2 v0.115.0 的结果

- v0.115.0 读取 schema 27 存档，`Loaded 60 mods (90 total)`，退出后 `progress.save` 字节和哈希未变。
- 该次运行只改变了 RitsuLib 的 `steam_workshop_update_snapshot.json` 等运行数据；该快照已在 22:22:41 通过 Steam 上传恢复。

### 4.3 恢复结果

- 22:18:49 至 22:18:51：通过 SteamRemoteStorage 写回原始 `progress.save` 和 RitsuLib 快照，Steam 日志显示上传完成。
- 22:22:39 至 22:22:41：再次写回 RitsuLib 快照，上传完成。
- 最终核对：真实 `%APPDATA%\SlayTheSpire2` 和 Steam `2868840` 的 `remote` 缓存均与备份一致：缺失 0、额外 0、哈希不同 0。
- 备份中保留 v0.111.1 写入的降级副本，位置：`_backup/pre-full-verification-20261222-2207/after-111-gui/`。

## 五、验证边界与后续注意

- **已验证：** 真实配置复制、两个版本的 GUI 进程启动到主菜单、mod 清单加载、现有 profile 的路径初始化和云存档读取。
- **未验证：** 屏幕画面、鼠标点击、实际进入一局、战斗和奖励选择。原因是 Computer Use 对 `SlayTheSpire2` 的应用访问授权超时；未取得窗口截图或输入权限。
- **未验证：** 使用 v0.111.1 进行长时间游戏后的数据完整性。单次启动已经触发存档降级。
- **使用警告：** 当前 `v0.111.1\launch.ps1` 默认仍使用真实配置副本和共享 Steam 云。再次运行会重复读取 schema 27 并写回 schema 24。需要保留当前进度时，应使用 `v0.115.0` 副本，或为 v0.111.1 准备独立 Steam 账号或独立存档快照。
- 本次未修改任何 mod 产品代码、成品、版本号或发布标签。

## 六、证据与产物

- 运行副本说明：[STS2-Runtimes/README.md](../../STS2-Runtimes/README.md)
- v0.111.1 记录：[RUNTIME.md](../../STS2-Runtimes/STS2-v0.111.1/RUNTIME.md)
- v0.115.0 记录：[RUNTIME.md](../../STS2-Runtimes/STS2-v0.115.0/RUNTIME.md)
- GUI 原始日志副本：`STS2-Runtimes/_evidence/20261222-full-verification/`。原始日志含本机 SteamID，只保存在本机，不进入 Git。
- 验证期间未提交任何真实存档、SteamID、用户名或大型游戏文件。

## 七、后续：真实配置无头 AutoSlayer 实际对局（2026-12-22 23:05）

用户随后要求不再验证鼠标，只用无头模式运行 AutoSlayer 打一局。已在 v0.115.0 运行副本的 `userdata-full` 真实配置下完成标准模式一局：原版摄政、进阶 10、种子 `20261222`，三幕 49 层，`outcome=victory`，退出码 0。测试使用临时探针绕过发行版门禁并固定角色，测试后已移出运行副本。

真实 AppData 与 Steam 云缓存已从测试前备份恢复。成功对局期间，Rewind 模组仍写入了真实 AppData 的 `rewind_stats.dat`，该文件也已恢复。详见 [090-R](090-R-真实配置无头AutoSlayer对局验证.md)。

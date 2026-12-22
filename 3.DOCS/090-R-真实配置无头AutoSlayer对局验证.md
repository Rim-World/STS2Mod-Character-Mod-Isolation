# 090-R 真实配置无头 AutoSlayer 对局验证

- 时间：2026-12-22 23:05
- 类型：真实配置运行副本、无头 AutoSlayer 实际对局与存档恢复
- 状态：已验证：v0.115.0 真实配置下完成一次标准对局并胜利；真实 AppData 与 Steam 云存档已恢复。v0.111.1 实际对局未验证。
- 依据：用户原话 [0126.md](../1.PRD/用户prompt/0126.md)；[045-S](../2.PLANS/045-S-无头AutoSlayer真实配置对局验证.md)；[089-R](089-R-运行副本真实配置部署与GUI验证.md)
- 提交：主体 `f4404f7`

## 一、结论

1. **已验证：v0.115.0 使用真实配置完成了无头 AutoSlayer 对局。** 实际加载 60 个真实 mod，加上临时探针共 61 个。AutoSlayer 以原版摄政、进阶 10、种子 `20261222` 完成标准模式三幕，49 层，结果 `victory`，退出码 0，总耗时 535.026 秒。
2. **已验证：对局中 CMI 正常工作。** 日志记录 71 个补丁安装、0 个失败；自动识别 5 个角色模组并隔离。运行上下文为 `active=True reason=vanilla-run source=Auto characterOwner=vanilla`，隔离集合为 `[Downfall,Koishi,MGRMod,STS1Port,Watcher]`。
3. **已验证：无头模式确实进行了战斗和奖励选择。** AutoSlayer 进入 50 个房间，完成 25 次战斗，选择 23 次卡牌奖励，并完成三幕 Boss 与最终事件。
4. **已完成：真实存档恢复。** 测试结束后，真实 `%APPDATA%\SlayTheSpire2` 的 3,835 个文件和 Steam `2868840` 的 `remote` 缓存 461 个文件均与测试前逐文件 SHA-256 一致。
5. **重要限制：真实配置中有一个 mod 写入真实 AppData。** 成功运行期间，Rewind 模组把 `rewind_stats.dat` 写入真实 `%APPDATA%\SlayTheSpire2`，时间与运行结束吻合。该文件已从备份恢复。`APPDATA` 重定向没有隔离这个文件。
6. **未验证：v0.111.1 实际对局。** v0.111.1 的 full 配置会降级当前 schema 27 存档。本轮没有再次用它运行对局；仍只完成了 GUI 到主菜单和加载验证。

## 二、环境与测试方法

| 项目 | 值 |
|---|---|
| 游戏版本 | `v0.115.0`，提交 `5b7e59a8` |
| 运行副本 | `STS2-Runtimes/STS2-v0.115.0` |
| 本地 mod | 真实安装的 18 个；真实设置启用 17 个，其中 `CorpseExplosionReplacementMod` 禁用 |
| 实际加载 | 60 个真实 mod；加临时探针后 61 个，总计 91 个候选 |
| 配置目录 | `userdata-full/`，默认配置副本 |
| Steam | 开启，使用真实账号和工坊订阅 |
| 模式 | `--headless --autoslay --seed=20261222 --mode=standard` |
| 角色 | 原版摄政，进阶 10 |
| 探针 | `8.TEST/0.5.8/AutoSlayerProbe`，版本 `0.1.0` |

测试驱动是 `8.TEST/0.5.8/AutoSlayerProbe/run_autoslay_real.py`。它把 `APPDATA` 指向运行副本的 `userdata-full`，设置 `SteamAppId=2868840` 和 `CMI_AUTOSLAY_PROBE=1`，然后启动游戏。

临时探针做两件事：

1. 把 `NGame.IsReleaseGame()` 改为 `false`，让发行版进入内置 AutoSlayer 分支。
2. 把 AutoSlayer 的随机角色选择固定为原版摄政，保证本次对局可重复。

探针不修改 CMI 设置、真实 mod 或存档。测试后已把部署副本移出 `game/mods`，运行副本仍有 18 个本地 mod 目录。

## 三、成功对局结果

### 3.1 启动与加载

- 进程启动：2026-12-22 22:52:08。
- 到主菜单：108,265 ms。
- 真实配置加载：`Loaded 61 mods (91 total)`，其中 1 个是临时探针。
- CMI 补丁：`installed=71 failed=0`。
- CMI 自动识别：`mods=61 character=5`，检测到 `Downfall`、`Koishi`、`MGRMod`、`STS1Port`、`Watcher`。

### 3.2 实际对局

| 项目 | 结果 |
|---|---|
| 开始时间 | 22:54:07.311 |
| 角色与难度 | `CHARACTER.REGENT`，进阶 10 |
| 种子 | `20261222` |
| 幕 | 3 / 3：`OVERGROWTH`、`HIVE`、`GLORY` |
| 层数 | 49 |
| 结果 | `victory` |
| 结束时间 | 23:01:00.347 |
| 进程退出 | 23:01:03，退出码 0 |
| 总耗时 | 535.026 秒 |

统计：

- 进入房间 50 个：第一幕 17、第二幕 16、第三幕 17。
- 完成战斗 25 次。
- 选择卡牌奖励 23 次。
- AutoSlayer 日志没有 `[ERROR]` 或 `Run failed` 行。
- 最终事件为 `THE_ARCHITECT`，随后出现胜利界面并返回主菜单。

### 3.3 CMI 对局证据

关键日志：

```text
[CharacterModIsolation] [context] active=True reason=vanilla-run source=Auto characterOwner=vanilla protected=[] isolated=[Downfall,Koishi,MGRMod,STS1Port,Watcher]
[CharacterModIsolation] [filter] category=ancient-subset removed=1 kept=1 reason=vanilla-run
[CharacterModIsolation] [filter] category=cards-source removed=2 kept=18 reason=vanilla-run
[CharacterModIsolation] [filter] category=ancients removed=1 kept=8 reason=vanilla-run
[CharacterModIsolation] [filter] category=characters removed=14 kept=6 reason=vanilla-run
```

这些日志证明本次原版摄政对局建立了原版运行上下文，并实际执行了角色和卡牌源过滤。它们不证明每个奖励或事件都单独触发了过滤日志。

## 四、首次冷缓存尝试

第一次尝试在 22:45:51 启动，使用同一真实配置和探针，22:48:07 退出，耗时 135.523 秒，退出码 1。

- 已成功加载 61 个 mod，CMI 71 个补丁安装、0 失败。
- AutoSlayer 已开始并进入 `Run started`，角色为原版摄政。
- 失败原因：`Room type not assigned`。AutoSlayer 在开始对局后只等待 10 秒；当时仍在加载角色和幕资源。
- 这不是 CMI 过滤失败，也没有发生崩溃。

测试后先恢复真实云存档和运行副本存档，再使用热缓存重跑。第二次尝试成功。

## 五、存档与真实 AppData 恢复

### 5.1 备份

测试前新建备份：`STS2-Runtimes/_backup/pre-autoslay-20261222-2242/`。

- 真实 AppData：3,835 个文件、374,213,215 字节。
- Steam `remote`：461 个文件、36,334,279 字节。
- 备份与测试前真实状态逐文件 SHA-256 一致。

### 5.2 测试写入

- 成功对局向 Steam 云写入了新的 `modded/profile1/saves/history/1797951247.run`，并修改了 `progress.save` 和 RitsuLib 的 `steam_workshop_update_snapshot.json`。
- 成功对局还修改了真实 AppData 的 `rewind_stats.dat`。运行副本的 `userdata-full` 中同名文件没有变化，说明 Rewind 模组没有完全遵守 `APPDATA` 重定向。
- 真实 AppData 其余文件和 Steam 云缓存均未变化。

### 5.3 恢复结果

- 使用 Steam Remote Storage API 写回原始 `progress.save` 和 RitsuLib 快照，并删除测试创建的 `history/1797951247.run`。
- 从备份恢复真实 AppData 的 `rewind_stats.dat`。
- 从备份恢复运行副本的本地 `progress.save`、`progress.save.backup`、RitsuLib 进度镜像和 RitsuLib 快照。
- 最终真实 AppData：3,835 个文件，逐文件比较变化 0。
- 最终 Steam `remote`：461 个文件，逐文件比较变化 0。
- 最终真实 `progress.save`：424,912 字节，SHA-256 `6FA55C064CD33FBE0839B5BB0571766CD4191A3D8DC7512B59279475EF4F06A9`。
- 没有运行中的 `SlayTheSpire2` 进程；临时探针已移出运行副本的 `game/mods`。

## 六、证据

- 仓库内脱敏摘要：[summary.md](../8.TEST/0.5.8/autoslay-real-20261222/summary.md)
- 测试探针与驱动：[AutoSlayerProbe](../8.TEST/0.5.8/AutoSlayerProbe)
- 成功对局原始日志：`STS2-Runtimes/STS2-v0.115.0/_evidence/20261222-headless-autoslayer/success-v0.115.0/`
- 首次失败尝试原始日志：`STS2-Runtimes/STS2-v0.115.0/_evidence/20261222-headless-autoslayer/attempt1/`
- 成功对局游戏日志：`STS2-Runtimes/STS2-v0.115.0/_evidence/20261222-headless-autoslayer/godot.log`
- 测试前备份：`STS2-Runtimes/_backup/pre-autoslay-20261222-2242/`

原始日志含本机 SteamID，只保存在本机，不进入 Git。

## 七、边界

- 已验证：v0.115.0 真实配置、无头模式、内置 AutoSlayer、原版摄政标准局实际运行到胜利。
- 未验证：v0.111.1 实际对局；鼠标和图形界面操作；模组角色实际对局；多人；跨版本存档兼容。
- 本次使用临时探针绕过发行版门禁并固定角色。它不进入产品包，不影响产品代码。
- 本次没有修改产品源码、成品、版本号或发布标签。

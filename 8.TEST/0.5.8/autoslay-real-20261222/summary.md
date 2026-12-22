# 真实配置无头 AutoSlayer 对局摘要

- 时间：2026-12-22 22:52:08 至 23:01:03（北京时间）
- 运行副本：`STS2-v0.115.0`，`userdata-full`，Steam 开启
- 命令参数：`--headless --autoslay --seed=20261222 --mode=standard`
- 退出码：0
- 耗时：535.026 秒
- 原始日志：`STS2-Runtimes/STS2-v0.115.0/_evidence/20261222-headless-autoslayer/success-v0.115.0/`（含本机 SteamID，仅保存在本机）

## 关键日志

```text
[INFO] --- RUNNING MODDED! --- Loaded 61 mods (91 total)
[INFO] [Startup] Time to main menu: 108,265ms
[INFO] [CharacterModIsolation] [patches] installed=71 failed=0
[INFO] [CharacterModIsolation] [auto] built. mods=61 character=5
[INFO] [CharacterModIsolation] [settings] enabled=60 autoCharacter=5 manualOnlyDetected=False manualVisible=60 [Downfall,Koishi,MGRMod,STS1Port,Watcher]
[AutoSlayerProbe] release-gate bypass and Regent selection installed
[AutoSlayerProbe] redirect character NECROBINDER -> REGENT
[AutoSlayerProbe] redirect character AWAKENED-AWAKENED -> REGENT
[INFO] [CharacterModIsolation] [context] active=True reason=vanilla-run source=Auto characterOwner=vanilla protected=[] isolated=[Downfall,Koishi,MGRMod,STS1Port,Watcher]
[INFO] [CharacterModIsolation] [filter] category=characters removed=14 kept=6 reason=vanilla-run
[INFO] [CharacterModIsolation] [filter] category=cards-source removed=2 kept=18 reason=vanilla-run
[INFO] [AutoSlay] Run started: mode=Standard, character=CHARACTER.REGENT, ascension=10, seed=20261222, acts=[ACT.OVERGROWTH, ACT.HIVE, ACT.GLORY], rotatingCharacter=False
[INFO] [AutoSlay] Action: Victory! Run completed and returned to main menu
[INFO] [AutoSlay] Run summary: outcome=victory, mode=Standard, character=CHARACTER.REGENT, act=3/3, floor=49
```

## 统计

- 进入房间：50 个。
- 战斗结束：25 次。
- 卡牌奖励选择：23 次。
- 三幕：第一幕 17 层，第二幕 16 层，第三幕 17 层。
- AutoSlayer 日志没有 `[ERROR]` 或 `Run failed` 行。

## 说明

- 加载数包含临时测试探针 `AutoSlayerProbe`；真实配置本身加载 60 个 mod。
- 探针只把 `NGame.IsReleaseGame()` 改为 `false`，并把 AutoSlayer 的随机角色选择固定为原版摄政。测试后探针已移出运行副本。
- 首次冷缓存尝试在 22:45:51 至 22:48:07 运行，退出码 1，错误为 `Room type not assigned`。恢复测试前存档后，第二次尝试成功。
- 成功运行期间，Rewind 模组仍写入真实 `%APPDATA%\SlayTheSpire2\rewind_stats.dat`。该文件已从备份恢复。
- 最终真实 AppData 3,835 个文件和 Steam `remote` 461 个文件均与测试前备份逐文件 SHA-256 一致。

# 临时文件登记

- 建立时间：2026-11-17 02:16
- 覆盖版本：0.3.7、0.4.0、0.5.0、0.5.1、0.5.2、0.5.3、0.5.4。0.0.0 至 0.3.6 见 [001-临时文件登记.md](001-临时文件登记.md)。
- 说明：版本表路径相对 `TMP/<version>/`；文件大小单位为 KB。

## 0.5.4

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| build-20261216/compile-115/（目录） | 2026-12-16 02:30 | 否 | 213.2 | 首次编译候选协议改动的 4 个输出；用于迭代检查 | 是 |
| build-20261216/candidate-115/（目录） | 2026-12-16 03:01 | 否 | 214.4 | 最终 0.115.0 引用候选输出；DLL SHA 8aa4971d，探针加载与 ENet 使用此字节 | 是 |
| build-20261216/candidate-111/（目录） | 2026-12-16 03:02 | 否 | 214.4 | 留存 0.111.1 引用编译输出；DLL SHA 250b5526；未运行 | 是 |
| build-20261216/state-probe/（目录） | 2026-12-16 03:01 | 否 | 65.9 | MultiplayerStateProbe 输出 4 文件；最终 DLL SHA 0bc68600，0 警告 0 错误 | 是 |
| build-20261216/sts2-ref-111/（目录） | 2026-12-16 03:02 | 否 | 17662.5 | 留存 0.111.1 sts2.dll 与当前 Harmony/Godot/Steamworks 支持程序集副本；仅编译引用 | 是 |
| build-20261216/compile-1.log | 2026-12-16 02:24 | 否 | 0.3 | 首次协议改动编译日志；0 错误 0 警告 | 是 |
| build-20261216/compile-2.log | 2026-12-16 02:30 | 否 | 0.3 | 复核修正后编译日志；0 错误 0 警告 | 是 |
| build-20261216/candidate-build.log | 2026-12-16 03:01 | 否 | 0.3 | 最终 0.115.0 引用构建日志；0 错误 0 警告 | 是 |
| build-20261216/candidate-111-build.log | 2026-12-16 03:02 | 否 | 0.3 | 最终 0.111.1 引用构建日志；0 错误 0 警告 | 是 |
| build-20261216/state-probe-build.log | 2026-12-16 03:01 | 否 | 0.2 | 最终状态探针构建日志；0 错误 0 警告 | 是 |
| state-runs/state-1/（目录） | 2026-12-16 02:43 | 否 | 349224.2 | 状态探针首轮 APPDATA 副本与自建临时模组备份；3,769 文件；别名文件名错误，候选未加载，超时 240.739 秒 | 是 |
| state-runs/state-2/（目录） | 2026-12-16 02:45 | 否 | 349469.6 | 状态探针第二轮 APPDATA 副本与备份；3,769 文件；较前候选 9/0 PASS，49.343 秒 | 是 |
| state-runs/state-3/（目录） | 2026-12-16 02:53 | 否 | 349483.7 | 状态探针第三轮 APPDATA 副本与备份；3,769 文件；较前候选 9/0 PASS，52.153 秒 | 是 |
| state-runs/state-4/（目录） | 2026-12-16 03:02 | 否 | 349483.7 | 最终候选状态探针 APPDATA 副本与备份；3,769 文件；9/0、61 断言 PASS，48.432 秒 | 是 |
| enet-runs/late-join-1/（目录） | 2026-12-16 02:56 | 否 | 348704.8 | 首次 ENet 晚加入 APPDATA 副本；3,771 文件；驱动文本/字节流错误，未进入场景；含手工移出的 failed-driver 临时模组备份 | 是 |
| enet-runs/late-join-2/（目录） | 2026-12-16 02:59 | 否 | 348277.6 | 较前候选 ENet 晚加入 APPDATA 副本与备份；3,774 文件；三进程 PASS，最终哈希 97b5adcc | 是 |
| enet-runs/late-join-3/（目录） | 2026-12-16 03:06 | 否 | 348277.8 | 最终候选 ENet 晚加入 APPDATA 副本与备份；3,774 文件；三进程 PASS、退出码 0、最终哈希 97b5adcc | 是 |
| decompile-f05-f08/（目录） | 2026-12-16 04:13 | 否 | 14.6 | CardPoolModel、UnlockState、CardMultiplayerConstraint 的只读反编译摘录；用于核对 F-08 未过滤基线与约束；3 个文件 | 是 |
| followup-20261216/build/candidate-115/（目录） | 2026-12-16 04:18 | 否 | 217.7 | 0.115.0 引用最终候选输出；4 文件；DLL SHA 5601b2bd、169,984 字节；未覆盖旧候选 | 是 |
| followup-20261216/build/candidate-111/（目录） | 2026-12-16 04:30 | 否 | 217.7 | 留存 0.111.1 引用编译输出；4 文件；DLL SHA f218d648、169,984 字节；未运行 | 是 |
| followup-20261216/build/state-probe/（目录） | 2026-12-16 04:27 | 否 | 83.7 | 持久探针最终输出；4 文件；DLL SHA b30cbdfd、62,464 字节 | 是 |
| followup-20261216/build/candidate-115.log | 2026-12-16 04:18 | 否 | 0.5 | 0.115.0 引用候选构建日志；0 错误 0 警告 | 是 |
| followup-20261216/build/candidate-111.log | 2026-12-16 04:30 | 否 | 0.4 | 0.111.1 引用编译日志；0 错误 0 警告 | 是 |
| followup-20261216/build/state-probe.log | 2026-12-16 04:22 | 否 | 4.3 | 首次探针编译失败原始日志；`Godot.Environment`/`System.Environment` 名称冲突 | 是 |
| followup-20261216/build/state-probe-build-1.log | 2026-12-16 04:22 | 否 | 4.3 | 首次探针编译失败日志副本；保留审计 | 否 |
| followup-20261216/build/state-probe-build-2.log | 2026-12-16 04:23 | 否 | 0.3 | 去掉多余 using 后探针编译通过日志；0 错误 0 警告 | 是 |
| followup-20261216/build/state-probe-build-3.log | 2026-12-16 04:27 | 否 | 0.3 | 修正 F05 夹具并提前安装卡池补丁后的最终探针构建；0 错误 0 警告 | 是 |
| followup-runs/probe-1/（目录） | 2026-12-16 04:25 | 否 | 349504.4 | 持久探针首轮 APPDATA 副本与备份；3,769 文件；3 个夹具失败，不计产品结果 | 是 |
| followup-runs/probe-2/（目录） | 2026-12-16 04:29 | 否 | 349513.9 | 持久探针最终轮 APPDATA 副本与备份；3,769 文件；15/0、99 断言 PASS，53.199 秒 | 是 |
| enet-runs/late-join-4/（目录） | 2026-12-16 04:37 | 否 | 347951.7 | ENet 晚加入 APPDATA 副本与备份；3,773 文件；驱动只认旧文案而超时，功能日志显示旧 ACK 已按序号忽略 | 是 |
| enet-runs/late-join-5/（目录） | 2026-12-16 04:41 | 否 | 348364.4 | ENet 晚加入最终 APPDATA 副本与备份；3,775 文件；三进程 PASS、退出码 0、最终哈希 97b5adcc | 是 |

## 0.5.3

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| review-20261215/appdata-review/（目录） | 2026-12-15 23:48 | 否 | 347547.8 | 0.5.3 审阅独立测试 APPDATA 副本（来自既有测试副本，含 3763 个文件）；仅本机保留，已被忽略规则排除 | 是 |
| review-20261215/fault-build/（目录） | 2026-12-16 00:22 | 否 | 136.2 | 从受跟踪 FaultInjectionProbe 源码重建的探针 bin/obj 与构建日志；测试后未在游戏 mods 留下副本 | 是 |
| review-20261215/game-mod-backup/FaultInjectionProbe-after-review115-noncards-1/（目录） | 2026-12-16 00:22 | 否 | 34.8 | DEFECT 非卡牌复测探针；测试后从游戏 mods 移出 | 是 |
| review-20261215/game-mod-backup/FaultInjectionProbe-after-review115-cards-1/（目录） | 2026-12-16 00:25 | 否 | 34.8 | DEFECT 卡牌复测探针；测试后从游戏 mods 移出 | 是 |
| review-20261215/game-mod-backup/FaultInjectionProbe-after-review115-mgr-noncards-1/（目录） | 2026-12-16 00:28 | 否 | 34.8 | MGR 补充复测探针；测试后从游戏 mods 移出 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-on-r1/（目录） | 2026-12-16 00:04 | 否 | 6.2 | 启用 CMI 正常关闭 r1 探针；测试后从游戏 mods 移出 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-on-r2/（目录） | 2026-12-16 00:10 | 否 | 6.2 | 启用 CMI 正常关闭 r2 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-on-r3/（目录） | 2026-12-16 00:12 | 否 | 6.2 | 启用 CMI 关闭 r3 探针（该轮因无关 Loadout 停滞剔除） | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-on-r4/（目录） | 2026-12-16 00:19 | 否 | 6.2 | 启用 CMI 正常关闭补测 r4 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-off-r1/（目录） | 2026-12-16 00:06 | 否 | 6.2 | 禁用 CMI 正常关闭 r1 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-off-r2/（目录） | 2026-12-16 00:08 | 否 | 6.2 | 禁用 CMI 正常关闭 r2 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-off-r3/（目录） | 2026-12-16 00:17 | 否 | 6.2 | 禁用 CMI 正常关闭 r3 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-mod_manifest.json/（目录） | 2026-12-16 00:01 | 否 | 6.2 | 驱动变量遮蔽前的首个成功关闭轮探针；未计入统计，已从游戏 mods 移出 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-failed-deploybug/（目录） | 2026-12-16 00:03 | 否 | 6.2 | 驱动故障后残留探针的归档；已从游戏 mods 移出并保留作审计证据 | 是 |
| review-20261216-build/build-115/（目录） | 2026-12-16 00:21 | 否 | 205.5 | 用当前 0.115.0 引用独立复建 0.5.3 的输出；0 错误 0 警告，哈希 41e38f11 | 是 |
| review-20261216-build/build-111/（目录） | 2026-12-16 00:22 | 否 | 205.5 | 用留存 0.111.1 引用独立复建 0.5.3 的输出；0 错误 0 警告，哈希 3e12c2ef | 是 |
| review-20261216-build/build-repro/（目录） | 2026-12-16 00:21 | 否 | 205.5 | 0.115 引用下指定原 SourceRevisionId 的复建对照；哈希 993111a3 | 是 |
| review-20261216-build/build-111-repro/（目录） | 2026-12-16 00:22 | 否 | 205.5 | 0.111.1 引用下指定原 SourceRevisionId 的复建对照；哈希 0a832b41 | 是 |
| review-20261216-build/build-115.log | 2026-12-16 00:21 | 否 | 0.4 | 0.115 引用独立复建日志；0 错误 0 警告 | 是 |
| review-20261216-build/build-111.log | 2026-12-16 00:21 | 否 | 0.4 | 0.111.1 引用独立复建日志；0 错误 0 警告 | 是 |
| review-20261216-build/build-repro.log | 2026-12-16 00:21 | 否 | 0.4 | 0.115 引用指定源修订复建日志 | 是 |
| review-20261216-build/build-111-repro.log | 2026-12-16 00:22 | 否 | 0.4 | 0.111.1 引用指定源修订复建日志 | 是 |
| fix-20261216/decompiled/StartRunLobby.cs | 2026-12-16 02:00 | 否 | 39 | 0.115.0 StartRunLobby 反编译；复核加入、准备、离开与开局条件 | 是 |
| fix-20261216/decompiled/LoadRunLobby.cs | 2026-12-16 02:00 | 否 | 16.5 | 0.115.0 LoadRunLobby 反编译；复核 load 晚加入同型路径 | 是 |
| fix-20261216/decompiled/RunLobby.cs | 2026-12-16 02:00 | 否 | 9.9 | 0.115.0 RunLobby 反编译；复核 rejoin/离开路径 | 是 |
| fix-20261216/decompiled/NMultiplayerTest.cs | 2026-12-16 02:00 | 否 | 39.3 | 0.115.0 测试场景反编译；确认准备、角色与开局接线 | 是 |
| fix-20261216/decompiled/PlayerJoinedMessage.cs | 2026-12-16 02:04 | 否 | 1 | 0.115.0 加入消息定义 | 是 |
| fix-20261216/decompiled/PlayerReconnectedMessage.cs | 2026-12-16 02:04 | 否 | 1.1 | 0.115.0 重连消息定义 | 是 |
| fix-20261216/decompiled/StartRunLobbyPlayer.cs | 2026-12-16 02:04 | 否 | 0.1 | ilspy 命名空间查询失败输出；未用于结论 | 否 |
| fix-20261216/decompiled/LoadRunLobbyPlayer.cs | 2026-12-16 02:04 | 否 | 0.1 | ilspy 命名空间查询失败输出；未用于结论 | 否 |
| fix-20261216/decompiled/ModManager.cs | 2026-12-16 02:36 | 否 | 48.6 | 0.115.0 ModManager 反编译；确认测试别名文件命名与加载行为 | 是 |

## 0.5.2

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| fault-build/（目录） | 2026-12-15 21:09 | 是 | 135 | RQ-012 FaultInjectionProbe 的最终构建 bin/obj；测试后已从游戏 mods 移出并回收 | 是 |
| appdata-fault-115-1/（目录） | 2026-12-15 20:48 | 是 | 347728 | 旧 0.5.2 首轮诊断用 APPDATA 副本；Loadout 未禁用；经用户同意已移入回收站 | 否 |
| appdata-fault-115-2-cards/（目录） | 2026-12-15 21:00 | 是 | 347620 | 卡片套件迭代用 APPDATA 副本；已禁用 Loadout；已移入回收站 | 否 |
| appdata-fault-115-3-noncards/（目录） | 2026-12-15 21:04 | 是 | 346661 | 非卡牌迭代用 APPDATA 副本；Loadout 卡住主线程，超时结束；已移入回收站 | 否 |
| appdata-fault-115-4-cards/（目录） | 2026-12-15 21:15 | 是 | 347585 | 0.5.3 升版前修复候选 7058 的卡片轮 APPDATA 副本；已移入回收站 | 否 |
| appdata-fault-115-4-noncards/（目录） | 2026-12-15 21:12 | 是 | 347635 | 同候选 7058 的非卡牌轮 APPDATA 副本；已移入回收站 | 否 |
| appdata-fault-115-5-cards/（目录） | 2026-12-15 21:26 | 是 | 347588 | 最终 0.5.3 DLL 卡片轮 APPDATA 副本；经用户同意已移入回收站 | 否 |
| appdata-fault-115-5-noncards/（目录） | 2026-12-15 21:23 | 是 | 347629 | 最终 0.5.3 DLL 非卡牌轮 APPDATA 副本；经用户同意已移入回收站 | 否 |
| build111-053/（目录） | 2026-12-15 21:18 | 是 | 27 | 使用自定义输出路径对照 0.111.1 构建的失败中间产物；obj 冲突，无复用价值；已移入回收站 | 否 |
| final-053-115/（目录） | 2026-12-15 21:19 | 是 | 156 | 最终 0.5.3 源码按 0.115.0 引用的本地构建 DLL 7997；交付采用 0.111.1 引用构建 82e3；已移入回收站 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-1/（目录） | 2026-12-15 20:44 | 是 | 32 | 首轮探针；测试后从游戏 mods 移出并回收 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-2-cards/（目录） | 2026-12-15 20:57 | 是 | 35 | 卡片套件迭代探针；已移出游戏 mods 并回收 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-3-noncards/（目录） | 2026-12-15 21:01 | 是 | 34 | 非卡牌迭代探针；卡住的进程被驱动结束后移出并回收 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-4-cards/（目录） | 2026-12-15 21:12 | 是 | 35 | 候选 7058 卡片轮探针；已移出游戏 mods 并回收 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-4-noncards/（目录） | 2026-12-15 21:09 | 是 | 35 | 候选 7058 非卡牌轮探针；已移出游戏 mods 并回收 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-5-cards/（目录） | 2026-12-15 21:23 | 是 | 35 | 最终 0.5.3 卡片轮探针；已移出游戏 mods 并回收 | 是 |
| game-mod-backup/FaultInjectionProbe-after-115-5-noncards/（目录） | 2026-12-15 21:20 | 是 | 35 | 最终 0.5.3 非卡牌轮探针；已移出游戏 mods 并回收 | 是 |
| game-mod-backup/CharacterModIsolation-before-rq012-fix/（目录） | 2026-12-15 20:57 | 是 | 158 | 旧 0.5.2 DLL F2D 与清单备份；本地构建修复前回退副本；0.5.2 包仍保留；备份已回收 | 是 |
| build-FaultInjectionProbe.log | 2026-12-15 20:43 | 是 | 0.4 | 探针首次构建失败记录（Environment/UiHelper 两处编译错误）；随后修正；已移入回收站 | 否 |
| build-FaultInjectionProbe-2.log | 2026-12-15 20:56 | 是 | 0.3 | 探针第二版构建；0 错误；已移入回收站 | 否 |
| build-FaultInjectionProbe-3.log | 2026-12-15 21:01 | 是 | 0.3 | 探针移除冗余清空判定后的构建；0 错误；已移入回收站 | 否 |
| build-FaultInjectionProbe-4.log | 2026-12-15 21:09 | 是 | 0.3 | 探针最终版构建；0 错误、0 警告；已移入回收站 | 是 |
| build-cmi-rq012-fix.log | 2026-12-15 20:53 | 是 | 0.7 | 修复后、升版前的中间构建；0 警告；候选 DLL 7058；已移入回收站 | 否 |
| build-cmi-0.5.3.log | 2026-12-15 21:18 | 是 | 0.5 | 0.5.3 最终构建（0.115.0 引用）；RitsuLib 0.6.23 与下限一致；0 警告；已移入回收站 | 是 |
| build-cmi-0.5.3-final.log | 2026-12-15 21:42 | 是 | 0.4 | 从恢复后的最终源码重编；0.111.1 引用、0 警告；确定性复现 DLL 82E3；核对包与部署副本字节一致；已移入回收站 | 是 |
| build-cmi-0.5.3-against-111.log | 2026-12-15 21:18 | 是 | 9.4 | 0.111.1 对照构建首次失败：自定义 obj 未排除旧 obj，重复程序集特性；非产品失败；已移入回收站 | 否 |
| build-cmi-0.5.3-against-111-retry.log | 2026-12-15 21:19 | 是 | 0.4 | 0.111.1 对照构建重试成功；0 警告；DLL 82E3；已移入回收站 | 是 |
| fault-diag/stall-115-3-clrstack.txt | 2026-12-15 21:08 | 是 | 5.8 | 停滞进程主线程栈文本；位于 NLoadoutPanelButton.UpdateRainbowColor；已移入回收站 | 是 |
| fault-diag/stall-115-3.dmp | 2026-12-15 21:08 | 是 | 9711929 | 约 9.5 GB 的 dotnet-dump 全内存转储；仅本机诊断，严禁上传；经用户同意已移入回收站 | 是 |
| build-P0Probe-111.log | 2026-12-14 18:17 | 否 | 3.4 | 0.111.1 P0Probe 构建；0 错误、5 个可空警告 | 是 |
| P0Probe-111/（目录） | 2026-12-14 18:17 | 否 | 98 | 0.111.1 P0Probe 构建产物；测试用副本装入游戏后已移出 | 是 |
| appdata-111-load/（目录） | 2026-12-14 18:20 | 是 | 58368 | 0.111.1 加载测试 APPDATA 副本；已清理 | 否 |
| appdata-111-probe/（目录） | 2026-12-14 18:26 | 是 | 58368 | 0.111.1 手动 MGR 测试 APPDATA 副本；已清理 | 否 |
| appdata-111-auto/（目录） | 2026-12-14 18:28 | 是 | 57344 | 0.111.1 自动 MGR 测试 APPDATA 副本；已清理 | 否 |
| appdata-111-auto-vanilla/（目录） | 2026-12-14 18:30 | 是 | 58368 | 首次原版局测试 APPDATA 副本；启动停滞，已清理 | 否 |
| appdata-111-auto-vanilla2/（目录） | 2026-12-14 18:50 | 是 | 57344 | 原版摄政测试 APPDATA 副本；已清理 | 否 |
| game-mod-backup/P0Probe-111-used/（目录） | 2026-12-14 18:51 | 否 | 98 | 0.111.1 测试用 P0Probe；测试后从游戏 mods 移出 | 是 |
| build-111-ritsu0622.log | 2026-12-14 16:54 | 否 | 0.4 | 0.111.1 参考程序集 + RitsuLib 0.6.22 构建；0 错误、0 警告；DLL f2d516 | 是 |
| ref-111-ritsu0622/（目录） | 2026-12-14 16:54 | 否 | 18432 | 构建引用：0.111.1 sts2 + 0.115 GodotSharp/Harmony/Steamworks | 是 |
| ritsu0622-out/（目录） | 2026-12-14 16:54 | 否 | 157.5 | 0.6.22 重构建 DLL 暂存 | 否 |
| package-0622/（目录） | 2026-12-14 17:05 | 否 | 1279 | 新候选包四文件；DLL f2d516、manifest 0.6.22 | 是 |
| package-0622/extracted/（目录） | 2026-12-14 17:05 | 否 | 1279 | 新包解压校验副本；DLL/manifest 比对通过 | 是 |
| CharacterModIsolation-0.5.2-pre-0622.zip | 2026-12-14 17:05 | 否 | 1286 | 0.6.21 旧候选包备份；已被新包取代 | 是 |
| game-mod-backup/P0Probe-used-0622/（目录） | 2026-12-14 17:03 | 否 | 98 | 0.115 内容探针临时测试模组；测试后已移出游戏 mods | 是 |
| build-111/final.log | 2026-12-14 01:54 | 否 | 1 | 0.111.1 0.5.2 构建；0 错误、0 警告；历史 | 是 |
| build-115/build.log | 2026-12-14 01:54 | 否 | 1 | 0.115.0 0.5.2 编译；0 错误、0 警告；历史 | 是 |
| build-111/review-fix.log | 2026-12-14 04:51 | 否 | 0.5 | 0.111.1 0.5.2 复核后构建；0 错误、0 警告；DLL 95896595 | 是 |
| build-115/review-fix.log | 2026-12-14 04:51 | 否 | 0.4 | 0.115.0 0.5.2 复核后编译；0 错误、0 警告；DLL 73df8b51 | 是 |
| state-test.stdout | 2026-12-14 04:16 | 否 | 160.5 | 第一轮状态测试；已被 state-test4 取代 | 否 |
| state-test2.stdout | 2026-12-14 04:17 | 否 | 159.9 | 0.111.1 旧版状态测试：单个旧哈希；已被 state-test4 取代 | 否 |
| state-test3.stdout | 2026-12-14 04:43 | 否 | 160.6 | 0.111.1 状态测试：两个旧哈希；guard/hash-chain 前 | 否 |
| state-test4.stdout | 2026-12-14 04:45 | 否 | 160.8 | 0.111.1 状态测试：guard、hash-chain、两个旧 ack、当前 ack | 是 |
| review-appdata/（目录） | 2026-12-14 04:35 | 是 | 3072000 | 0.5.2 测试 APPDATA 副本；已移入回收站；日志保留在 preserved-logs/ | 否 |
| test-appdata/（目录） | 2026-12-14 04:35 | 是 | 1400000 | 0.5.2 测试 APPDATA 副本；已移入回收站；日志保留在 preserved-logs/ | 否 |
| state-test-appdata/（目录） | 2026-12-14 04:35 | 是 | 337000 | 0.5.2 单进程状态测试 APPDATA；已移入回收站；日志保留 | 否 |
| preserved-logs/（目录） | 2026-12-14 05:33 | 否 | 51600 | 清理前从测试 APPDATA 保留的 .log 与兼容报告；供追溯 | 是 |
| test-build/（目录） | 2026-12-14 04:35 | 否 | 98 | 0.5.2 测试构建目录；未入库 | 否 |
| game-mod-backup/（目录） | 2026-12-14 05:05 | 否 | 65000 | 已从游戏 mods 移出的 P0Probe/MPTestProbe/RitsuLibLocalTest/P0Probe-115；测试结束 | 否 |
| matrix/（目录） | 2026-12-14 06:05 | 否 | 15 | 0.115 测试设置变体与 CMI 总开关配置；日志在 8.TEST | 是 |
| game-mod-backup/MPTestProbe-after-tests/（目录） | 2026-12-14 06:59 | 否 | 20.8 | 测试后移出的 MPTestProbe；游戏 mods 已恢复 | 是 |
| game-mod-backup/P0Probe-115-after-tests/（目录） | 2026-12-14 06:03 | 否 | 97.3 | 测试后移出的 P0Probe-115；游戏 mods 已恢复 | 是 |
| game-mod-backup/QuitProbe-after-tests/（目录） | 2026-12-14 06:50 | 否 | 6.2 | 测试后移出的 QuitProbe；游戏 mods 已恢复 | 是 |
| game-mod-backup/STS2-RitsuLib-local-after-tests/（目录） | 2026-12-14 07:10 | 否 | 62932.1 | 测试后移出的本地 RitsuLib 0.6.21 副本；游戏 mods 已恢复 | 是 |
| game-mod-backup/MPTestProbe-steam-after/（目录） | 2026-12-14 16:42 | 否 | 37 | 真实 Steam 双端尝试后移出的测试探针；游戏 mods 只保留 CharacterModIsolation | 是 |
| candidate/build.log | 2026-12-14 05:51 | 否 | 0.4 | 临时 0.111 sts2 + 0.115 Godot/Steamworks 构建；DLL 8016，未用于候选 | 否 |
| candidate/out/（目录） | 2026-12-14 05:51 | 否 | 157.5 | 临时构建输出；DLL 8016，未用于候选 | 否 |
| candidate/refs111/（目录） | 2026-12-14 05:51 | 否 | 17800 | 临时参考程序集：0.111 sts2/Harmony + 0.115 Godot/Steamworks | 否 |
| candidate/package/（目录） | 2026-12-14 05:55 | 否 | 1635 | 0.5.2 候选包四文件；DLL 9589 | 是 |
| candidate/extracted/（目录） | 2026-12-14 05:55 | 否 | 1635 | 候选包解压校验副本；DLL 与 manifest 比对通过 | 是 |
| decompiled-1111/StartRunLobby.cs | 2026-12-14 01:20 | 否 | 31 | 0.111.1 大厅反编译，用于确认移除顺序 | 是 |
| test-mods/MPTestProbe/（目录） | 2026-12-14 02:05 | 否 | 16 | 三人 ENet 测试模组；已移出游戏 mods | 是 |
| test-mods/P0Probe/（目录） | 2026-12-14 02:05 | 否 | 82 | Orobas 探针；已移出游戏 mods | 是 |
| test-mods/RitsuLibLocalTest/（目录） | 2026-12-14 02:05 | 否 | 63488 | 本地 RitsuLib 测试副本；已移出游戏 mods | 是 |
| test-logs/（目录） | 2026-12-14 02:10 | 否 | 2500 | 0.5.2 原始测试 stdout/stderr；含本机路径，未入库 | 是 |

## 0.5.1

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| review-20261213/p0-mgr.stdout | 2026-12-13 22:58 | 否 | 537 | 修复后 MGR 4 角色模组；66 补丁、Orobas 6、读档策略 2/2 | 是 |
| review-20261213/p0-mgr-before-patchfix.stdout | 2026-12-13 22:38 | 否 | 535 | 第一轮修复；61 补丁、5 缺失、Orobas 7 | 是 |
| review-20261213/p0-summary-2.txt | 2026-12-13 22:58 | 否 | 4 | Orobas 复测摘要 | 是 |
| review-20261213/settings.enabled.save | 2026-12-13 22:52 | 否 | 13.4 | 0.5.1 探针设置副本 | 是 |
| review-20261213/run_p0_mgr.py | 2026-12-13 22:52 | 否 | 3.1 | 0.5.1 探针脚本；已复制到 8.TEST | 是 |
| mp-pair-20261213e/（目录） | 2026-12-13 23:00 | 否 | 350 | 绝对路径客户端的 ENet 测试；房主/客机日志 | 是 |
| test-mods/STS2-RitsuLib/（目录） | 2026-12-13 22:47 | 否 | 63488 | 测试用本地 RitsuLib 副本；已移出游戏 mods | 是 |
| test-mods/MPTestProbe/（目录） | 2026-12-13 22:55 | 否 | 16 | 测试用 ENet 探针；已移出游戏 mods | 是 |
| test-mods/P0Probe/（目录） | 2026-12-13 22:35 | 否 | 82 | 测试用 P0/P4 探针；已移出游戏 mods | 是 |
| build-115/（目录） | 2026-12-13 23:00 | 否 | 400 | 0.115 参考程序集编译产物 | 是 |
| accidental-game-TMP/（目录） | 2026-12-13 22:48 | 否 | 99 | 相对 OutDir 产生的游戏目录临时日志 | 否 |
| accidental-game-TMP-original/（目录） | 2026-12-13 22:48 | 否 | 99 | 原游戏目录 TMP 移动副本 | 否 |

## 0.5.0

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| review-20261213/appdata/（目录） | 2026-12-13 21:30 | 否 | 346112 | 审阅用 APPDATA 基础副本；含游戏设置与用户文件 | 是 |
| review-20261213/appdata-on/（目录） | 2026-12-13 21:31 | 否 | 346112 | 启用 CMI 的独立 APPDATA；启动/关闭测量 | 是 |
| review-20261213/appdata-off/（目录） | 2026-12-13 21:31 | 否 | 346112 | 禁用 CMI 的独立 APPDATA；基线 | 是 |
| review-20261213/settings.enabled.save | 2026-12-13 21:30 | 否 | 13.4 | CMI 启用设置副本 | 是 |
| review-20261213/settings.disabled.save | 2026-12-13 21:30 | 否 | 13.4 | CMI 禁用设置副本 | 是 |
| review-20261213/run_startup.py | 2026-12-13 21:30 | 否 | 3.7 | 启动 A/B 测量脚本；已复制到 8.TEST | 是 |
| review-20261213/run_quit.py | 2026-12-13 21:40 | 否 | 3.1 | 关闭测量脚本；已复制到 8.TEST | 是 |
| review-20261213/run_p0_mgr.py | 2026-12-13 22:00 | 否 | 2.9 | MGR 定向探针脚本；已复制到 8.TEST | 是 |
| review-20261213/startup-on-1.log | 2026-12-13 21:35 | 否 | 406 | 启用 CMI 的启动原始日志；已复制到 8.TEST | 是 |
| review-20261213/startup-off-1.log | 2026-12-13 21:35 | 否 | 397 | 禁用 CMI 的启动原始日志；已复制到 8.TEST | 是 |
| review-20261213/quit-on-stdout.log | 2026-12-13 21:52 | 否 | 407 | 启用 CMI 的关闭原始日志；已复制到 8.TEST | 是 |
| review-20261213/quit-off-stdout.log | 2026-12-13 21:55 | 否 | 398 | 禁用 CMI 的关闭原始日志；已复制到 8.TEST | 是 |
| review-20261213/p0-mgr.stdout | 2026-12-13 22:07 | 否 | 537 | MGR 定向探针原始日志；已复制到 8.TEST | 是 |
| review-20261213/QuitProbe/（目录） | 2026-12-13 21:37 | 否 | 4 | 临时关闭探针源码与构建；已移出游戏 mods | 是 |
| review-20261213/deployed-QuitProbe/（目录） | 2026-12-13 21:46 | 否 | 16 | 已移出游戏 mods 的部署副本 | 否 |
| review-20261213/deployed-P0Probe/（目录） | 2026-12-13 22:00 | 否 | 75 | 已移出游戏 mods 的探针部署副本 | 否 |
| review-20261213/decompiled-review/（目录） | 2026-12-13 21:31 | 否 | 60 | 子代理反编译的大厅类源码；仅审阅 | 是 |
| review-20261213/build-release/（目录） | 2026-12-13 21:47 | 否 | 400 | 0.111.1 Release 临时构建 | 是 |
| review-20261213/build-115/（目录） | 2026-12-13 21:51 | 否 | 400 | 0.115.0 编译临时产物 | 是 |
| mp-pair-host.stdout | 2026-12-12 20:42 | 否 | 169.8 | 本地双实例房主日志；已复制到 8.TEST | 是 |
| mp-pair-host.stderr | 2026-12-12 20:42 | 否 | 0.1 | 房主 stderr；无头渲染提示 | 否 |
| mp-pair-client.stdout | 2026-12-12 20:42 | 否 | 170.4 | 本地双实例客机日志；已复制到 8.TEST | 是 |
| mp-pair-client.stderr | 2026-12-12 20:42 | 否 | 0 | 客机 stderr；空 | 否 |
| run-mp-pair.ps1 | 2026-12-12 20:40 | 否 | 1.9 | 双实例启动/资源采样脚本 | 是 |
| run-mp-host.ps1 | 2026-12-12 20:20 | 否 | 0.5 | 单实例房主启动脚本 | 是 |
| MPTestProbe/Probe.cs | 2026-12-12 20:32 | 否 | 6.3 | 临时 ENet 双实例探针源码 | 是 |
| MPTestProbe/MPTestProbe.csproj | 2026-12-12 20:32 | 否 | 0.8 | 临时探针项目 | 是 |
| MPTestProbe/bin/Release/MPTestProbe.dll | 2026-12-12 20:32 | 否 | 13.0 | 临时探针构建；已移出游戏 mods | 是 |
| MPTestProbe/mod_manifest.json | 2026-12-12 20:32 | 否 | 0.3 | 临时探针清单 | 否 |
| MPTestProbe-deployed/（目录） | 2026-12-12 20:54 | 否 | 15 | 部署副本；已移出游戏 mods | 是 |
| STS2-RitsuLib-local/（目录） | 2026-12-12 20:54 | 否 | 63488 | 本地 RitsuLib 0.6.21 副本；Steam 关闭测试用；已移出游戏 mods | 是 |
| mp-client-appdata/（目录） | 2026-12-12 20:42 | 否 | 280 | 客机隔离 APPDATA；含本地设置证据 | 是 |
| trigger-111.stdout | 2026-12-12 06:26 | 否 | 490.6 | 单机 AutoSlayer 实际局；第一幕 17 层、第二幕 6 层；已复制到 8.TEST | 是 |
| trigger-111.stderr | 2026-12-12 06:26 | 否 | 191.3 | 同次 stderr | 否 |
| trigger.autoslay.log | 2026-12-12 06:26 | 否 | 65.6 | AutoSlay 独立日志 | 是 |
| run-f14-111.ps1 | 2026-12-12 06:20 | 否 | 0.6 | 延迟 AutoSlayer 触发器启动脚本 | 是 |
| AutoSlayTrigger/TriggerMod.cs | 2026-12-12 06:22 | 否 | 0.8 | 临时延迟触发器源码 | 是 |
| AutoSlayTrigger/AutoSlayTrigger.csproj | 2026-12-12 06:22 | 否 | 0.8 | 临时触发器项目 | 是 |
| AutoSlayTrigger/bin/Release/AutoSlayTrigger.dll | 2026-12-12 06:22 | 否 | 6.5 | 临时触发器；已移出游戏 mods | 否 |
| AutoSlayTrigger/mod_manifest.json | 2026-12-12 06:22 | 否 | 0.3 | 临时触发器清单 | 否 |
| reviewfix-111.stdout | 2026-12-12 05:48 | 否 | 318.2 | 审阅修复后 0.111.1 无头加载；56 补丁、0 失败；已复制到 8.TEST | 是 |
| reviewfix-111.stdout.stderr | 2026-12-12 05:48 | 否 | 108.7 | 同次 stderr | 否 |
| reviewfix-111.exit | 2026-12-12 05:48 | 否 | 0 | 脚本主动结束记录 | 否 |
| final-111.stdout | 2026-12-12 05:16 | 否 | 318.2 | 0.5.0 0.111.1 最终无头加载；56 补丁、0 失败；已复制到 8.TEST | 是 |
| final-111.stdout.stderr | 2026-12-12 05:16 | 否 | 108.7 | 同次 stderr；第三方模组既有输出 | 否 |
| final-111.exit | 2026-12-12 05:16 | 否 | 0 | 脚本主动结束记录 | 否 |
| headless-111.stdout | 2026-12-12 05:08 | 否 | 318.1 | 0.5.0 首轮 0.111.1 加载；已成功但脚本未就绪 | 否 |
| headless-111.stdout.stderr | 2026-12-12 05:08 | 否 | 107.4 | 同次 stderr | 否 |
| headless-111.exit | 2026-12-12 05:08 | 否 | 0 | 首轮结束记录 | 否 |
| autoslay2-111.stdout | 2026-12-12 05:54 | 否 | 318.8 | 180 秒 AutoSlayer 探针；仍只到主菜单 | 是 |
| autoslay2-111.stderr | 2026-12-12 05:54 | 否 | 124.1 | 同次 stderr | 否 |
| autoslay-111.stdout | 2026-12-12 05:19 | 否 | 318.8 | 临时 AutoSlayer 探针；90 秒只到主菜单 | 是 |
| autoslay-111.stderr | 2026-12-12 05:19 | 否 | 124.1 | 同次 stderr | 否 |
| run-autoslay-111.ps1 | 2026-12-12 05:19 | 否 | 0.8 | 临时 AutoSlayer 启动脚本 | 是 |
| policy-probe/Program.cs | 2026-12-12 05:12 | 否 | 3.0 | 策略哈希/序列化往返探针源码 | 是 |
| policy-probe/policy-probe.csproj | 2026-12-12 05:12 | 否 | 0.4 | 策略探针项目文件 | 是 |
| 115refs/sts2.dll | 2026-12-12 05:09 | 否 | 10659 | 0.115.0 编译引用副本 | 是 |
| 115refs/0Harmony.dll | 2026-12-12 05:09 | 否 | 2273 | 编译引用副本 | 否 |
| 115refs/GodotSharp.dll | 2026-12-12 05:09 | 否 | 5482 | 编译引用副本 | 否 |
| 115refs/Steamworks.NET.dll | 2026-12-12 05:09 | 否 | 379 | 编译引用副本 | 否 |
| build-115/Debug/CharacterModIsolation.dll | 2026-12-12 05:24 | 否 | 156.5 | 0.115.0 编译产物；SHA-256 43f5c3f2... | 是 |
| package/CharacterModIsolation.dll | 2026-12-12 05:25 | 否 | 156.5 | 0.5.0 打包 staging；0.111.1 构建；DLL SHA-256 fb3d52b3... | 是 |
| package/CharacterModIsolation.pck | 2026-12-12 05:25 | 否 | 518.4 | 0.5.0 打包 staging 封面资源 | 否 |
| package/mod_image.png | 2026-12-12 05:25 | 否 | 958.4 | 0.5.0 打包 staging 封面图 | 否 |
| package/mod_manifest.json | 2026-12-12 05:25 | 否 | 0.5 | 0.5.0 打包 staging 清单 | 是 |
| AutoSlayProbe-deployed/AutoSlayProbe.dll | 2026-12-12 05:19 | 否 | 13.0 | 临时探针 DLL，已移出游戏 mods | 否 |
| AutoSlayProbe-deployed/mod_manifest.json | 2026-12-12 05:19 | 否 | 0.3 | 临时探针清单 | 否 |
| review-ritsu/classes.txt | 2026-12-13 22:00 | 否 | 316.4 | 审阅用 RitsuLib 类型清单；2026-12-15 从 TMP 根目录归入 0.5.0；未被文档引用 | 否 |
| review-ritsu/mcr.cs | 2026-12-13 22:01 | 否 | 176.6 | 审阅用反编译中间源码；2026-12-15 从 TMP 根目录归入 0.5.0；未被文档引用 | 否 |

## 0.4.0

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| build-111.log | 2026-12-12 03:38 | 否 | 0.5 | 0.4.0 用 0.111.1 程序集构建；0 警告、0 错误 | 是 |
| build-115.log | 2026-12-12 03:38 | 否 | 0.4 | 0.4.0 用 0.115.0 程序集构建；0 警告、0 错误 | 是 |
| game.pid | 2026-12-12 03:33 | 是 | 0.1 | 无头测试进程号记录 | 否 |
| package/CharacterModIsolation.dll | 2026-12-12 03:41 | 否 | 101 | 0.4.0 打包 staging；0.111.1 构建；与交付 DLL 一致 | 是 |
| package/mod_manifest.json | 2026-12-12 03:41 | 否 | 0.5 | 0.4.0 打包 staging 清单 | 是 |
| package/mod_image.png | 2026-12-12 03:41 | 是 | 958 | 0.4.0 打包 staging 封面图 | 否 |
| package/CharacterModIsolation.pck | 2026-12-12 03:41 | 是 | 518 | 0.4.0 打包 staging 封面资源 | 否 |
| 0.4.0-build-probe.log | 2026-12-12 03:33 | 是 | 0.5 | 0.4.0 构建探针原始日志；2026-12-15 从 TMP 根目录归入 0.4.0；无复用旧文件已回收 | 否 |
| 0.4.0-build-probe-query.log | 2026-12-12 03:35 | 是 | 0.5 | 0.4.0 查询探针构建原始日志；2026-12-15 从 TMP 根目录归入 0.4.0；无复用旧文件已回收 | 否 |

## 0.3.7

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| build.log | 2026-12-12 03:07 | 否 | 0.5 | 0.3.7 Release 构建日志；0 警告、0 错误；RitsuLib 0.6.19 | 是 |
| settings-before-test.json | 2026-12-12 03:08 | 否 | 0.4 | 0.3.7 无头测试前的 CMI 设置备份；已恢复 | 是 |

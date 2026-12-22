# 测试文件登记

- 建立时间：2026-11-17 02:16
- 覆盖版本：0.3.7、0.4.0、0.5.0、0.5.1、0.5.2、0.5.3、0.5.4、0.5.5、0.5.6、0.5.7、0.5.8。0.0.0 至 0.3.6 见 [001-测试文件登记.md](001-测试文件登记.md)。
- 说明：版本表路径相对 `8.TEST/<version>/`；文件大小单位为 KB；`CI-CD` 单独登记。

## 0.5.8

| 文件名 | 创建时间 | 是否清理 | 文件大小(KB) | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| ActIsolationProbe/ActIsolationProbe.csproj | 2026-12-17 20:40 | 否 | 1.3 | 选幕隔离只读探针项目；引用游戏 0.115.0 程序集 | 是 |
| ActIsolationProbe/mod_manifest.json | 2026-12-17 20:40 | 否 | 0.3 | 探针模组清单；不进入产品 | 是 |
| ActIsolationProbe/Probe.cs | 2026-12-17 20:40 | 否 | 7.6 | 在真实游戏进程调用 GetRandomList、GetDefaultList、ActsByIndex 并记录保护/隔离结果 | 是 |
| ActIsolationProbe/run_act_probe.py | 2026-12-17 20:40 | 否 | 5.4 | 隔离 APPDATA 的无头驱动；实际只加载 RitsuLib、wtw、候选别名与探针，运行后移出临时模组 | 是 |
| ActIsolationProbe/verify_act_probe.py | 2026-12-17 20:40 | 否 | 2.9 | 对照旧版与候选 JSON 的 23 项断言 | 是 |
| ActIsolationProbe/verify-final.txt | 2026-12-17 21:09 | 否 | 1.4 | 最终 23 项断言通过记录 | 是 |
| ActIsolationProbe/bin/、obj/（生成目录） | 2026-12-17 20:40 | 否 | 83.6 | 探针 Release 编译与 NuGet/MSBuild 自动生成物，共 22 个文件；可由项目和源码重建 | 否 |
| AutoSlayerProbe/AutoSlayerProbe.csproj | 2026-12-22 22:45 | 否 | 1.3 | 真实配置无头 AutoSlayer 临时探针项目；引用 v0.115.0 运行副本程序集 | 是 |
| AutoSlayerProbe/mod_manifest.json | 2026-12-22 22:44 | 否 | 0.3 | 临时探针模组清单；最低游戏版本 0.115.0 | 是 |
| AutoSlayerProbe/Probe.cs | 2026-12-22 22:45 | 否 | 3.5 | 只绕过发行版门禁并把 AutoSlayer 随机角色选择固定为原版摄政 | 是 |
| AutoSlayerProbe/run_autoslay_real.py | 2026-12-22 22:45 | 否 | 2.8 | 真实配置无头 AutoSlayer 驱动；记录 stdout、stderr、AutoSlayer 日志、退出码与耗时 | 是 |
| AutoSlayerProbe/restore_steam_cloud.py | 2026-12-22 22:50 | 否 | 5.5 | 通过 Steam Remote Storage API 比对、写回和核对云缓存文件 | 是 |
| AutoSlayerProbe/bin/、obj/（生成目录） | 2026-12-22 22:45 | 否 | 72.1 | 探针 Release 编译与 NuGet/MSBuild 自动生成物，共 22 个文件；可由项目和源码重建 | 否 |
| autoslay-real-20261222/summary.md | 2026-12-22 23:05 | 否 | 2.6 | 成功对局脱敏摘要；含命令、关键日志、统计和恢复结论 | 是 |

## 0.5.7

| 文件名 | 创建时间 | 是否清理 | 文件大小(KB) | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| MultiplayerStateProbe/StateTests.cs | 2026-12-16 21:39 | 否 | 67 | 0.5.7 持久状态/并发探针源码；33 场景含 3 个确认前暂存回归 | 是 |
| MultiplayerStateProbe/EnetScenario.cs | 2026-12-17 01:25 | 否 | 17.7 | 本地 ENet 探针；支持准备门、真实断线观察、host run-ready；`CMI_PROBE_111` 条件排除 0.115 专属 rejoin 辅助路径 | 是 |
| MultiplayerStateProbe/RuntimeInvariantTests.cs | 2026-12-16 21:39 | 否 | 21 | 真实 Harmony 接线及 SendAck 测试计数夹具 | 是 |
| MultiplayerStateProbe/Probe.cs | 2026-12-16 20:54 | 否 | 2 | 0.5.7 探针入口 | 是 |
| MultiplayerStateProbe/MultiplayerStateProbe.csproj | 2026-12-16 20:54 | 否 | 1 | 探针项目；引用 0.115.0 程序集 | 是 |
| MultiplayerStateProbe/mod_manifest.json | 2026-12-16 20:54 | 否 | 1 | 探针清单；不进入产品 | 是 |
| ScenarioProbe/Probe.cs | 2026-12-16 21:25 | 否 | 6 | 内置场景放行与 CMI 设置/首次 Hello 延迟夹具 | 是 |
| ScenarioProbe/ScenarioProbe.csproj | 2026-12-16 21:25 | 否 | 1 | 内置场景探针项目 | 是 |
| ScenarioProbe/mod_manifest.json | 2026-12-16 21:25 | 否 | 1 | 内置场景探针清单；不进入产品 | 是 |
| state-20261216/run_state_probe.py | 2026-12-16 21:08 | 否 | 11 | 状态探针驱动；隔离 APPDATA，校验版本/哈希/退出码 | 是 |
| state-20261216/state-verified-057-state-1.summary.json | 2026-12-16 22:48 | 否 | 1 | 最终提交后 0.115.0 状态探针摘要；33/202 通过 | 是 |
| state-20261216/state-verified-057-state-1.stdout | 2026-12-16 22:48 | 否 | 343.4 | 状态探针完整 stdout；本机忽略 | 是 |
| state-20261216/state-verified-057-state-1.stderr | 2026-12-16 22:48 | 否 | 69.3 | 状态探针 stderr；第三方输出 | 否 |
| enet-20261216/run_late_join.py | 2026-12-16 21:10 | 否 | 22 | 三进程 ENet 晚加入驱动 | 是 |
| enet-20261216/run_loss.py | 2026-12-16 22:00 | 否 | 16 | 本地 UDP 转发/丢包与真实耗时驱动 | 是 |
| enet-20261216/run_rejoin.py | 2026-12-16 22:25 | 否 | 16 | 强制离场、新进程同 ID rejoin 的 ENet 驱动 | 是 |
| enet-20261216/loss-verified-057-loss-1.summary.json | 2026-12-16 22:49 | 否 | 24 | 真实 host→client 丢 218 包的耗时、断线条件摘要；PASS | 是 |
| enet-20261216/rejoin-verified-057-rejoin-1.summary.json | 2026-12-16 22:52 | 否 | 22 | 强杀 1002 后主机 rejoin 策略握手与 Running 响应摘要；PASS | 是 |
| enet-20261216/loss-logs/verified-057-loss-1.host.stdout | 2026-12-16 22:49 | 否 | 98.7 | 丢包轮房主完整 stdout；含 timeout/cleanup-timeout；本机忽略 | 是 |
| enet-20261216/loss-logs/verified-057-loss-1.host.stderr | 2026-12-16 22:49 | 否 | 1.3 | 丢包轮房主 stderr；本机忽略 | 否 |
| enet-20261216/loss-logs/verified-057-loss-1.client1.stdout | 2026-12-16 22:49 | 否 | 91.1 | 丢包轮客机完整 stdout；含断开事件；本机忽略 | 是 |
| enet-20261216/loss-logs/verified-057-loss-1.client1.stderr | 2026-12-16 22:49 | 否 | 1.3 | 丢包轮客机 stderr；本机忽略 | 否 |
| enet-20261216/rejoin-logs/verified-057-rejoin-1.host.stdout | 2026-12-16 22:52 | 否 | 110.8 | 重连轮房主完整 stdout；含 kind=rejoin 策略握手；本机忽略 | 是 |
| enet-20261216/rejoin-logs/verified-057-rejoin-1.host.stderr | 2026-12-16 22:52 | 否 | 1.3 | 重连轮房主 stderr；本机忽略 | 否 |
| enet-20261216/rejoin-logs/verified-057-rejoin-1.client2.stdout | 2026-12-16 22:52 | 否 | 105 | 重连轮留守客机 stdout；本机忽略 | 是 |
| enet-20261216/rejoin-logs/verified-057-rejoin-1.client2.stderr | 2026-12-16 22:52 | 否 | 2.3 | 重连轮留守客机 stderr；本机忽略 | 否 |
| enet-20261216/rejoin-logs/verified-057-rejoin-1.late.stdout | 2026-12-16 22:52 | 否 | 103.1 | 被强杀原 peer 日志；退出码 1 为主动终止；本机忽略 | 是 |
| enet-20261216/rejoin-logs/verified-057-rejoin-1.late.stderr | 2026-12-16 22:52 | 否 | 0.3 | 被强杀原 peer stderr；本机忽略 | 否 |
| enet-20261216/rejoin-logs/verified-057-rejoin-1.rejoiner.stdout | 2026-12-16 22:52 | 否 | 93.3 | 新进程同 ID rejoin 日志；含策略应用与 Running/3 人响应；本机忽略 | 是 |
| enet-20261216/rejoin-logs/verified-057-rejoin-1.rejoiner.stderr | 2026-12-16 22:52 | 否 | 2.3 | rejoin 客机 stderr；本机忽略 | 否 |
| mp-scenario-20261216/run_mp_scenario.py | 2026-12-16 21:34 | 否 | 12 | 真实内置大厅多进程驱动；隔离 APPDATA、可延迟 Hello | 是 |
| mp-scenario-20261216/smoke.scenario | 2026-12-16 21:23 | 否 | 1 | 真实新建两玩家并 5 秒后检查同步 | 是 |
| mp-scenario-20261216/save_reload.scenario | 2026-12-16 21:44 | 否 | 1 | 真实进入战斗、胜利、检查同步、reload 再同步 | 是 |
| mp-scenario-20261216/verified-057-smoke-1.summary.json | 2026-12-16 22:44 | 否 | 21 | 最终提交后真实新建；强制延迟 Hello 1.5 秒、暂存策略、一次卡源查询 removed=8 kept=39；PASS。池名归因见 072-R | 是 |
| mp-scenario-20261216/verified-057-reload-1.summary.json | 2026-12-16 22:45 | 否 | 23 | 最终提交后真实保存/读档、kind=load 再握手与同步；PASS | 是 |
| FilterAuditProbe/FilterAuditProbe.csproj | 2026-12-17 00:30 | 否 | 1.2 | 真实大厅池级审计探针项目；不进入产品 | 是 |
| FilterAuditProbe/mod_manifest.json | 2026-12-17 00:30 | 否 | 0.3 | 审计探针清单；只用于本地测试 | 是 |
| FilterAuditProbe/Probe.cs | 2026-12-17 00:33 | 否 | 12.8 | 继承场景探针并查询三类真实池；第二次运行修正退出期轮询 | 是 |
| followup-20261217/mod_owned_save_reload.scenario | 2026-12-17 00:20 | 否 | 0.3 | 控制台加入 Watcher 牌/遗物/药水、胜利保存后 reload 的场景 | 是 |
| followup-20261217/mod_owned_use_after_reload.scenario | 2026-12-17 00:25 | 否 | 0.6 | reload 后验证遗物识别、Watcher 牌实际打出与药水使用 | 是 |
| followup-20261217/followup-057-owned-1.summary.json | 2026-12-17 00:21 | 否 | 22.9 | 真实存档写入模组内容后读档；PASS | 是 |
| followup-20261217/followup-057-owned-1.host.scenario.log | 2026-12-17 00:21 | 否 | 2.7 | 基础轮房主场景动作记录 | 是 |
| followup-20261217/followup-057-owned-1.client1.scenario.log | 2026-12-17 00:21 | 否 | 2.3 | 基础轮客机场景动作记录 | 否 |
| followup-20261217/followup-057-owned-1.host.stdout | 2026-12-17 00:21 | 否 | 92.9 | 基础轮房主完整 stdout；本机忽略 | 否 |
| followup-20261217/followup-057-owned-1.client1.stdout | 2026-12-17 00:21 | 否 | 94.5 | 基础轮客机完整 stdout；本机忽略 | 否 |
| followup-20261217/followup-057-owned-use-1.summary.json | 2026-12-17 00:27 | 否 | 23 | reload 后实际打出 Watcher 牌、使用药水并移除遗物；PASS | 是 |
| followup-20261217/followup-057-owned-use-1.host.scenario.log | 2026-12-17 00:27 | 否 | 4.6 | 使用轮房主动作记录；含 remove/play/drink | 是 |
| followup-20261217/followup-057-owned-use-1.client1.scenario.log | 2026-12-17 00:27 | 否 | 3.6 | 使用轮客机动作记录 | 否 |
| followup-20261217/followup-057-owned-use-1.host.stdout | 2026-12-17 00:27 | 否 | 116.4 | 使用轮房主完整 stdout；含 PlayCardAction/UsePotionAction；本机忽略 | 是 |
| followup-20261217/followup-057-owned-use-1.client1.stdout | 2026-12-17 00:27 | 否 | 122.8 | 使用轮客机完整 stdout；含中文名「防御」与动作完成；本机忽略 | 是 |
| followup-20261217/followup-057-filter-audit-1.summary.json | 2026-12-17 00:32 | 否 | 24.1 | 首版审计探针退出码异常；场景已完成，夹具错误，不计产品通过 | 是 |
| followup-20261217/followup-057-filter-audit-1.host.scenario.log | 2026-12-17 00:32 | 否 | 4.6 | 首次夹具失败时场景已完成的动作记录 | 是 |
| followup-20261217/followup-057-filter-audit-2.summary.json | 2026-12-17 00:34 | 否 | 24.2 | 修正探针后池级审计与旧档动作轮；两端退出码 0，PASS | 是 |
| followup-20261217/followup-057-filter-audit-2.host.scenario.log | 2026-12-17 00:34 | 否 | 4.6 | 审计轮房主动作记录 | 是 |
| followup-20261217/followup-057-filter-audit-2.client1.scenario.log | 2026-12-17 00:34 | 否 | 3.6 | 审计轮客机动作记录 | 否 |
| followup-20261217/followup-057-filter-audit-2.host.stdout | 2026-12-17 00:34 | 否 | 118.4 | 审计轮房主完整 stdout；含重载前后 FilterAudit；本机忽略 | 是 |
| followup-20261217/followup-057-filter-audit-2.client1.stdout | 2026-12-17 00:34 | 否 | 124.9 | 审计轮客机完整 stdout；含重载前后 FilterAudit；本机忽略 | 是 |
| followup-20261217/followup-20261217-evidence.json | 2026-12-17 00:37 | 否 | 9.4 | 本轮运行结果、存档内容与审计行的脱敏合并摘要 | 是 |
| state-20261216/state-runtime111-057-state-1.summary.json | 2026-12-17 01:27 | 否 | 1.0 | 0.111.1 状态探针摘要；33 场景/202 断言，退出码 0 | 是 |
| state-20261216/state-runtime111-057-state-1.stdout | 2026-12-17 01:27 | 否 | 310.2 | 0.111.1 状态探针完整 stdout；含 RitsuLib 选择、补丁安装与逐场景结果；本机忽略 | 是 |
| state-20261216/state-runtime111-057-state-1.stderr | 2026-12-17 01:27 | 否 | 90.5 | 0.111.1 状态探针完整 stderr；含第三方与引擎输出；本机忽略 | 否 |
| enet-20261216/late-join-runtime111-057-late-1.summary.json | 2026-12-17 01:30 | 否 | 1.9 | 0.111.1 三进程 ENet 晚加入摘要；11 项条件，退出码均 0 | 是 |
| enet-20261216/late-join-runtime111-057-late-1.host.stdout | 2026-12-17 01:30 | 否 | 114.9 | 0.111.1 ENet 房主完整 stdout；含策略确认与握手完成；本机忽略 | 是 |
| enet-20261216/late-join-runtime111-057-late-1.host.stderr | 2026-12-17 01:30 | 否 | 10.7 | 0.111.1 ENet 房主 stderr；第三方与引擎输出；本机忽略 | 否 |
| enet-20261216/late-join-runtime111-057-late-1.client2.stdout | 2026-12-17 01:30 | 否 | 113.0 | 0.111.1 ENet 留守客机完整 stdout；含策略应用与确认；本机忽略 | 是 |
| enet-20261216/late-join-runtime111-057-late-1.client2.stderr | 2026-12-17 01:30 | 否 | 9.1 | 0.111.1 ENet 留守客机 stderr；第三方与引擎输出；本机忽略 | 否 |
| enet-20261216/late-join-runtime111-057-late-1.late.stdout | 2026-12-17 01:30 | 否 | 100.2 | 0.111.1 ENet 晚加入客机完整 stdout；含策略应用；本机忽略 | 是 |
| enet-20261216/late-join-runtime111-057-late-1.late.stderr | 2026-12-17 01:30 | 否 | 28.4 | 0.111.1 ENet 晚加入客机 stderr；第三方与引擎输出；本机忽略 | 否 |
| FilterAuditProbe/obj/FilterAuditProbe.csproj.nuget.dgspec.json | 2026-12-17 00:31 | 否 | 2.2 | NuGet 还原生成的依赖规格 JSON，可由还原自动重建 | 否 |
| FilterAuditProbe/obj/FilterAuditProbe.csproj.nuget.g.props | 2026-12-17 00:31 | 否 | 1.1 | NuGet 还原自动生成的 MSBuild 属性导入文件，可重建 | 否 |
| FilterAuditProbe/obj/FilterAuditProbe.csproj.nuget.g.targets | 2026-12-17 00:31 | 否 | 0.1 | NuGet 还原自动生成的 MSBuild 目标导入文件，可重建 | 否 |
| FilterAuditProbe/obj/project.assets.json | 2026-12-17 00:31 | 否 | 2.0 | NuGet 还原生成的资产清单，记录完整依赖图，可重建 | 否 |
| FilterAuditProbe/obj/project.nuget.cache | 2026-12-17 00:31 | 否 | 0.3 | NuGet 还原缓存标记，供增量还原快速判断，可重建 | 否 |
| FilterAuditProbe/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-17 00:31 | 否 | 0.2 | Release 构建自动生成的程序集特性源文件，可重建 | 否 |
| FilterAuditProbe/obj/Release/FilterAuditProbe.AssemblyInfo.cs | 2026-12-17 00:31 | 否 | 1.0 | 编译过程自动生成的程序集信息源文件，可重新生成 | 否 |
| FilterAuditProbe/obj/Release/FilterAuditProbe.AssemblyInfoInputs.cache | 2026-12-17 00:31 | 否 | 0.1 | MSBuild 增量缓存，记录程序集信息输入摘要，可重建 | 否 |
| FilterAuditProbe/obj/Release/FilterAuditProbe.assets.cache | 2026-12-17 00:31 | 否 | 0.1 | NuGet 资产缓存文件，供增量构建复用，可自动重建 | 否 |
| FilterAuditProbe/obj/Release/FilterAuditProbe.csproj.AssemblyReference.cache | 2026-12-17 00:31 | 否 | 19.5 | 程序集引用缓存，供 MSBuild 增量构建使用，可重建 | 否 |
| FilterAuditProbe/obj/Release/FilterAuditProbe.csproj.CoreCompileInputs.cache | 2026-12-17 00:31 | 否 | 0.1 | 核心编译输入缓存，MSBuild 增量判断用，可重建 | 否 |
| FilterAuditProbe/obj/Release/FilterAuditProbe.csproj.FileListAbsolute.txt | 2026-12-17 00:33 | 否 | 2.1 | MSBuild 绝对输出文件清单，供增量构建跟踪，可重建 | 否 |
| FilterAuditProbe/obj/Release/FilterAuditProbe.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-17 00:31 | 否 | 0.7 | 编译器自动生成的 EditorConfig，供分析器读取，可重建 | 否 |
| FilterAuditProbe/obj/Release/FilterAuditProbe.genruntimeconfig.cache | 2026-12-17 00:31 | 否 | 0.1 | 运行时配置生成缓存，MSBuild 增量构建用，可重建 | 否 |
| FilterAuditProbe/obj/Release/FilterAuditProbe.GlobalUsings.g.cs | 2026-12-17 00:31 | 否 | 0.3 | 自动生成的全局 using 源文件，编译器构建时重建 | 否 |
| FilterAuditProbe/obj/Release/FilterAuditProbe.sourcelink.json | 2026-12-17 00:31 | 否 | 0.2 | 自动生成的 SourceLink 映射，记录源文件路径，可重建 | 否 |
| FilterAuditProbe/obj/Release/ScenarioProbe.dll | 2026-12-17 00:33 | 否 | 18.0 | 0.5.7 修正轮询后的审计探针编译 DLL，哈希匹配 072-R，属 obj 产物 | 否 |
| FilterAuditProbe/obj/Release/ScenarioProbe.pdb | 2026-12-17 00:33 | 否 | 14.2 | 编译自动生成的调试符号文件，源码重建即可恢复 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.dgspec.json | 2026-12-16 22:28 | 否 | 2.3 | NuGet 还原生成的依赖规格 JSON，可由还原自动重建 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.g.props | 2026-12-16 22:28 | 否 | 1.1 | NuGet 还原自动生成的 MSBuild 属性导入文件，可重建 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.g.targets | 2026-12-16 22:28 | 否 | 0.1 | NuGet 还原自动生成的 MSBuild 目标导入文件，可重建 | 否 |
| MultiplayerStateProbe/obj/project.assets.json | 2026-12-16 22:28 | 否 | 2.1 | NuGet 还原生成的资产清单，记录完整依赖图，可重建 | 否 |
| MultiplayerStateProbe/obj/project.nuget.cache | 2026-12-16 22:28 | 否 | 0.3 | NuGet 还原缓存标记，供增量还原快速判断，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-16 22:28 | 否 | 0.2 | Release 构建自动生成的程序集特性源文件，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.AssemblyInfo.cs | 2026-12-17 01:22 | 否 | 1.0 | 编译过程自动生成的程序集信息源文件，可重新生成 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.AssemblyInfoInputs.cache | 2026-12-17 01:22 | 否 | 0.1 | MSBuild 增量缓存，记录程序集信息输入摘要，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.assets.cache | 2026-12-16 22:28 | 否 | 0.1 | NuGet 资产缓存文件，供增量构建复用，可自动重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.AssemblyReference.cache | 2026-12-17 01:22 | 否 | 19.5 | 程序集引用缓存，供 MSBuild 增量构建使用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.CoreCompileInputs.cache | 2026-12-17 01:25 | 否 | 0.1 | 核心编译输入缓存，MSBuild 增量判断用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.FileListAbsolute.txt | 2026-12-17 01:25 | 否 | 2.7 | MSBuild 绝对输出文件清单，供增量构建跟踪，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.dll | 2026-12-17 01:25 | 否 | 103.5 | 0.5.7 经 0.111 引用重建的探针编译 DLL，哈希匹配 073-R，属 obj 产物 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-16 22:28 | 否 | 0.7 | 编译器自动生成的 EditorConfig，供分析器读取，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.genruntimeconfig.cache | 2026-12-16 22:28 | 否 | 0.1 | 运行时配置生成缓存，MSBuild 增量构建用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.GlobalUsings.g.cs | 2026-12-16 22:28 | 否 | 0.3 | 自动生成的全局 using 源文件，编译器构建时重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.pdb | 2026-12-17 01:25 | 否 | 28.6 | 编译自动生成的调试符号文件，源码重建即可恢复 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.sourcelink.json | 2026-12-17 01:22 | 否 | 0.2 | 自动生成的 SourceLink 映射，记录源文件路径，可重建 | 否 |
| ScenarioProbe/obj/project.assets.json | 2026-12-16 22:28 | 否 | 2.0 | NuGet 还原生成的资产清单，记录完整依赖图，可重建 | 否 |
| ScenarioProbe/obj/project.nuget.cache | 2026-12-16 22:28 | 否 | 0.2 | NuGet 还原缓存标记，供增量还原快速判断，可重建 | 否 |
| ScenarioProbe/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-16 21:20 | 否 | 0.2 | Release 构建自动生成的程序集特性源文件，可重建 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.AssemblyInfo.cs | 2026-12-16 22:42 | 否 | 1.0 | 编译过程自动生成的程序集信息源文件，可重新生成 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.AssemblyInfoInputs.cache | 2026-12-16 22:42 | 否 | 0.1 | MSBuild 增量缓存，记录程序集信息输入摘要，可重建 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.assets.cache | 2026-12-16 22:28 | 否 | 0.1 | NuGet 资产缓存文件，供增量构建复用，可自动重建 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.csproj.AssemblyReference.cache | 2026-12-16 21:20 | 否 | 19.5 | 程序集引用缓存，供 MSBuild 增量构建使用，可重建 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.csproj.CoreCompileInputs.cache | 2026-12-16 21:20 | 否 | 0.1 | 核心编译输入缓存，MSBuild 增量判断用，可重建 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.csproj.FileListAbsolute.txt | 2026-12-16 22:42 | 否 | 4.0 | MSBuild 绝对输出文件清单，供增量构建跟踪，可重建 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.dll | 2026-12-16 22:42 | 否 | 12.0 | Release 构建自动生成的主程序集产物，可由源码重建 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-16 22:28 | 否 | 0.7 | 编译器自动生成的 EditorConfig，供分析器读取，可重建 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.genruntimeconfig.cache | 2026-12-16 22:28 | 否 | 0.1 | 运行时配置生成缓存，MSBuild 增量构建用，可重建 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.GlobalUsings.g.cs | 2026-12-16 21:20 | 否 | 0.3 | 自动生成的全局 using 源文件，编译器构建时重建 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.pdb | 2026-12-16 22:42 | 否 | 12.6 | 编译自动生成的调试符号文件，源码重建即可恢复 | 否 |
| ScenarioProbe/obj/Release/ScenarioProbe.sourcelink.json | 2026-12-16 22:42 | 否 | 0.2 | 自动生成的 SourceLink 映射，记录源文件路径，可重建 | 否 |
| ScenarioProbe/obj/ScenarioProbe.csproj.nuget.dgspec.json | 2026-12-16 22:28 | 否 | 2.2 | NuGet 还原生成的依赖规格 JSON，可由还原自动重建 | 否 |
| ScenarioProbe/obj/ScenarioProbe.csproj.nuget.g.props | 2026-12-16 21:20 | 否 | 1.1 | NuGet 还原自动生成的 MSBuild 属性导入文件，可重建 | 否 |
| ScenarioProbe/obj/ScenarioProbe.csproj.nuget.g.targets | 2026-12-16 21:20 | 否 | 0.1 | NuGet 还原自动生成的 MSBuild 目标导入文件，可重建 | 否 |
| cleanup-20261217/analysis/test-register.json | 2026-12-17 03:08 | 否 | 117.7 | TEST未登记218个文件的逐项用途、复用判定与依据 | 是 |

## 0.5.6
| 文件名 | 创建时间 | 是否清理 | 文件大小(KB) | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| enet-20261216/late-join-056-cross-late-join-1.client2.stderr | 2026-12-16 20:28 | 否 | 8.2 | 迭代 stderr；本机忽略，不入库 | 否 |
| enet-20261216/late-join-056-cross-late-join-1.client2.stdout | 2026-12-16 20:28 | 否 | 113.5 | 0.5.6 临时跨版本候选 ENet 完整 stdout；本机忽略 | 是 |
| enet-20261216/late-join-056-cross-late-join-1.host.stderr | 2026-12-16 20:28 | 否 | 8.2 | 迭代 stderr；本机忽略 | 否 |
| enet-20261216/late-join-056-cross-late-join-1.host.stdout | 2026-12-16 20:28 | 否 | 115 | 0.5.6 临时跨版本候选 ENet 完整 stdout；11 项通过 | 是 |
| enet-20261216/late-join-056-cross-late-join-1.late.stderr | 2026-12-16 20:28 | 否 | 28.2 | 迭代 stderr；本机忽略 | 否 |
| enet-20261216/late-join-056-cross-late-join-1.late.stdout | 2026-12-16 20:28 | 否 | 99.8 | 0.5.6 临时跨版本候选 ENet 完整 stdout；本机忽略 | 是 |
| enet-20261216/late-join-056-cross-late-join-1.summary.json | 2026-12-16 20:28 | 否 | 1.9 | 临时候选 ENet 摘要；0.111.1、candidate-115；PASS | 是 |
| enet-20261216/late-join-056-final-cross-late-join-1.client2.stderr | 2026-12-16 20:35 | 否 | 9 | 最终探针 stderr；本机忽略 | 否 |
| enet-20261216/late-join-056-final-cross-late-join-1.client2.stdout | 2026-12-16 20:35 | 否 | 112.4 | 最终跨版本候选 ENet 完整 stdout；本机忽略 | 是 |
| enet-20261216/late-join-056-final-cross-late-join-1.host.stderr | 2026-12-16 20:35 | 否 | 9.3 | 最终探针 stderr；本机忽略 | 否 |
| enet-20261216/late-join-056-final-cross-late-join-1.host.stdout | 2026-12-16 20:35 | 否 | 115.4 | 最终 ENet 完整 stdout；11 项条件全真 | 是 |
| enet-20261216/late-join-056-final-cross-late-join-1.late.stderr | 2026-12-16 20:35 | 否 | 29.5 | 最终探针 stderr；本机忽略 | 否 |
| enet-20261216/late-join-056-final-cross-late-join-1.late.stdout | 2026-12-16 20:35 | 否 | 102.5 | 最终 ENet 完整 stdout；本机忽略 | 是 |
| enet-20261216/late-join-056-final-cross-late-join-1.summary.json | 2026-12-16 20:35 | 否 | 1.9 | 最终 ENet 摘要；0.111.1、candidate-115、三进程退出码 0、11 项通过 | 是 |
| enet-20261216/run_late_join.py | 2026-12-16 20:16 | 否 | 20.5 | 0.5.6 ENet 驱动；按游戏版本选择引用构建并拒绝版本不匹配 | 是 |
| MultiplayerStateProbe/EnetScenario.cs | 2026-12-16 02:50 | 否 | 11.7 | 本地 ENet 场景源码；不进入产品 | 是 |
| MultiplayerStateProbe/mod_manifest.json | 2026-12-16 02:31 | 否 | 0.4 | 探针清单；不进入产品 | 是 |
| MultiplayerStateProbe/MultiplayerStateProbe.csproj | 2026-12-16 02:31 | 否 | 1.2 | 探针工程；不进入产品 | 是 |
| MultiplayerStateProbe/Probe.cs | 2026-12-16 02:48 | 否 | 2.1 | 探针入口；不进入产品 | 是 |
| MultiplayerStateProbe/RuntimeInvariantTests.cs | 2026-12-16 20:21 | 否 | 20.5 | F-05 至 F-08、F-12 与仅用于旧存档回归的隔离夹具 | 是 |
| MultiplayerStateProbe/StateTests.cs | 2026-12-16 20:22 | 否 | 61.6 | 30 个状态/接线/旧存档事件列表保留场景；真实 ActModel/RoomSet/RunState | 是 |
| state-20261216/run_state_probe.py | 2026-12-16 20:16 | 否 | 10.3 | 0.5.6 状态驱动；按游戏与构建版本选择输入 | 是 |
| state-20261216/state-056-111-probe-1.stderr | 2026-12-16 20:24 | 否 | 90.5 | 临时候选 stderr；本机忽略 | 否 |
| state-20261216/state-056-111-probe-1.stdout | 2026-12-16 20:24 | 否 | 307.3 | 临时 candidate-111 完整 stdout；30/185 通过 | 是 |
| state-20261216/state-056-111-probe-1.summary.json | 2026-12-16 20:24 | 否 | 1 | 临时 candidate-111、0.111.1；PASS | 是 |
| state-20261216/state-056-cross-probe-1.stderr | 2026-12-16 20:19 | 否 | 90.6 | 配置/夹具失败 stderr | 否 |
| state-20261216/state-056-cross-probe-1.stdout | 2026-12-16 20:19 | 否 | 305.6 | 跨版本候选首次探针 stdout；29/30，夹具找不到模组事件 | 是 |
| state-20261216/state-056-cross-probe-1.summary.json | 2026-12-16 20:19 | 否 | 1.2 | 夹具失败摘要；不计产品失败 | 是 |
| state-20261216/state-056-cross-probe-2.stderr | 2026-12-16 20:22 | 否 | 90.7 | 夹具失败 stderr；MutableModelException | 否 |
| state-20261216/state-056-cross-probe-2.stdout | 2026-12-16 20:22 | 否 | 307.1 | 跨版本候选第二轮 stdout；29/30，夹具重复克隆可变章节 | 是 |
| state-20261216/state-056-cross-probe-2.summary.json | 2026-12-16 20:22 | 否 | 1.2 | 夹具失败摘要；不计产品失败 | 是 |
| state-20261216/state-056-cross-probe-3.stderr | 2026-12-16 20:23 | 否 | 90.5 | 修正夹具后的临时候选 stderr | 否 |
| state-20261216/state-056-cross-probe-3.stdout | 2026-12-16 20:23 | 否 | 307.5 | 临时 candidate-115 完整 stdout；30/185 通过 | 是 |
| state-20261216/state-056-cross-probe-3.summary.json | 2026-12-16 20:23 | 否 | 1 | 临时跨版本候选第一轮通过摘要 | 是 |
| state-20261216/state-056-final-111-probe-1.stderr | 2026-12-16 20:32 | 否 | 97.8 | 最终 candidate-111 stderr；本机忽略 | 否 |
| state-20261216/state-056-final-111-probe-1.stdout | 2026-12-16 20:32 | 否 | 306.1 | 最终 candidate-111 完整 stdout；30/185 通过 | 是 |
| state-20261216/state-056-final-111-probe-1.summary.json | 2026-12-16 20:32 | 否 | 1 | 最终 0.111.1 引用构建探针摘要；PASS | 是 |
| state-20261216/state-056-final-cross-probe-1.stderr | 2026-12-16 20:31 | 否 | 97.8 | 最终跨版本候选 stderr；本机忽略 | 否 |
| state-20261216/state-056-final-cross-probe-1.stdout | 2026-12-16 20:31 | 否 | 318.3 | 最终 candidate-115 在 0.111.1 的完整 stdout；30/185 通过 | 是 |
| state-20261216/state-056-final-cross-probe-1.summary.json | 2026-12-16 20:31 | 否 | 1 | 最终跨版本候选探针摘要；PASS | 是 |
| enet-20261216/late-join-late-join-056-on115-1.client2.stderr | 2026-12-16 21:13 | 否 | 2.1 | 同轮 0.5.6 ENet 留守客机 stderr；仅引擎资源与退出警告，无独立论据 | 否 |
| enet-20261216/late-join-late-join-056-on115-1.client2.stdout | 2026-12-16 21:13 | 否 | 113.4 | 同轮 0.5.6 ENet 留守客机 stdout；延迟 9 秒后应用最终策略 | 是 |
| enet-20261216/late-join-late-join-056-on115-1.host.stderr | 2026-12-16 21:13 | 否 | 1.7 | 同轮 0.115.0 ENet 房主 stderr；仅引擎初始化与退出警告，未承载产品结论 | 否 |
| enet-20261216/late-join-late-join-056-on115-1.host.stdout | 2026-12-16 21:13 | 否 | 115.3 | 0.115.0 上 0.5.6 晚加入 ENet 房主 stdout；记录新 ACK 与最终握手完成 | 是 |
| enet-20261216/late-join-late-join-056-on115-1.late.stderr | 2026-12-16 21:13 | 否 | 1.3 | 同轮 0.5.6 ENet 晚加入客机 stderr；仅引擎初始化与退出警告，未承载结论 | 否 |
| enet-20261216/late-join-late-join-056-on115-1.late.stdout | 2026-12-16 21:13 | 否 | 99.3 | 同轮 0.5.6 ENet 晚加入客机 stdout；通过加入门后应用最终策略 | 是 |
| enet-20261216/loss-logs/loss-056-fix-1.host.stderr | 2026-12-16 21:50 | 否 | 4.6 | 同轮房主 stderr；记录探针场景 ObjectDisposedException 失败堆栈 | 否 |
| enet-20261216/loss-logs/loss-056-fix-1.host.stdout | 2026-12-16 21:50 | 否 | 90.6 | 丢包迭代第 1 轮房主 stdout；仅加载到主菜单，未进入测试场景 | 否 |
| enet-20261216/loss-logs/loss-056-fix-2.client1.stderr | 2026-12-16 21:55 | 否 | 1.6 | 丢包迭代第 2 轮客机 stderr；仅引擎资源与退出警告，未承载结论 | 否 |
| enet-20261216/loss-logs/loss-056-fix-2.client1.stdout | 2026-12-16 21:55 | 否 | 91.1 | 丢包迭代第2轮客机 stdout；就绪后 UnknownNetworkError 断线，未应用策略 | 否 |
| enet-20261216/loss-logs/loss-056-fix-2.host.stderr | 2026-12-16 21:55 | 否 | 1.3 | 丢包迭代第 2 轮房主 stderr；仅引擎资源与退出警告，未承载结论 | 否 |
| enet-20261216/loss-logs/loss-056-fix-2.host.stdout | 2026-12-16 21:55 | 否 | 91.6 | 丢包迭代第 2 轮房主 stdout；客机就绪后因丢包 Timeout 断开，未见策略握手 | 否 |
| enet-20261216/loss-logs/loss-056-fix-3.client1.stderr | 2026-12-16 22:00 | 否 | 1.5 | 丢包迭代第 3 轮客机 stderr；仅引擎资源与退出警告，未承载结论 | 否 |
| enet-20261216/loss-logs/loss-056-fix-3.client1.stdout | 2026-12-16 22:00 | 否 | 91.1 | 丢包迭代第3轮客机 stdout；就绪后 UnknownNetworkError 断开，未应用策略 | 否 |
| enet-20261216/loss-logs/loss-056-fix-3.host.stderr | 2026-12-16 22:00 | 否 | 1.4 | 丢包迭代第 3 轮房主 stderr；仅引擎资源与退出警告，失败过程见 stdout | 否 |
| enet-20261216/loss-logs/loss-056-fix-3.host.stdout | 2026-12-16 22:00 | 否 | 98.7 | 丢包迭代第 3 轮房主 stdout；开局策略超时、Abort 未确认后断开客机，并报清理超时 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-1.client2.stderr | 2026-12-16 22:08 | 否 | 3.4 | 重连第 1 轮留守客机 stderr；含 PlayerLeftMessage 清理异常与引擎退出警告 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-1.client2.stdout | 2026-12-16 22:08 | 否 | 101.0 | 重连第 1 轮留守客机 stdout；应用开局策略后观察到原客机 1002 离线并退出 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-1.host.stderr | 2026-12-16 22:07 | 否 | 11.6 | 重连第 1 轮房主 stderr；保留引擎退出警告与堆栈噪声，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-1.host.stdout | 2026-12-16 22:08 | 否 | 106.6 | 重连第 1 轮房主 stdout；三玩家开局握手后原客机 1002 超时离场，未见重连握手 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-1.late.stderr | 2026-12-16 22:04 | 否 | 0.6 | 重连第 1 轮原客机 stderr；仅引擎初始化与退出资源警告，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-1.late.stdout | 2026-12-16 22:06 | 否 | 99.7 | 重连第 1 轮原客机 stdout；被强制终止前已应用开局策略，仅记录到战斗同步输出 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-1.rejoiner.stderr | 2026-12-16 22:08 | 否 | 2.7 | 重连第1轮新进程 stderr；Task 转换异常及 RunInProgress 重连失败 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-1.rejoiner.stdout | 2026-12-16 22:08 | 否 | 91.1 | 重连第 1 轮新进程 stdout；按普通入局流程连接，因 RunInProgress 断开而失败 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-2.client2.stderr | 2026-12-16 22:15 | 否 | 1.3 | 重连第 2 轮留守客机 stderr；仅引擎资源与退出警告，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-2.client2.stdout | 2026-12-16 22:15 | 否 | 104.2 | 重连第 2 轮留守客机 stdout；完成开局策略应用并保持运行，本轮未见重连成功确认 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-2.host.stderr | 2026-12-16 22:15 | 否 | 1.5 | 重连第 2 轮房主 stderr；仅引擎资源与退出警告，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-2.host.stdout | 2026-12-16 22:15 | 否 | 110.5 | 重连第2轮房主 stdout；重发重连策略后客机 InternalError 离线，握手超时 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-2.late.stderr | 2026-12-16 22:11 | 否 | 0.1 | 重连第 2 轮原客机 stderr；仅引擎初始化与退出输出，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-2.late.stdout | 2026-12-16 22:13 | 否 | 104.4 | 重连第 2 轮原客机 stdout；被强制终止前记录到开局策略应用和后续同步输出 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-2.rejoiner.stderr | 2026-12-16 22:15 | 否 | 3.3 | 重连第2轮新进程 stderr；Task 异常及 InternalError 重连失败堆栈 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-2.rejoiner.stdout | 2026-12-16 22:15 | 否 | 90.9 | 重连第 2 轮新进程 stdout；发出重连请求后因 InternalError 被断开，仍未成功 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-3.client2.stderr | 2026-12-16 22:22 | 否 | 1.5 | 重连第 3 轮留守客机 stderr；仅引擎资源与退出警告，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-3.client2.stdout | 2026-12-16 22:22 | 否 | 104.5 | 重连第 3 轮留守客机 stdout；正常完成开局策略应用，未见重连成功结果 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-3.host.stderr | 2026-12-16 22:22 | 否 | 1.5 | 重连第 3 轮房主 stderr；仅引擎资源与退出警告，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-3.host.stdout | 2026-12-16 22:22 | 否 | 108.8 | 重连第 3 轮房主 stdout；开局握手后原客机 1002 超时离场，未进入重连策略阶段 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-3.late.stderr | 2026-12-16 22:18 | 否 | 0.1 | 重连第 3 轮原客机 stderr；仅引擎初始化与退出输出，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-3.late.stdout | 2026-12-16 22:20 | 否 | 104.0 | 重连第 3 轮原客机 stdout；被强制终止前记录开局策略应用与后续同步输出 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-3.rejoiner.stderr | 2026-12-16 22:22 | 否 | 4.1 | 重连第3轮新进程 stderr；反射调用异常，因未连接时读取 HostNetId 失败 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-3.rejoiner.stdout | 2026-12-16 22:22 | 否 | 90.0 | 重连第 3 轮新进程 stdout；到重连门控后未见入局请求，提前以 quit-file 结束 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-4.client2.stderr | 2026-12-16 22:25 | 否 | 1.7 | 重连第 4 轮留守客机 stderr；仅引擎资源与退出警告，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-4.client2.stdout | 2026-12-16 22:25 | 否 | 104.4 | 重连第4轮留守客机 stdout；记录玩家1002的 PlayerRejoinedMessage | 否 |
| enet-20261216/rejoin-logs/rejoin-057-4.host.stderr | 2026-12-16 22:25 | 否 | 1.5 | 重连第 4 轮房主 stderr；仅引擎初始化与退出资源警告，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-4.host.stdout | 2026-12-16 22:25 | 否 | 110.9 | 重连第 4 轮房主 stdout；收到重连请求后重发策略并完成 kind=rejoin 握手 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-4.late.stderr | 2026-12-16 22:23 | 否 | 0.2 | 重连第 4 轮原客机 stderr；仅引擎初始化与退出输出，未承载结论 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-4.late.stdout | 2026-12-16 22:25 | 否 | 104.0 | 重连第 4 轮原客机 stdout；被强杀前记录开局策略应用和战斗同步输出，无重连确认 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-4.rejoiner.stderr | 2026-12-16 22:25 | 否 | 2.3 | 重连第 4 轮新进程 stderr；含 Task 转 Variant 异常日志与引擎退出警告 | 否 |
| enet-20261216/rejoin-logs/rejoin-057-4.rejoiner.stdout | 2026-12-16 22:25 | 否 | 93.1 | 重连第 4 轮新进程 stdout；暂存策略在房主确认后应用，收到 Running 响应并重连成功 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.dgspec.json | 2026-12-16 20:18 | 否 | 2.3 | NuGet 还原生成的依赖规格 JSON，可由还原自动重建 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.g.props | 2026-12-16 20:18 | 否 | 1.1 | NuGet 还原自动生成的 MSBuild 属性导入文件，可重建 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.g.targets | 2026-12-16 20:18 | 否 | 0.1 | NuGet 还原自动生成的 MSBuild 目标导入文件，可重建 | 否 |
| MultiplayerStateProbe/obj/project.assets.json | 2026-12-16 20:18 | 否 | 2.1 | NuGet 还原生成的资产清单，记录完整依赖图，可重建 | 否 |
| MultiplayerStateProbe/obj/project.nuget.cache | 2026-12-16 20:18 | 否 | 0.3 | NuGet 还原缓存标记，供增量还原快速判断，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-16 20:18 | 否 | 0.2 | Release 构建自动生成的程序集特性源文件，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.AssemblyInfo.cs | 2026-12-16 21:08 | 否 | 1.0 | 编译过程自动生成的程序集信息源文件，可重新生成 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.AssemblyInfoInputs.cache | 2026-12-16 21:08 | 否 | 0.1 | MSBuild 增量缓存，记录程序集信息输入摘要，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.assets.cache | 2026-12-16 20:18 | 否 | 0.1 | NuGet 资产缓存文件，供增量构建复用，可自动重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.AssemblyReference.cache | 2026-12-16 21:08 | 否 | 19.5 | 程序集引用缓存，供 MSBuild 增量构建使用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.CoreCompileInputs.cache | 2026-12-16 21:08 | 否 | 0.1 | 核心编译输入缓存，MSBuild 增量判断用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.FileListAbsolute.txt | 2026-12-16 21:39 | 否 | 2.6 | MSBuild 绝对输出文件清单，供增量构建跟踪，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.dll | 2026-12-16 22:22 | 否 | 105.5 | Release 构建自动生成的主程序集产物，可由源码重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-16 20:18 | 否 | 0.7 | 编译器自动生成的 EditorConfig，供分析器读取，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.genruntimeconfig.cache | 2026-12-16 20:18 | 否 | 0.1 | 运行时配置生成缓存，MSBuild 增量构建用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.GlobalUsings.g.cs | 2026-12-16 20:18 | 否 | 0.3 | 自动生成的全局 using 源文件，编译器构建时重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.pdb | 2026-12-16 22:22 | 否 | 29.0 | 编译自动生成的调试符号文件，源码重建即可恢复 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.sourcelink.json | 2026-12-16 21:08 | 否 | 0.2 | 自动生成的 SourceLink 映射，记录源文件路径，可重建 | 否 |
| state-20261216/state-state-056-on115-1.stderr | 2026-12-16 21:07 | 否 | 82.1 | 状态探针首轮 stderr；旧探针缺 RunState.CreateForTest 方法导致夹具失败 | 是 |
| state-20261216/state-state-056-on115-1.stdout | 2026-12-16 21:07 | 否 | 338.3 | 0.115.0 状态探针首轮 stdout；29 项通过、1 项失败，退出码 1，属夹具失败 | 是 |
| state-20261216/state-state-056-on115-2.stderr | 2026-12-16 21:09 | 否 | 69.3 | 同轮通过运行的 stderr；保留引擎退出警告与资源泄漏噪声，未被报告引用 | 否 |
| state-20261216/state-state-056-on115-2.stdout | 2026-12-16 21:09 | 否 | 339.7 | 0.115.0 重建探针后的状态 stdout；30 场景、185 断言全过、退出码 0 | 是 |
| state-20261216/state-state-057-quickfix-1.stderr | 2026-12-16 21:40 | 否 | 69.3 | 0.5.7 修复中间状态轮的 stderr；仅引擎资源与退出警告噪声，未被报告引用 | 否 |
| state-20261216/state-state-057-quickfix-1.stdout | 2026-12-16 21:40 | 否 | 339.7 | 0.5.7 修复过程的中间状态 stdout；30 场景、185 断言通过，退出码 0，早于最终提交 | 否 |
| state-20261216/state-state-057-quickfix-2.stderr | 2026-12-16 21:42 | 否 | 69.3 | 0.5.7 修复中间状态轮的 stderr；仅引擎资源与退出警告噪声，未被报告引用 | 否 |
| state-20261216/state-state-057-quickfix-2.stdout | 2026-12-16 21:42 | 否 | 343.3 | 0.5.7 修复过程的中间状态 stdout；33 场景、202 断言通过，退出码 0，早于最终提交 | 否 |

## 0.5.5
| 文件名 | 创建时间 | 是否清理 | 文件大小(KB) | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| enet-20261216/late-join-111-late-join-1.client2.stderr | 2026-12-16 20:06 | 否 | 8.1 | 0.111.1 首轮 ENet stderr；本机忽略 | 否 |
| enet-20261216/late-join-111-late-join-1.client2.stdout | 2026-12-16 20:06 | 否 | 112.2 | 0.111.1 首轮 ENet stdout；本机忽略 | 是 |
| enet-20261216/late-join-111-late-join-1.host.stderr | 2026-12-16 20:06 | 否 | 11.7 | 0.111.1 首轮 ENet stderr；本机忽略 | 否 |
| enet-20261216/late-join-111-late-join-1.host.stdout | 2026-12-16 20:06 | 否 | 115 | 0.111.1 首轮 ENet host stdout；11 项通过 | 是 |
| enet-20261216/late-join-111-late-join-1.late.stderr | 2026-12-16 20:06 | 否 | 28.5 | 0.111.1 首轮 ENet stderr；本机忽略 | 否 |
| enet-20261216/late-join-111-late-join-1.late.stdout | 2026-12-16 20:06 | 否 | 102.3 | 0.111.1 首轮 ENet stdout；本机忽略 | 是 |
| enet-20261216/late-join-111-late-join-1.summary.json | 2026-12-16 20:06 | 否 | 1.9 | 0.5.5 candidate-111 在 0.111.1 ENet；PASS | 是 |
| state-20261216/state-111-cross-probe-1.stderr | 2026-12-16 20:08 | 否 | 90.7 | 0.5.5 candidate-115 在 0.111.1 的失败 stderr；MissingMethodException | 是 |
| state-20261216/state-111-cross-probe-1.stdout | 2026-12-16 20:08 | 否 | 306.5 | 0.5.5 candidate-115 在 0.111.1 的 stdout；28/29 | 是 |
| state-20261216/state-111-cross-probe-1.summary.json | 2026-12-16 20:08 | 否 | 1.3 | 真实兼容回归失败摘要；超时断开缺四参数方法 | 是 |
| state-20261216/state-111-probe-1.stderr | 2026-12-16 20:03 | 否 | 103.4 | 0.111.1 首轮探针 stderr；本机忽略 | 否 |
| state-20261216/state-111-probe-1.stdout | 2026-12-16 20:03 | 否 | 305.7 | 0.111.1 首轮探针 stdout；candidate-111 29/178 通过 | 是 |
| state-20261216/state-111-probe-1.summary.json | 2026-12-16 20:03 | 否 | 1 | 0.5.5 candidate-111 在 0.111.1；PASS | 是 |
| enet-20261216/late-join-final-late-join-1.client2.stderr | 2026-12-16 08:05 | 否 | 1.5 | 该轮 stderr；含第三方与引擎退出输出；本机忽略，不入库 | 否 |
| enet-20261216/late-join-final-late-join-1.client2.stdout | 2026-12-16 08:05 | 否 | 111.4 | 该轮完整 stdout；本机忽略，不入库 | 是 |
| enet-20261216/late-join-final-late-join-1.host.stderr | 2026-12-16 08:05 | 否 | 1.4 | 该轮 stderr；含第三方与引擎退出输出；本机忽略，不入库 | 否 |
| enet-20261216/late-join-final-late-join-1.host.stdout | 2026-12-16 08:05 | 否 | 113.4 | 该轮完整 stdout；本机忽略，不入库 | 是 |
| enet-20261216/late-join-final-late-join-1.late.stderr | 2026-12-16 08:05 | 否 | 1.3 | 该轮 stderr；含第三方与引擎退出输出；本机忽略，不入库 | 否 |
| enet-20261216/late-join-final-late-join-1.late.stdout | 2026-12-16 08:05 | 否 | 97.8 | 该轮完整 stdout；本机忽略，不入库 | 是 |
| enet-20261216/late-join-final-late-join-1.summary.json | 2026-12-16 08:05 | 否 | 1.8 | 最终验证摘要；late-join-final-late-join-1 | 是 |
| enet-20261216/late-join-late-join-1.client2.stderr | 2026-12-16 07:06 | 否 | 1.9 | 该轮 stderr；含第三方与引擎退出输出；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-1.client2.stdout | 2026-12-16 07:06 | 否 | 112.9 | 该轮完整 stdout；本机忽略，不入库 | 是 |
| enet-20261216/late-join-late-join-1.host.stderr | 2026-12-16 07:06 | 否 | 1.6 | 该轮 stderr；含第三方与引擎退出输出；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-1.host.stdout | 2026-12-16 07:06 | 否 | 114.5 | 该轮完整 stdout；本机忽略，不入库 | 是 |
| enet-20261216/late-join-late-join-1.late.stderr | 2026-12-16 07:06 | 否 | 1.3 | 该轮 stderr；含第三方与引擎退出输出；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-1.late.stdout | 2026-12-16 07:06 | 否 | 98.7 | 该轮完整 stdout；本机忽略，不入库 | 是 |
| enet-20261216/late-join-late-join-1.summary.json | 2026-12-16 07:06 | 否 | 1.7 | 迭代证据摘要；late-join-late-join-1 | 是 |
| enet-20261216/late-join-late-join-2.client2.stderr | 2026-12-16 07:16 | 否 | 1.5 | 该轮 stderr；含第三方与引擎退出输出；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-2.client2.stdout | 2026-12-16 07:16 | 否 | 112.8 | 该轮完整 stdout；本机忽略，不入库 | 是 |
| enet-20261216/late-join-late-join-2.host.stderr | 2026-12-16 07:16 | 否 | 1.7 | 该轮 stderr；含第三方与引擎退出输出；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-2.host.stdout | 2026-12-16 07:16 | 否 | 114.6 | 该轮完整 stdout；本机忽略，不入库 | 是 |
| enet-20261216/late-join-late-join-2.late.stderr | 2026-12-16 07:16 | 否 | 1.5 | 该轮 stderr；含第三方与引擎退出输出；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-2.late.stdout | 2026-12-16 07:16 | 否 | 98.8 | 该轮完整 stdout；本机忽略，不入库 | 是 |
| enet-20261216/late-join-late-join-2.summary.json | 2026-12-16 07:16 | 否 | 1.8 | 迭代证据摘要；late-join-late-join-2 | 是 |
| enet-20261216/run_late_join.py | 2026-12-16 20:16 | 否 | 20.5 | 本地 ENet 晚加入驱动；按游戏版本选择引用构建，拒绝版本不匹配 | 是 |
| MultiplayerStateProbe/EnetScenario.cs | 2026-12-16 02:50 | 否 | 11.7 | 状态探针的本地 ENet 场景源码；不进入产品 | 是 |
| MultiplayerStateProbe/mod_manifest.json | 2026-12-16 02:31 | 否 | 0.4 | 探针清单；仅本机测试 | 是 |
| MultiplayerStateProbe/MultiplayerStateProbe.csproj | 2026-12-16 02:31 | 否 | 1.2 | 探针工程；仅测试构建 | 是 |
| MultiplayerStateProbe/Probe.cs | 2026-12-16 02:48 | 否 | 2.1 | 状态探针入口；不进入产品 | 是 |
| MultiplayerStateProbe/RuntimeInvariantTests.cs | 2026-12-16 05:26 | 否 | 20 | F-05 至 F-08 与 F-12 的并发/故障夹具源码 | 是 |
| MultiplayerStateProbe/StateTests.cs | 2026-12-16 07:46 | 否 | 57.9 | 29 个状态/接线/并发场景的真实类型与反射回归；含真实 Harmony 结果观察 | 是 |
| state-20261216/run_state_probe.py | 2026-12-16 20:16 | 否 | 10.3 | 状态探针无头驱动；按游戏版本选择引用构建，拒绝版本不匹配 | 是 |
| state-20261216/state-final-probe-1.stderr | 2026-12-16 08:00 | 否 | 82.6 | 最终探针 stderr；含引擎退出输出；本机忽略，不入库 | 否 |
| state-20261216/state-final-probe-1.stdout | 2026-12-16 08:00 | 否 | 341 | 最终探针完整 stdout；本机忽略，不入库 | 是 |
| state-20261216/state-final-probe-1.summary.json | 2026-12-16 08:00 | 否 | 1 | 最终验证摘要；29 场景、178 断言、0 失败、退出码 0 | 是 |
| state-20261216/state-probe-1.stderr | 2026-12-16 06:58 | 否 | 84.2 | 首轮 stderr；讨论夹具默认 schema 的失败 | 否 |
| state-20261216/state-probe-1.stdout | 2026-12-16 06:58 | 否 | 326.5 | 首轮完整 stdout；13/24 通过，夹具未对齐 schema 2；本机忽略 | 是 |
| state-20261216/state-probe-1.summary.json | 2026-12-16 06:58 | 否 | 2.6 | 首轮失败摘要；探针夹具默认 schema 1 | 是 |
| state-20261216/state-probe-2.stderr | 2026-12-16 07:00 | 否 | 82.9 | 第二轮 stderr；两个夹具错误失败 | 否 |
| state-20261216/state-probe-2.stdout | 2026-12-16 07:00 | 否 | 329.4 | 第二轮完整 stdout；22/24 通过；本机忽略 | 是 |
| state-20261216/state-probe-2.summary.json | 2026-12-16 07:00 | 否 | 1.3 | 第二轮失败摘要；夹具清掉房主会话绑定 | 是 |
| state-20261216/state-probe-3.stderr | 2026-12-16 07:02 | 否 | 82.6 | 第三轮 stderr；引擎退出输出 | 否 |
| state-20261216/state-probe-3.stdout | 2026-12-16 07:02 | 否 | 331.9 | 第三轮完整 stdout；24/24 通过；本机忽略 | 是 |
| state-20261216/state-probe-3.summary.json | 2026-12-16 07:02 | 否 | 0.9 | 版本提升前逻辑候选的 24/0 摘要 | 是 |
| state-20261216/state-probe-4.stderr | 2026-12-16 07:11 | 否 | 82.6 | 第四轮 stderr；引擎退出输出 | 否 |
| state-20261216/state-probe-4.stdout | 2026-12-16 07:11 | 否 | 332.1 | 第四轮完整 stdout；24/24；本机忽略 | 是 |
| state-20261216/state-probe-4.summary.json | 2026-12-16 07:11 | 否 | 1 | 提升版本 0.5.5 后的 24/0 摘要 | 是 |
| state-20261216/state-probe-5.stderr | 2026-12-16 07:45 | 否 | 84.9 | 第五轮 stderr；改角色真实接线失败 | 否 |
| state-20261216/state-probe-5.stdout | 2026-12-16 07:45 | 否 | 338 | 第五轮完整 stdout；28/29；暴露原版重试目标错误；本机忽略 | 是 |
| state-20261216/state-probe-5.summary.json | 2026-12-16 07:45 | 否 | 1.1 | 28/29 失败摘要；真实 ChangeCharacter 后置未重启 | 是 |
| state-20261216/state-probe-6.stderr | 2026-12-16 07:50 | 否 | 84.9 | 第六轮 stderr；含 TargetParameterCountException | 是 |
| state-20261216/state-probe-6.stdout | 2026-12-16 07:50 | 否 | 337.3 | 第六轮完整 stdout；28/29，进程超时；本机忽略 | 是 |
| state-20261216/state-probe-6.summary.json | 2026-12-16 07:50 | 否 | 1.1 | 28/29 失败且超时摘要；不计为产品通过 | 是 |
| state-20261216/state-probe-7.stderr | 2026-12-16 07:55 | 否 | 82.6 | 第七轮 stderr；引擎退出输出 | 否 |
| state-20261216/state-probe-7.stdout | 2026-12-16 07:55 | 否 | 340 | 第七轮完整 stdout；修正后 29/29；本机忽略 | 是 |
| state-20261216/state-probe-7.summary.json | 2026-12-16 07:55 | 否 | 1 | 29/0、178 断言摘要；独立审阅后修正候选 | 是 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.dgspec.json | 2026-12-16 06:56 | 否 | 2.3 | NuGet 还原生成的依赖规格 JSON，可由还原自动重建 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.g.props | 2026-12-16 06:56 | 否 | 1.1 | NuGet 还原自动生成的 MSBuild 属性导入文件，可重建 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.g.targets | 2026-12-16 06:56 | 否 | 0.1 | NuGet 还原自动生成的 MSBuild 目标导入文件，可重建 | 否 |
| MultiplayerStateProbe/obj/project.assets.json | 2026-12-16 06:56 | 否 | 2.1 | NuGet 还原生成的资产清单，记录完整依赖图，可重建 | 否 |
| MultiplayerStateProbe/obj/project.nuget.cache | 2026-12-16 06:56 | 否 | 0.3 | NuGet 还原缓存标记，供增量还原快速判断，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-16 06:56 | 否 | 0.2 | Release 构建自动生成的程序集特性源文件，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.AssemblyInfo.cs | 2026-12-16 20:00 | 否 | 1.0 | 编译过程自动生成的程序集信息源文件，可重新生成 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.AssemblyInfoInputs.cache | 2026-12-16 20:00 | 否 | 0.1 | MSBuild 增量缓存，记录程序集信息输入摘要，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.assets.cache | 2026-12-16 06:56 | 否 | 0.1 | NuGet 资产缓存文件，供增量构建复用，可自动重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.AssemblyReference.cache | 2026-12-16 20:00 | 否 | 8.3 | 程序集引用缓存，供 MSBuild 增量构建使用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.CoreCompileInputs.cache | 2026-12-16 20:00 | 否 | 0.1 | 核心编译输入缓存，MSBuild 增量判断用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.FileListAbsolute.txt | 2026-12-16 20:00 | 否 | 3.1 | MSBuild 绝对输出文件清单，供增量构建跟踪，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.dll | 2026-12-16 20:00 | 否 | 89.5 | Release 构建自动生成的主程序集产物，可由源码重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-16 06:56 | 否 | 0.7 | 编译器自动生成的 EditorConfig，供分析器读取，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.genruntimeconfig.cache | 2026-12-16 06:56 | 否 | 0.1 | 运行时配置生成缓存，MSBuild 增量构建用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.GlobalUsings.g.cs | 2026-12-16 06:56 | 否 | 0.3 | 自动生成的全局 using 源文件，编译器构建时重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.pdb | 2026-12-16 20:00 | 否 | 26.5 | 编译自动生成的调试符号文件，源码重建即可恢复 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.sourcelink.json | 2026-12-16 20:00 | 否 | 0.2 | 自动生成的 SourceLink 映射，记录源文件路径，可重建 | 否 |

## 0.5.4
| 文件名 | 创建时间 | 是否清理 | 文件大小(KB) | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| MultiplayerStateProbe/MultiplayerStateProbe.csproj | 2026-12-16 02:31 | 否 | 1.2 | 持久状态探针工程；仅测试构建，引用游戏程序集与 Harmony，不进入产品 | 是 |
| MultiplayerStateProbe/mod_manifest.json | 2026-12-16 02:31 | 否 | 0.4 | 状态探针清单；仅本机测试，不随产品分发 | 是 |
| MultiplayerStateProbe/StateTests.cs | 2026-12-16 02:35 | 否 | 25.6 | 15 个确定性状态/并发场景的分发与反射断言；含 R-01、F-05 至 F-08；使用真实游戏类型 | 是 |
| MultiplayerStateProbe/RuntimeInvariantTests.cs | 2026-12-16 04:27 | 否 | 17.5 | 6 个新增场景的 Harmony 夹具：设置缓存、覆盖层冻结/发布、卡池源快照与故障回退夹具；不进入产品 | 是 |
| MultiplayerStateProbe/Probe.cs | 2026-12-16 02:48 | 否 | 2.1 | 状态探针入口；等待候选程序集后运行状态场景并正常退出 | 是 |
| MultiplayerStateProbe/EnetScenario.cs | 2026-12-16 02:50 | 否 | 11.7 | 本地 ENet 三进程场景驱动；含加入门、ACK 延迟测试前缀与退出文件 | 是 |
| state-20261216/run_state_probe.py | 2026-12-16 02:44 | 否 | 8.4 | 状态探针无头驱动；隔离 APPDATA、测试别名部署、原安装哈希校验、移出临时模组与摘要 | 是 |
| state-20261216/state-state-1.summary.json | 2026-12-16 02:43 | 否 | 0.7 | 首轮状态驱动失败摘要；测试别名文件名不符，候选未加载，0 断言，不计产品结果 | 是 |
| state-20261216/state-state-1.stdout | 2026-12-16 02:40 | 否 | 448.8 | 首轮完整 stdout；显示别名未加载与探针未运行；本机忽略，不入库 | 是 |
| state-20261216/state-state-1.stderr | 2026-12-16 02:40 | 是 | 79.1 | 首轮完整 stderr；本机忽略，不入库 | 否 |
| state-20261216/state-state-2.summary.json | 2026-12-16 02:45 | 否 | 0.8 | 较前候选状态探针 PASS 摘要；9/0、61 断言 | 是 |
| state-20261216/state-state-2.stdout | 2026-12-16 02:45 | 是 | 310.2 | 较前候选完整 stdout；本机忽略，不入库 | 否 |
| state-20261216/state-state-2.stderr | 2026-12-16 02:45 | 是 | 78.7 | 较前候选完整 stderr；本机忽略，不入库 | 否 |
| state-20261216/state-state-3.summary.json | 2026-12-16 02:53 | 否 | 0.8 | 较前候选状态探针 PASS 摘要；9/0、61 断言 | 是 |
| state-20261216/state-state-3.stdout | 2026-12-16 02:52 | 是 | 310.7 | 较前候选完整 stdout；本机忽略，不入库 | 否 |
| state-20261216/state-state-3.stderr | 2026-12-16 02:52 | 是 | 78.7 | 较前候选完整 stderr；本机忽略，不入库 | 否 |
| state-20261216/state-state-4.summary.json | 2026-12-16 03:02 | 否 | 0.8 | 最终候选状态探针 PASS 摘要；9/0、61 断言、48.432 秒 | 是 |
| state-20261216/state-state-4.stdout | 2026-12-16 03:02 | 否 | 310.7 | 最终候选完整 stdout；本机忽略，不入库 | 是 |
| state-20261216/state-state-4.stderr | 2026-12-16 03:02 | 是 | 78.7 | 最终候选完整 stderr；本机忽略，不入库 | 否 |
| enet-20261216/run_late_join.py | 2026-12-16 02:56 | 否 | 18.7 | 本地 ENet 晚加入驱动；预加载晚加入进程、加入门、9 秒 ACK 延迟、三进程退出与摘要 | 是 |
| enet-20261216/late-join-late-join-1.late.stdout | 2026-12-16 02:53 | 是 | 0 | 首次 ENet 驱动失败 stdout；文本/字节流错误，未进入场景；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-1.late.stderr | 2026-12-16 02:53 | 是 | 0.1 | 首次 ENet 驱动失败 stderr；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-2.summary.json | 2026-12-16 02:59 | 否 | 1.7 | 较前候选 ENet 晚加入 PASS 摘要；三进程退出码 0 | 是 |
| enet-20261216/late-join-late-join-2.host.stdout | 2026-12-16 02:59 | 是 | 104.3 | 较前候选 ENet host 完整 stdout；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-2.host.stderr | 2026-12-16 02:59 | 是 | 1.3 | 较前候选 ENet host stderr；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-2.client2.stdout | 2026-12-16 02:59 | 是 | 100.8 | 较前候选 ENet 1001 完整 stdout；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-2.client2.stderr | 2026-12-16 02:59 | 是 | 1.3 | 较前候选 ENet 1001 stderr；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-2.late.stdout | 2026-12-16 02:59 | 是 | 98.7 | 较前候选 ENet 1002 完整 stdout；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-2.late.stderr | 2026-12-16 02:59 | 是 | 1.4 | 较前候选 ENet 1002 stderr；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-3.summary.json | 2026-12-16 03:06 | 否 | 1.7 | 最终候选 ENet 晚加入 PASS 摘要；旧 ACK 忽略、三进程退出码 0 | 是 |
| enet-20261216/late-join-late-join-3.host.stdout | 2026-12-16 03:06 | 否 | 103.9 | 最终候选 ENet host 完整 stdout；含等待、失效、旧 ACK 忽略、新 ACK、完成；本机忽略，不入库 | 是 |
| enet-20261216/late-join-late-join-3.host.stderr | 2026-12-16 03:06 | 是 | 1.6 | 最终候选 ENet host stderr；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-3.client2.stdout | 2026-12-16 03:06 | 否 | 100.7 | 最终候选 ENet 1001 完整 stdout；含 ACK 延迟、旧策略应用、旧 Abort、新策略应用；本机忽略，不入库 | 是 |
| enet-20261216/late-join-late-join-3.client2.stderr | 2026-12-16 03:06 | 是 | 1.4 | 最终候选 ENet 1001 stderr；本机忽略，不入库 | 否 |
| enet-20261216/late-join-late-join-3.late.stdout | 2026-12-16 03:06 | 否 | 98.8 | 最终候选 ENet 1002 完整 stdout；含加入门等待、加入与最终策略应用；本机忽略，不入库 | 是 |
| enet-20261216/late-join-late-join-3.late.stderr | 2026-12-16 03:06 | 是 | 1.4 | 最终候选 ENet 1002 stderr；本机忽略，不入库 | 否 |
| followup-20261216/run_followup_probe.py | 2026-12-16 04:23 | 否 | 8.6 | R-01/F-05 至 F-08 探针驱动；隔离 APPDATA、候选别名部署、15 场景摘要、安装哈希核对与移出测试模组 | 是 |
| followup-20261216/run_late_join_followup.py | 2026-12-16 04:37 | 否 | 18.9 | 新候选 ENet 晚加入驱动；接受 ACK 序号/schema 拒绝日志；预加载晚加入进程与 9 秒 ACK 延迟 | 是 |
| followup-20261216/followup-probe-1.summary.json | 2026-12-16 04:25 | 否 | 1.3 | 夹具失败摘要；12/15 PASS；F05 恢复顺序与 F07/F08 未提前安装补丁，不计产品失败 | 是 |
| followup-20261216/followup-probe-1.stdout | 2026-12-16 04:25 | 是 | 313.7 | probe-1 完整 stdout；本机忽略，不入库 | 否 |
| followup-20261216/followup-probe-1.stderr | 2026-12-16 04:25 | 是 | 79.2 | probe-1 完整 stderr；本机忽略，不入库 | 否 |
| followup-20261216/followup-probe-2.summary.json | 2026-12-16 04:29 | 否 | 0.8 | 最终状态/并发探针 PASS 摘要；15/15、99 断言、53.199 秒 | 是 |
| followup-20261216/followup-probe-2.stdout | 2026-12-16 04:29 | 否 | 321.6 | 最终状态/并发探针完整 stdout；含补丁 68/0 与 15 场景通过；本机忽略，不入库 | 是 |
| followup-20261216/followup-probe-2.stderr | 2026-12-16 04:29 | 是 | 79.9 | 最终状态/并发探针完整 stderr；本机忽略，不入库 | 否 |
| followup-20261216/late-join-late-join-4.summary.json | 2026-12-16 04:37 | 否 | 1.7 | 驱动文案判定超时的 FAIL 摘要；功能日志显示旧 ACK 已按序号忽略；不计产品失败 | 是 |
| followup-20261216/late-join-late-join-4.host.stdout | 2026-12-16 04:37 | 否 | 110 | late-join-4 host stdout；含旧 ACK 被序号拒绝；本机忽略，不入库 | 是 |
| followup-20261216/late-join-late-join-4.host.stderr | 2026-12-16 04:34 | 是 | 0.4 | late-join-4 host stderr；本机忽略，不入库 | 否 |
| followup-20261216/late-join-late-join-4.client2.stdout | 2026-12-16 04:37 | 是 | 105.5 | late-join-4 1001 stdout；含 ACK 延迟与新旧策略；本机忽略，不入库 | 否 |
| followup-20261216/late-join-late-join-4.client2.stderr | 2026-12-16 04:32 | 是 | 0.1 | late-join-4 1001 stderr；本机忽略，不入库 | 否 |
| followup-20261216/late-join-late-join-4.late.stdout | 2026-12-16 04:37 | 是 | 106.1 | late-join-4 1002 stdout；本机忽略，不入库 | 否 |
| followup-20261216/late-join-late-join-4.late.stderr | 2026-12-16 04:34 | 是 | 5.4 | late-join-4 1002 stderr；本机忽略，不入库 | 否 |
| followup-20261216/late-join-late-join-5.summary.json | 2026-12-16 04:41 | 否 | 1.7 | 最终新候选 ENet 晚加入 PASS 摘要；三进程退出码 0、9 项条件全真、旧 ACK 按序号忽略 | 是 |
| followup-20261216/late-join-late-join-5.host.stdout | 2026-12-16 04:41 | 否 | 104.7 | 最终 ENet host 完整 stdout；含旧等待失效、seq=1 被 seq=2 拒绝、新 ACK 与完成 | 是 |
| followup-20261216/late-join-late-join-5.host.stderr | 2026-12-16 04:41 | 是 | 2.3 | 最终 ENet host stderr；本机忽略，不入库 | 否 |
| followup-20261216/late-join-late-join-5.client2.stdout | 2026-12-16 04:41 | 否 | 100.6 | 最终 ENet 1001 完整 stdout；含 9 秒延迟、旧策略与 Abort、新策略 | 是 |
| followup-20261216/late-join-late-join-5.client2.stderr | 2026-12-16 04:41 | 是 | 1.3 | 最终 ENet 1001 stderr；本机忽略，不入库 | 否 |
| followup-20261216/late-join-late-join-5.late.stdout | 2026-12-16 04:41 | 否 | 99 | 最终 ENet 1002 完整 stdout；含加入门与最终策略应用 | 是 |
| followup-20261216/late-join-late-join-5.late.stderr | 2026-12-16 04:41 | 是 | 1.3 | 最终 ENet 1002 stderr；本机忽略，不入库 | 否 |
| final-20261216/run_final_probe.py | 2026-12-16 05:28 | 否 | 9.3 | 最终候选持久探针驱动；校验 16 场景、F-12 标记计数、安装哈希与临时模组移出 | 是 |
| final-20261216/final-probe-1.summary.json | 2026-12-16 05:29 | 否 | 0.9 | 源码提交前预检摘要；候选已加载、16/0、104 断言、F-12 标记通过 | 是 |
| final-20261216/final-probe-1.stdout | 2026-12-16 05:28 | 否 | 321.7 | 预检完整 stdout；含 16 场景结果；本机忽略，不入库 | 是 |
| final-20261216/final-probe-1.stderr | 2026-12-16 05:28 | 是 | 82.6 | 预检完整 stderr；含 F-12 异常标记与第三方模组输出；本机忽略，不入库 | 否 |
| final-20261216/final-probe-2.summary.json | 2026-12-16 05:38 | 否 | 0.9 | 最终干净提交候选摘要；退出码 0、16/0、104 断言、48.354 秒、安装哈希未变 | 是 |
| final-20261216/final-probe-2.stdout | 2026-12-16 05:37 | 否 | 321.7 | 最终候选完整 stdout；含 16 场景与 F-12 场景 PASS；本机忽略，不入库 | 是 |
| final-20261216/final-probe-2.stderr | 2026-12-16 05:37 | 是 | 82.6 | 最终候选完整 stderr；F-12 首次与新纪元标记各一条；本机忽略，不入库 | 否 |
| enet-20261216/__pycache__/run_late_join.cpython-314.pyc | 2026-12-16 02:56 | 否 | 33.6 | 测试驱动 run_late_join.py 的 Python 字节码缓存，可由解释器自动重建 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.dgspec.json | 2026-12-16 02:36 | 否 | 2.3 | NuGet 还原生成的依赖规格 JSON，可由还原自动重建 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.g.props | 2026-12-16 02:36 | 否 | 1.1 | NuGet 还原自动生成的 MSBuild 属性导入文件，可重建 | 否 |
| MultiplayerStateProbe/obj/MultiplayerStateProbe.csproj.nuget.g.targets | 2026-12-16 02:36 | 否 | 0.1 | NuGet 还原自动生成的 MSBuild 目标导入文件，可重建 | 否 |
| MultiplayerStateProbe/obj/project.assets.json | 2026-12-16 02:36 | 否 | 2.1 | NuGet 还原生成的资产清单，记录完整依赖图，可重建 | 否 |
| MultiplayerStateProbe/obj/project.nuget.cache | 2026-12-16 02:36 | 否 | 0.3 | NuGet 还原缓存标记，供增量还原快速判断，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-16 02:36 | 否 | 0.2 | Release 构建自动生成的程序集特性源文件，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.AssemblyInfo.cs | 2026-12-16 05:36 | 否 | 1.0 | 编译过程自动生成的程序集信息源文件，可重新生成 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.AssemblyInfoInputs.cache | 2026-12-16 05:36 | 否 | 0.1 | MSBuild 增量缓存，记录程序集信息输入摘要，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.assets.cache | 2026-12-16 02:36 | 否 | 0.1 | NuGet 资产缓存文件，供增量构建复用，可自动重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.AssemblyReference.cache | 2026-12-16 05:36 | 否 | 19.5 | 程序集引用缓存，供 MSBuild 增量构建使用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.CoreCompileInputs.cache | 2026-12-16 05:36 | 否 | 0.1 | 核心编译输入缓存，MSBuild 增量判断用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.csproj.FileListAbsolute.txt | 2026-12-16 05:36 | 否 | 2.7 | MSBuild 绝对输出文件清单，供增量构建跟踪，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.dll | 2026-12-16 05:36 | 否 | 63.0 | 0.5.4 最终持久探针 Release 编译 DLL，哈希匹配 066-R 记录，属 obj 产物 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-16 05:36 | 否 | 0.7 | 编译器自动生成的 EditorConfig，供分析器读取，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.genruntimeconfig.cache | 2026-12-16 05:36 | 否 | 0.1 | 运行时配置生成缓存，MSBuild 增量构建用，可重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.GlobalUsings.g.cs | 2026-12-16 02:36 | 否 | 0.3 | 自动生成的全局 using 源文件，编译器构建时重建 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.pdb | 2026-12-16 05:36 | 否 | 22.2 | 编译自动生成的调试符号文件，源码重建即可恢复 | 否 |
| MultiplayerStateProbe/obj/Release/MultiplayerStateProbe.sourcelink.json | 2026-12-16 05:36 | 否 | 0.2 | 自动生成的 SourceLink 映射，记录源文件路径，可重建 | 否 |
| state-20261216/__pycache__/run_state_probe.cpython-314.pyc | 2026-12-16 02:51 | 否 | 15.2 | 测试驱动 run_state_probe.py 的 Python 字节码缓存，可由解释器自动重建 | 否 |

## 0.5.3
| 文件名 | 创建时间 | 是否清理 | 文件大小(KB) | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| FaultInjectionProbe/FaultInjectionProbe.csproj | 2026-12-15 20:40 | 否 | 1.2 | RQ-012 临时探针项目；引用游戏程序集和 Harmony，输出到 TMP，不进入产品包 | 是 |
| FaultInjectionProbe/mod_manifest.json | 2026-12-15 20:40 | 否 | 0.3 | RQ-012 临时探针清单；仅本机测试，不进入游戏成品 | 是 |
| FaultInjectionProbe/Probe.cs | 2026-12-15 21:04 | 否 | 30.5 | RQ-012 临时探针：13 个判定注入点、基线比对、卡片新进程套件、Orobas 特殊路径、继续对局与定时退出 | 是 |
| fault-20261215/run_fault.py | 2026-12-15 21:09 | 否 | 9.1 | RQ-012 无头驱动：准备测试 APPDATA、禁用 Loadout、暂装探针、抓完整输出、验退出码/楼层/限流日志 | 是 |
| fault-20261215/fault-115-1.stdout | 2026-12-15 20:48 | 否 | 775.1 | 旧 0.5.2 DLL 首轮诊断完整 stdout；11 项通过，3 项失败，其中 Orobas 异常逃逸 | 是 |
| fault-20261215/fault-115-1.stderr | 2026-12-15 20:48 | 否 | 178.7 | 首轮完整 stderr；含 Orobas 逃逸的 3 条 CHECK FAIL 与限流前重复日志 | 是 |
| fault-20261215/fault-115-1.game.log | 2026-12-15 20:48 | 否 | 31.7 | 首轮完整 Godot 日志 | 是 |
| fault-20261215/fault-115-1.summary.out | 2026-12-15 20:48 | 否 | 7.0 | 首轮驱动摘要；旧驱动只统计 stdout，probe_failed 漏计，不作为判定依据 | 是 |
| fault-20261215/fault-115-2-cards.stdout | 2026-12-15 21:00 | 是 | 773.9 | 卡片套件迭代完整 stdout；新进程 cards/card-source 通过，清空辅助判定见 060-E 说明 | 否 |
| fault-20261215/fault-115-2-cards.stderr | 2026-12-15 21:00 | 是 | 80.6 | 卡片套件迭代完整 stderr；含修复后异常日志 | 否 |
| fault-20261215/fault-115-2-cards.game.log | 2026-12-15 21:00 | 是 | 32.4 | 卡片套件迭代 Godot 日志 | 否 |
| fault-20261215/fault-115-2-cards.summary.out | 2026-12-15 21:00 | 是 | 3.1 | 卡片套件迭代摘要；残余内部清空判定未计入最终矩阵 | 否 |
| fault-20261215/fault-115-3-noncards.stdout | 2026-12-15 21:04 | 是 | 715.9 | 修复候选非卡牌轮完整 stdout；探针 EventOption 身份误报后、Loadout 卡住前的记录 | 否 |
| fault-20261215/fault-115-3-noncards.stderr | 2026-12-15 21:04 | 是 | 117.1 | 修复候选非卡牌轮完整 stderr；限流已生效，含探针误报 | 否 |
| fault-20261215/fault-115-3-noncards.game.log | 2026-12-15 21:04 | 是 | 11.2 | 修复候选非卡牌轮 Loadout 卡住时的 Godot 日志 | 否 |
| fault-20261215/fault-115-3-noncards.summary.out | 2026-12-15 21:08 | 是 | 8.4 | 修复候选非卡牌轮摘要；timed_out=True，Loadout UI 停滞诊断，不计最终 | 否 |
| fault-20261215/fault-115-4-cards.stdout | 2026-12-15 21:15 | 是 | 759.8 | 版本升 0.5.3 前修复候选 7058 的卡片套件完整 stdout；2 项通过并到第 14 层 | 否 |
| fault-20261215/fault-115-4-cards.stderr | 2026-12-15 21:15 | 是 | 75.5 | 同次完整 stderr；2 条限流日志 | 否 |
| fault-20261215/fault-115-4-cards.game.log | 2026-12-15 21:15 | 是 | 32.7 | 同次 Godot 日志 | 否 |
| fault-20261215/fault-115-4-cards.summary.out | 2026-12-15 21:15 | 是 | 2.6 | 同次驱动摘要 result=PASS；仍用候选 DLL，不代替最终 0.5.3 证据 | 否 |
| fault-20261215/fault-115-4-noncards.stdout | 2026-12-15 21:12 | 是 | 767.7 | 版本升 0.5.3 前修复候选 7058 的非卡牌完整 stdout；11 项通过并到第 14 层 | 否 |
| fault-20261215/fault-115-4-noncards.stderr | 2026-12-15 21:12 | 是 | 115.6 | 同次完整 stderr；10 条限流日志 | 否 |
| fault-20261215/fault-115-4-noncards.game.log | 2026-12-15 21:12 | 是 | 32.8 | 同次 Godot 日志 | 否 |
| fault-20261215/fault-115-4-noncards.summary.out | 2026-12-15 21:12 | 是 | 8.4 | 同次驱动摘要 result=PASS；仍用候选 DLL | 否 |
| fault-20261215/fault-115-5-cards.stdout | 2026-12-15 21:26 | 否 | 761.2 | 0.5.3 卡片套件完整 stdout：cards/card-source，2 项通过，到第 14 层 | 是 |
| fault-20261215/fault-115-5-cards.stderr | 2026-12-15 21:26 | 否 | 75.8 | 最终卡片套件完整 stderr：2 条限流降级日志，0 失败 | 是 |
| fault-20261215/fault-115-5-cards.game.log | 2026-12-15 21:26 | 否 | 32.9 | 最终卡片套件完整 Godot 日志 | 是 |
| fault-20261215/fault-115-5-cards.summary.out | 2026-12-15 21:26 | 否 | 2.6 | 最终卡片套件驱动摘要 result=PASS、exit=0、max_floor=14 | 是 |
| fault-20261215/fault-115-5-noncards.stdout | 2026-12-15 21:23 | 否 | 763.7 | 0.5.3 非卡牌套件完整 stdout：11 项通过，含 Orobas 与继续对局 | 是 |
| fault-20261215/fault-115-5-noncards.stderr | 2026-12-15 21:23 | 否 | 115.4 | 最终非卡牌套件完整 stderr：10 条限流降级日志，0 失败 | 是 |
| fault-20261215/fault-115-5-noncards.game.log | 2026-12-15 21:23 | 否 | 32.4 | 最终非卡牌套件完整 Godot 日志 | 是 |
| fault-20261215/fault-115-5-noncards.summary.out | 2026-12-15 21:23 | 否 | 8.4 | 最终非卡牌套件驱动摘要 result=PASS、exit=0、max_floor=14 | 是 |
| review-20261215/run_perf_review.py | 2026-12-16 00:18 | 否 | 9.2 | 0.5.3 独立审阅的启动/正常关闭 A/B 驱动；支持补测与汇总 | 是 |
| review-20261215/run_fault_review.py | 2026-12-16 00:01 | 否 | 8.8 | 0.5.3 独立审阅复用 FaultInjectionProbe 的驱动；输出到本目录 | 是 |
| review-20261215/perf-startup.json | 2026-12-16 00:00 | 否 | 3.8 | 3 轮启用/3 轮禁用启动测量摘要；记录标记时间、退出码、是否超时 | 是 |
| review-20261215/perf-quit.json | 2026-12-16 00:18 | 否 | 4.9 | 首轮正常关闭摘要；含被剔除的 quit-on-r3 Loadout 停滞超时记录 | 是 |
| review-20261215/perf-quit-on-r4.json | 2026-12-16 00:20 | 否 | 1.1 | 替代停滞样本的启用关闭补测摘要；退出码 0 | 是 |
| review-20261215/perf-quit-valid.json | 2026-12-16 00:21 | 否 | 5.4 | 合并后 6 个有效关闭样本：启用 r1/r2/r4，禁用 r1/r2/r3 | 是 |
| review-20261215/startup-on-r1.stdout | 2026-12-15 23:50 | 否 | 512.9 | 启用 CMI 启动 r1 完整 stdout；到主菜单、66 补丁 0 失败、内部计时 331 ms | 是 |
| review-20261215/startup-on-r1.stderr | 2026-12-15 23:50 | 是 | 69.4 | 启用 CMI 启动 r1 stderr；无 CMI 错误 | 否 |
| review-20261215/startup-on-r2.stdout | 2026-12-15 23:57 | 否 | 512.8 | 启用 CMI 启动 r2 完整 stdout；内部计时 247 ms | 是 |
| review-20261215/startup-on-r2.stderr | 2026-12-15 23:56 | 是 | 77.7 | 启用 CMI 启动 r2 stderr | 否 |
| review-20261215/startup-on-r3.stdout | 2026-12-15 23:59 | 否 | 512.8 | 启用 CMI 启动 r3 完整 stdout；内部计时 222 ms | 是 |
| review-20261215/startup-on-r3.stderr | 2026-12-15 23:59 | 是 | 80.6 | 启用 CMI 启动 r3 stderr | 否 |
| review-20261215/startup-off-r1.stdout | 2026-12-15 23:53 | 否 | 502.9 | 禁用 CMI 启动 r1 完整 stdout；无 CMI 初始化标记 | 是 |
| review-20261215/startup-off-r1.stderr | 2026-12-15 23:52 | 是 | 79.2 | 禁用 CMI 启动 r1 stderr | 否 |
| review-20261215/startup-off-r2.stdout | 2026-12-15 23:55 | 否 | 502.9 | 禁用 CMI 启动 r2 完整 stdout | 是 |
| review-20261215/startup-off-r2.stderr | 2026-12-15 23:54 | 是 | 79.2 | 禁用 CMI 启动 r2 stderr | 否 |
| review-20261215/startup-off-r3.stdout | 2026-12-16 00:00 | 否 | 502.9 | 禁用 CMI 启动 r3 完整 stdout | 是 |
| review-20261215/startup-off-r3.stderr | 2026-12-16 00:00 | 是 | 81.9 | 禁用 CMI 启动 r3 stderr | 否 |
| review-20261215/quit-on-r1.stdout | 2026-12-16 00:06 | 否 | 513.6 | 启用 CMI 正常关闭 r1 stdout；退出码 0，quit_to_exit 2.373 s | 是 |
| review-20261215/quit-on-r1.stderr | 2026-12-16 00:06 | 是 | 80.0 | 启用 CMI 关闭 r1 stderr | 否 |
| review-20261215/quit-on-r2.stdout | 2026-12-16 00:12 | 否 | 513.6 | 启用 CMI 正常关闭 r2 stdout；退出码 0，quit_to_exit 2.627 s | 是 |
| review-20261215/quit-on-r2.stderr | 2026-12-16 00:12 | 是 | 80.3 | 启用 CMI 关闭 r2 stderr | 否 |
| review-20261215/quit-on-r3.stdout | 2026-12-16 00:13 | 否 | 485.3 | 启用关闭 r3 被剔除样本 stdout；在 Loadout 原生调用停滞，未计性能 | 是 |
| review-20261215/quit-on-r3.stderr | 2026-12-16 00:13 | 否 | 65.6 | 被剔除 r3 stderr；含 Loadout.UI.NLoadoutPanelButton.UpdateRainbowColor 栈 | 是 |
| review-20261215/quit-on-r4.stdout | 2026-12-16 00:20 | 否 | 513.6 | 替代后的启用 CMI 正常关闭 r4 stdout；退出码 0，quit_to_exit 2.080 s | 是 |
| review-20261215/quit-on-r4.stderr | 2026-12-16 00:20 | 是 | 81.5 | 启用 CMI 关闭 r4 stderr | 否 |
| review-20261215/quit-off-r1.stdout | 2026-12-16 00:08 | 否 | 503.7 | 禁用 CMI 正常关闭 r1 stdout；退出码 0，quit_to_exit 2.548 s | 是 |
| review-20261215/quit-off-r1.stderr | 2026-12-16 00:08 | 是 | 73.8 | 禁用 CMI 关闭 r1 stderr | 否 |
| review-20261215/quit-off-r2.stdout | 2026-12-16 00:10 | 否 | 503.7 | 禁用 CMI 正常关闭 r2 stdout；退出码 0，quit_to_exit 2.718 s | 是 |
| review-20261215/quit-off-r2.stderr | 2026-12-16 00:10 | 是 | 80.0 | 禁用 CMI 关闭 r2 stderr | 否 |
| review-20261215/quit-off-r3.stdout | 2026-12-16 00:18 | 否 | 503.7 | 禁用 CMI 正常关闭 r3 stdout；退出码 0，quit_to_exit 2.833 s | 是 |
| review-20261215/quit-off-r3.stderr | 2026-12-16 00:18 | 是 | 69.1 | 禁用 CMI 关闭 r3 stderr | 否 |
| review-20261215/quit-on-r1-predeploybug.stdout | 2026-12-16 00:03 | 否 | 513.6 | 驱动变量遮蔽前首个成功关闭轮 stdout；无摘要，不计入统计 | 是 |
| review-20261215/quit-on-r1-predeploybug.stderr | 2026-12-16 00:03 | 是 | 68.1 | 同上 stderr | 否 |
| review-20261215/fault-review115-noncards-1.stdout | 2026-12-16 00:25 | 否 | 763.8 | DEFECT 非卡牌故障注入完整 stdout；11/0，退出码 0，floor 14 | 是 |
| review-20261215/fault-review115-noncards-1.stderr | 2026-12-16 00:25 | 否 | 110.1 | 同上 stderr；含 10 条 CMI 降级日志 | 是 |
| review-20261215/fault-review115-noncards-1.game.log | 2026-12-16 00:25 | 否 | 32.7 | 同上 Godot 游戏日志 | 是 |
| review-20261215/fault-review115-noncards-1.summary.out | 2026-12-16 00:25 | 否 | 8.4 | 同上驱动摘要；result=PASS | 是 |
| review-20261215/fault-review115-cards-1.stdout | 2026-12-16 00:28 | 否 | 758.7 | DEFECT 卡牌故障注入完整 stdout；2/0，退出码 0，floor 14 | 是 |
| review-20261215/fault-review115-cards-1.stderr | 2026-12-16 00:28 | 否 | 75.5 | 同上 stderr；含 2 条 CMI 降级日志 | 是 |
| review-20261215/fault-review115-cards-1.game.log | 2026-12-16 00:28 | 否 | 32.5 | 同上 Godot 游戏日志 | 是 |
| review-20261215/fault-review115-cards-1.summary.out | 2026-12-16 00:28 | 否 | 2.5 | 同上驱动摘要；result=PASS | 是 |
| review-20261215/fault-review115-mgr-noncards-1.stdout | 2026-12-16 00:31 | 否 | 747.3 | MGR 角色局非卡牌故障注入 stdout；11/0，退出码 0，floor 11 | 是 |
| review-20261215/fault-review115-mgr-noncards-1.stderr | 2026-12-16 00:31 | 否 | 110.2 | 同上 stderr；含 10 条 CMI 降级日志 | 是 |
| review-20261215/fault-review115-mgr-noncards-1.game.log | 2026-12-16 00:31 | 否 | 25.6 | 同上 Godot 游戏日志 | 是 |
| review-20261215/fault-review115-mgr-noncards-1.summary.out | 2026-12-16 00:31 | 否 | 8.6 | 同上驱动摘要；result=PASS | 是 |

## CI-CD（不随版本清理）
| 文件名 | 创建时间 | 是否清理 | 文件大小(KB) | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| check-test-privacy.ps1 | 2026-12-15 20:06 | 否 | 7.7 | 本地隐私门禁：扫描暂存或已跟踪的测试文件；命中疑似隐私、凭据或禁止提交的测试数据类型时退出码 1 | 是 |
| pre-commit | 2026-12-15 20:06 | 否 | 0.5 | Git 钩子：提交前调用隐私门禁扫描暂存的 `8.TEST` 文件 | 是 |
| install-hook.ps1 | 2026-12-15 20:06 | 否 | 0.4 | 为当前克隆设置 `core.hooksPath=8.TEST/CI-CD`，不修改全局 Git 配置 | 是 |

## 0.5.2
| 文件名 | 创建时间 | 是否清理 | 文件大小(KB) | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| review-20261214/111-load-20261214.stdout | 2026-12-14 18:20 | 否 | 389.2 | 0.111.1 加载：64 补丁、0 失败；设置页注册；RitsuLib 0.6.22 | 是 |
| review-20261214/111-load-20261214.stderr | 2026-12-14 18:19 | 是 | 128.0 | 同次 stderr；含其他模组既有错误 | 否 |
| review-20261214/111-mgr-probe-20261214.stdout | 2026-12-14 18:26 | 否 | 347.9 | 0.111.1 手动 MGR：保护自身、隔离 Koishi/STS1Port/Watcher；Splash 147/0；Orobas 6；色彩哲学家通过 | 是 |
| review-20261214/111-mgr-probe-20261214.stderr | 2026-12-14 18:26 | 是 | 133.3 | 同次 stderr；含其他模组既有错误 | 否 |
| review-20261214/111-auto-mgr-20261214.stdout | 2026-12-14 18:28 | 否 | 368.8 | 0.111.1 自动 MGR：保护自身、隔离 3 个已加载角色模组；Splash 147/0；Orobas 6；64 补丁 | 是 |
| review-20261214/111-auto-mgr-20261214.stderr | 2026-12-14 18:28 | 是 | 121.5 | 同次 stderr；含其他模组既有错误 | 否 |
| review-20261214/111-auto-vanilla-20261214.stdout | 2026-12-14 18:30 | 否 | 306.7 | 首次原版局启动；停在 Loadout 资源预热，未进入主菜单 | 是 |
| review-20261214/111-auto-vanilla-20261214.stderr | 2026-12-14 18:30 | 是 | 105.1 | 同次 stderr | 否 |
| review-20261214/111-auto-vanilla2-20261214.stdout | 2026-12-14 18:50 | 否 | 373.5 | 0.111.1 自动原版摄政：隔离全部 4 个已加载角色模组；Splash 118/0；Orobas 5；色彩哲学家仅原版 | 是 |
| review-20261214/111-auto-vanilla2-20261214.stderr | 2026-12-14 18:49 | 是 | 143.9 | 同次 stderr；含其他模组既有错误 | 否 |
| review-20261214/run_111_load.py | 2026-12-14 18:17 | 否 | 3.0 | 0.111.1 加载测试驱动；复制真实配置到 TMP，不写真实存档 | 是 |
| review-20261214/run_111_p0.py | 2026-12-14 18:23 | 否 | 4.4 | 0.111.1 手动 MGR 内容探针驱动；P0Probe 临时启用 | 是 |
| review-20261214/run_111_auto.py | 2026-12-14 18:36 | 否 | 5.1 | 0.111.1 自动模式驱动；可切目标与禁用无关慢模组 | 是 |
| retest-20261214-ritsu0622/mgr-content.stdout | 2026-12-14 17:00 | 否 | 744.4 | RitsuLib 0.6.22 + 0.115.0 自动 MGR：66 补丁、0 失败；Splash/Orobas/色彩哲学家探针；测试驱动超时结束 | 是 |
| retest-20261214-ritsu0622/mgr-content.stderr | 2026-12-14 17:00 | 是 | 84.9 | 同次 stderr；含其他模组既有错误 | 否 |
| retest-20261214-ritsu0622/load-without-probe.stdout | 2026-12-14 16:56 | 否 | 516.1 | 无 P0Probe 的加载对照；66 补丁、0 失败；未进入局内 | 是 |
| retest-20261214-ritsu0622/load-without-probe.stderr | 2026-12-14 16:56 | 是 | 81.9 | 同次 stderr；含其他模组既有错误 | 否 |
| review-20261214/0.5.2-summary.txt | 2026-12-14 02:10 | 否 | 6.3 | 0.5.2 旧版 Orobas 事件与三人 ENet 摘要 | 是 |
| review-20261214/p0-mgr-actual-clean.stdout | 2026-12-14 04:48 | 否 | 545.8 | 0.5.2 干净运行：64 补丁；Orobas 角色池 6、属性 6、直接生成 SeaGlass/棱彩、实际事件页 1 次；守卫/哈希链状态测试 | 是 |
| review-20261214/p0-mgr-actual-115.stdout | 2026-12-14 05:41 | 否 | 716.3 | 0.115.0 MGR 自动模式：66 补丁；其他角色模组隔离；Orobas 7 个角色、直接两分支 | 是 |
| review-20261214/p0-mgr-actual-115.stderr | 2026-12-14 05:41 | 是 | 79.4 | 同次 stderr；含其他模组既有错误 | 否 |
| review-20261214/p0-mgr-candidate-115.stdout | 2026-12-14 05:55 | 否 | 717.0 | 0.5.2 发布候选：0.111.1 构建 DLL 在 0.115.0 自动 MGR；66 补丁；隔离其他角色模组；Orobas 7 | 是 |
| review-20261214/p0-mgr-candidate-115.stderr | 2026-12-14 05:55 | 是 | 79.2 | 同次 stderr；含其他模组既有错误 | 否 |
| review-20261214/run_matrix.py | 2026-12-14 06:05 | 否 | 6.1 | 自动/手动/分类/性能/完整局统一测试驱动；恢复配方并采集日志 | 是 |
| review-20261214/run_perf.py | 2026-12-14 06:50 | 否 | 3.5 | 启动/退出 A/B 脚本；CMI 开与关各一侧 | 是 |
| review-20261214/settings.cmi-on.save | 2026-12-14 06:50 | 否 | 14.0 | CMI 启用的 0.115 设置副本 | 是 |
| review-20261214/settings.cmi-off.save | 2026-12-14 06:50 | 否 | 14.0 | CMI 禁用的 0.115 设置副本；启动/退出基线 | 是 |
| review-20261214/matrix-auto-vanilla-defect.stdout | 2026-12-14 06:06 | 否 | 745.6 | 自动原版 DEFECT 短片;66 补丁;隔离 5 个角色模组;Splash 候选 166、0 模组 | 是 |
| review-20261214/matrix-auto-vanilla-full.stdout | 2026-12-14 06:29 | 否 | 1263.1 | 自动原版 DEFECT 完整三幕胜利;3/3 幕 49 层;24 次色彩奖励全 DEFECT;89 次战斗生成 0 残留;48 次 Splash | 是 |
| review-20261214/matrix-auto-mgr-full.stdout | 2026-12-14 06:45 | 否 | 1299.8 | 自动 MGR 完整三幕胜利;3/3 幕 48 层;24 次色彩奖励全 MGR;Orobas 7;0 CMI 错误 | 是 |
| review-20261214/matrix-auto-watcher.stdout | 2026-12-14 06:11 | 否 | 721.6 | 自动 Watcher;保护 Watcher、隔离 4;7 角色/卡池;Splash 195、0 残留 | 是 |
| review-20261214/matrix-manual-subset.stdout | 2026-12-14 06:15 | 否 | 727.2 | 手动 `[Koishi,Watcher]`;未选 MGR/Downfall/STS1Port 保留;18 角色;532 Splash 候选 | 是 |
| review-20261214/matrix-auto-no-koishi.stdout | 2026-12-14 06:17 | 否 | 705.3 | 禁用 Koishi;自动识别 61/4;隔离 `[Downfall,STS1Port,Watcher]` | 是 |
| review-20261214/matrix-master-off.stdout | 2026-12-14 06:19 | 否 | 704.2 | 总开关关闭;20 角色、27 卡池、487 遗物、113 药水;无过滤 | 是 |
| review-20261214/matrix-categories-actual.stdout | 2026-12-14 06:50 | 否 | 710.1 | 分类运行时开关;实物章节先古 `[Neow,Pael,Nonupeipe]`;卡牌/遗物/药水开关恢复;总开关与手动源切换 | 是 |
| review-20261214/matrix-perf-vanilla.stdout | 2026-12-14 06:32 | 否 | 554.4 | 过滤开启全集合读取 500 次;卡牌 6.2 ms、遗物 779 us、药水 259 us | 是 |
| review-20261214/matrix-perf-master-off.stdout | 2026-12-14 06:48 | 否 | 543.0 | 过滤关闭全集合读取 500 次;用于对照;卡牌 16.1 ms、遗物 565 us | 是 |
| review-20261214/perf-startup-on.stdout | 2026-12-14 06:52 | 否 | 512.9 | CMI 开启启动;完整主菜单 121.34 s;CMI 补丁安装 143 ms | 是 |
| review-20261214/perf-startup-off.stdout | 2026-12-14 06:54 | 否 | 503.1 | CMI 关闭启动;完整主菜单 110.14 s | 是 |
| review-20261214/perf-quit-on.stdout | 2026-12-14 06:57 | 否 | 513.1 | CMI 开启退出;调用 quit 到进程结束 2.531 s | 是 |
| review-20261214/perf-quit-off.stdout | 2026-12-14 06:59 | 否 | 503.3 | CMI 关闭退出;调用 quit 到进程结束 2.943 s | 是 |
| review-20261214/mp3-host.stdout | 2026-12-14 07:15 | 否 | 184.5 | 0.115 本地三人 ENet 房主;CMI 64 补丁;策略哈希;离开后重建与 ack | 是 |
| review-20261214/mp3-client2.stdout | 2026-12-14 07:15 | 否 | 179.9 | 0.115 客机;应用新旧策略并收到 LobbyBeginRunMessage | 是 |
| review-20261214/mp3-leaver.stdout | 2026-12-14 07:13 | 否 | 171.1 | 0.115 三人 ENet 离开者 | 是 |
| review-20261214/mp3-host.stderr | 2026-12-14 07:10 | 是 | 0.1 | 三人 ENet 单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/mp3-client2.stderr | 2026-12-14 07:11 | 是 | 0.4 | 三人 ENet 单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/mp3-leaver.stderr | 2026-12-14 07:13 | 是 | 1.4 | 三人 ENet 单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-auto-mgr-full.stderr | 2026-12-14 06:45 | 是 | 95.5 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-auto-no-koishi.stderr | 2026-12-14 06:17 | 是 | 82.1 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-auto-vanilla-defect.stderr | 2026-12-14 06:05 | 是 | 70.5 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-auto-vanilla-full.stderr | 2026-12-14 06:29 | 是 | 98.8 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-auto-watcher.stderr | 2026-12-14 06:11 | 是 | 89.0 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-categories-actual.stderr | 2026-12-14 06:50 | 是 | 101.4 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-manual-subset.stderr | 2026-12-14 06:14 | 是 | 85.4 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-master-off.stderr | 2026-12-14 06:19 | 是 | 82.2 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-perf-master-off.stderr | 2026-12-14 06:48 | 是 | 82.5 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-perf-vanilla.stderr | 2026-12-14 06:32 | 是 | 83.9 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-ritsu0622-mgr.stderr | 2026-12-14 16:56 | 是 | 81.9 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| review-20261214/matrix-ritsu0622-mgr2.stderr | 2026-12-14 17:02 | 是 | 84.6 | 矩阵或性能运行单文件 stderr；第三方模组既有输出；原批次行拆分 | 否 |
| ../0.3.0/P0Probe/CategoryAudit.cs | 2026-12-14 06:47 | 否 | 11.4 | 测试探针:分类开关、实际章节先古、总开关、手动源审计 | 是 |
| ../0.3.0/P0Probe/PerfAudit.cs | 2026-12-14 06:31 | 否 | 2.8 | 测试探针:全集合读取吞吐与分配 | 是 |
| ../0.3.0/P0Probe/ProbeMod.cs | 2026-12-14 06:47 | 否 | 19.5 | 测试探针:手动 ID 覆盖、分类/性能入口 | 是 |
| review-20261214/run_mp3.py | 2026-12-14 04:30 | 否 | 2.0 | 三人 ENet 测试驱动；等待 3 玩家后房主准备 | 是 |
| review-20261214/run_p0_actual_clean.py | 2026-12-14 04:46 | 否 | 3.4 | Orobas/角色池/两分支测试驱动；探针失败非零退出 | 是 |
| review-20261214/settings.enabled.save | 2026-12-14 00:24 | 否 | 13.4 | 4 角色模组设置副本 | 是 |
| MPTestProbe/Probe.cs | 2026-12-14 16:36 | 否 | 16.5 | Steam/ENet 探针源码；含 StartHost(steam)、大厅 ID、rejoin/旧 ack 状态测试 | 是 |
| MPTestProbe/MPTestProbe.csproj | 2026-12-14 00:29 | 否 | 0.8 | 三人 ENet 探针工程 | 是 |
| MPTestProbe/mod_manifest.json | 2026-12-14 00:29 | 否 | 0.3 | 三人 ENet 探针清单 | 是 |
| review-20261214/run_steam_mp.py | 2026-12-14 16:37 | 否 | 3.6 | 真实 Steam 双端驱动；主机 Steam 大厅、客户端大厅 ID、独立 APPDATA | 是 |
| review-20261214/steam-mp-host.stdout | 2026-12-14 16:40 | 否 | 456.2 | 真实 Steam 主机；初始化与建房通过；players=1/2；CMI 握手未发生 | 是 |
| review-20261214/steam-mp-client.stdout | 2026-12-14 16:40 | 否 | 455.7 | 真实 Steam 客户端；初始化通过；尝试进入大厅与连接同账号主机；无连接成功 | 是 |
| review-20261214/steam-mp-host.stderr | 2026-12-14 16:40 | 是 | 94.0 | 主机 stderr；第三方模组输出，无 CMI 异常 | 否 |
| review-20261214/steam-mp-client.stderr | 2026-12-14 16:40 | 是 | 91.3 | 客户端 stderr；第三方模组输出，无 CMI 异常 | 否 |
| review-20261214/steam-mp-driver.out | 2026-12-14 16:41 | 否 | 96.9 | 真实 Steam 驱动摘要；大厅 ID、启动与停止 | 是 |
| review-20261214/build-steam-probe.log | 2026-12-14 16:36 | 否 | 0.8 | Steam 探针构建；0 错误、1 个可空警告 | 是 |
| MPTestProbe/bin/Release/MPTestProbe.deps.json | 2026-12-14 03:45 | 否 | 0.4 | 生成的应用依赖清单 JSON，属于编译附属产物，可重建 | 否 |
| MPTestProbe/bin/Release/MPTestProbe.dll | 2026-12-14 16:36 | 否 | 22.0 | Release 构建自动生成的主程序集产物，可由源码重建 | 否 |
| MPTestProbe/bin/Release/MPTestProbe.pdb | 2026-12-14 16:36 | 否 | 14.5 | 编译自动生成的调试符号文件，源码重建即可恢复 | 否 |
| MPTestProbe/bin/Release/MPTestProbe.runtimeconfig.json | 2026-12-14 03:45 | 否 | 0.4 | 生成的应用运行时配置 JSON，属于编译附属产物，可重建 | 否 |
| MPTestProbe/obj/MPTestProbe.csproj.nuget.dgspec.json | 2026-12-14 03:45 | 否 | 2.2 | NuGet 还原生成的依赖规格 JSON，可由还原自动重建 | 否 |
| MPTestProbe/obj/MPTestProbe.csproj.nuget.g.props | 2026-12-14 03:45 | 否 | 1.1 | NuGet 还原自动生成的 MSBuild 属性导入文件，可重建 | 否 |
| MPTestProbe/obj/MPTestProbe.csproj.nuget.g.targets | 2026-12-14 03:45 | 否 | 0.1 | NuGet 还原自动生成的 MSBuild 目标导入文件，可重建 | 否 |
| MPTestProbe/obj/project.assets.json | 2026-12-14 03:45 | 否 | 2.0 | NuGet 还原生成的资产清单，记录完整依赖图，可重建 | 否 |
| MPTestProbe/obj/project.nuget.cache | 2026-12-14 03:45 | 否 | 0.2 | NuGet 还原缓存标记，供增量还原快速判断，可重建 | 否 |
| MPTestProbe/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-14 03:45 | 否 | 0.2 | Release 构建自动生成的程序集特性源文件，可重建 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.AssemblyInfo.cs | 2026-12-14 16:36 | 否 | 1.0 | 编译过程自动生成的程序集信息源文件，可重新生成 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.AssemblyInfoInputs.cache | 2026-12-14 16:36 | 否 | 0.1 | MSBuild 增量缓存，记录程序集信息输入摘要，可重建 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.assets.cache | 2026-12-14 03:45 | 否 | 0.1 | NuGet 资产缓存文件，供增量构建复用，可自动重建 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.csproj.AssemblyReference.cache | 2026-12-14 16:36 | 否 | 19.5 | 程序集引用缓存，供 MSBuild 增量构建使用，可重建 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.csproj.CoreCompileInputs.cache | 2026-12-14 03:45 | 否 | 0.1 | 核心编译输入缓存，MSBuild 增量判断用，可重建 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.csproj.FileListAbsolute.txt | 2026-12-14 03:45 | 否 | 1.7 | MSBuild 绝对输出文件清单，供增量构建跟踪，可重建 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.dll | 2026-12-14 16:36 | 否 | 22.0 | Release 构建自动生成的主程序集产物，可由源码重建 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-14 03:45 | 否 | 0.7 | 编译器自动生成的 EditorConfig，供分析器读取，可重建 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.genruntimeconfig.cache | 2026-12-14 03:45 | 否 | 0.1 | 运行时配置生成缓存，MSBuild 增量构建用，可重建 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.GlobalUsings.g.cs | 2026-12-14 03:45 | 否 | 0.3 | 自动生成的全局 using 源文件，编译器构建时重建 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.pdb | 2026-12-14 16:36 | 否 | 14.5 | 编译自动生成的调试符号文件，源码重建即可恢复 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.sourcelink.json | 2026-12-14 16:36 | 否 | 0.2 | 自动生成的 SourceLink 映射，记录源文件路径，可重建 | 否 |
| MPTestProbe/obj/Release/ref/MPTestProbe.dll | 2026-12-14 16:36 | 否 | 6.5 | 编译用引用程序集中间产物（ref），自动生成且可重建 | 否 |
| MPTestProbe/obj/Release/refint/MPTestProbe.dll | 2026-12-14 16:36 | 否 | 6.5 | 编译用引用程序集中间产物（refint），自动生成且可重建 | 否 |
| review-20261214/__pycache__/run_111_auto.cpython-314.pyc | 2026-12-14 18:55 | 否 | 9.5 | 测试驱动 run_111_auto.py 的 Python 字节码缓存，可由解释器自动重建 | 否 |
| review-20261214/__pycache__/run_111_load.cpython-314.pyc | 2026-12-14 18:55 | 否 | 6.3 | 测试驱动 run_111_load.py 的 Python 字节码缓存，可由解释器自动重建 | 否 |
| review-20261214/__pycache__/run_111_p0.cpython-314.pyc | 2026-12-14 18:55 | 否 | 8.0 | 测试驱动 run_111_p0.py 的 Python 字节码缓存，可由解释器自动重建 | 否 |
| review-20261214/__pycache__/run_mp3.cpython-314.pyc | 2026-12-14 05:10 | 否 | 4.4 | 测试驱动 run_mp3.py 的 Python 字节码缓存，可由解释器自动重建 | 否 |
| review-20261214/__pycache__/run_p0_actual.cpython-314.pyc | 2026-12-14 05:10 | 否 | 6.4 | 测试驱动 run_p0_actual.py 的 Python 字节码缓存，可由解释器自动重建 | 否 |
| review-20261214/__pycache__/run_p0_actual_clean.cpython-314.pyc | 2026-12-14 05:10 | 否 | 6.3 | 测试驱动 run_p0_actual_clean.py 的 Python 字节码缓存，可重建 | 否 |
| review-20261214/matrix-auto-mgr-full.game.log | 2026-12-14 06:45 | 否 | 141.3 | 0.5.2 自动 MGR 完整局的 AutoSlay 行为日志，记录至正常完成提示 | 否 |
| review-20261214/matrix-auto-no-koishi.game.log | 2026-12-14 06:17 | 否 | 7.5 | 0.5.2 自动禁用 Koishi 场景的 AutoSlay 行为日志，止于奖励选择阶段 | 否 |
| review-20261214/matrix-auto-vanilla-defect.game.log | 2026-12-14 06:06 | 否 | 19.9 | 0.5.2 自动原版 DEFECT 短片的 AutoSlay 行为日志，止于战斗出牌阶段 | 否 |
| review-20261214/matrix-auto-vanilla-full.game.log | 2026-12-14 06:29 | 否 | 138.5 | 0.5.2 自动原版 DEFECT 完整局的 AutoSlay 行为日志，记录至正常完成提示 | 否 |
| review-20261214/matrix-auto-watcher.game.log | 2026-12-14 06:11 | 否 | 9.9 | 0.5.2 自动保护 Watcher 短片的 AutoSlay 行为日志，止于早期选房 | 否 |
| review-20261214/matrix-categories-actual.game.log | 2026-12-14 06:50 | 否 | 7.0 | 0.5.2 分类开关实际运行的 AutoSlay 行为日志，止于事件选项选择 | 否 |
| review-20261214/matrix-manual-subset.game.log | 2026-12-14 06:15 | 否 | 10.7 | 0.5.2 手动隔离子集场景的 AutoSlay 行为日志，止于开局战斗出牌 | 否 |
| review-20261214/matrix-master-off.game.log | 2026-12-14 06:19 | 否 | 7.8 | 0.5.2 总开关关闭基线的 AutoSlay 行为日志，止于早期选房 | 否 |
| review-20261214/matrix-perf-master-off.game.log | 2026-12-14 06:48 | 否 | 4.2 | 0.5.2 性能对照关闭主开关的 AutoSlay 行为日志，止于战斗出牌 | 否 |
| review-20261214/matrix-perf-vanilla.game.log | 2026-12-14 06:32 | 否 | 8.3 | 0.5.2 过滤开启性能轮的 AutoSlay 行为日志，止于早期选房 | 否 |
| review-20261214/matrix-ritsu0622-mgr.stdout | 2026-12-14 16:56 | 否 | 515.3 | RitsuLib 0.6.22 自动 MGR 加载试验 stdout；到主菜单但未进入局内探针 | 否 |
| review-20261214/matrix-ritsu0622-mgr2.game.log | 2026-12-14 17:02 | 否 | 15.1 | RitsuLib 0.6.22 自动 MGR 复核的 AutoSlay 日志，止于第6层事件选择 | 否 |
| review-20261214/matrix-ritsu0622-mgr2.stdout | 2026-12-14 17:02 | 否 | 743.6 | RitsuLib 0.6.22 自动 MGR 复核 stdout；含局内探针输出，止于第6层事件前 | 否 |
| review-20261214/p0-mgr-actual-clean.stderr | 2026-12-14 04:48 | 否 | 120.6 | 0.5.2 MGR 干净实际运行的 stderr；留存引擎与第三方模组输出，无探针结果 | 否 |
| review-20261214/p0-mgr-actual.stderr | 2026-12-14 05:54 | 否 | 79.2 | 自动 MGR 实际候选轮 stderr；与已登记 candidate-115.stderr 相同 | 否 |
| review-20261214/p0-mgr-actual.stdout | 2026-12-14 05:55 | 否 | 717.0 | 自动 MGR 实际候选轮 stdout；与已登记 candidate-115.stdout 相同 | 否 |
| review-20261214/perf-quit-off.stderr | 2026-12-14 06:59 | 否 | 83.0 | 0.5.2 CMI 关闭侧退出性能轮的 stderr；含引擎与资源清理警告输出 | 否 |
| review-20261214/perf-quit-on.stderr | 2026-12-14 06:57 | 否 | 81.6 | 0.5.2 CMI 开启侧退出性能轮的 stderr；含引擎与资源清理警告输出 | 否 |
| review-20261214/perf-startup-off.stderr | 2026-12-14 06:54 | 否 | 77.8 | 0.5.2 CMI 关闭侧启动性能轮的 stderr；含引擎与第三方模组输出 | 否 |
| review-20261214/perf-startup-on.stderr | 2026-12-14 06:52 | 否 | 82.4 | 0.5.2 CMI 开启侧启动性能轮的 stderr；含引擎与第三方模组输出 | 否 |
| review-20261214/run_p0_actual.py | 2026-12-14 05:10 | 否 | 3.4 | 0.5.2 自动 MGR 实际探针驱动；复制测试设置、限时采集双流并检查失败标记 | 是 |

## 0.5.1
| 文件名 | 创建时间 | 是否清理 | 文件大小(KB) | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| review-20261213/20261213-p0-mgr-fixed.log | 2026-12-13 22:58 | 否 | 537 | 0.5.1 修复后 MGR 4 角色模组；66 补丁、0 失败；Orobas 6 个选项；读档策略含未连接 999 | 是 |
| review-20261213/20261213-p0-mgr-before-patchfix.log | 2026-12-13 22:38 | 否 | 535 | 第一轮修复；61 补丁、5 个目标缺失；Orobas 仍 7 个选项 | 是 |
| review-20261213/20261213-mp-host.log | 2026-12-13 23:05 | 否 | 173 | 0.5.1 本地 ENet 房主；0 补丁失败；策略发送与 ack | 是 |
| review-20261213/20261213-mp-client.log | 2026-12-13 23:05 | 否 | 173 | 0.5.1 本地 ENet 客机；应用房主策略并收到开局广播 | 是 |
| review-20261213/run_p0_mgr.py | 2026-12-13 22:52 | 否 | 3.1 | Orobas/读档策略探针脚本 | 是 |

## 0.5.0
| 文件名 | 创建时间 | 是否清理 | 文件大小(KB) | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| review-20261213/20261213-startup-on.log | 2026-12-13 21:35 | 否 | 406 | 启用 CMI 的 0.111.1 真实 Steam 启动；56 补丁、自动识别 4；CMI 阶段约 185 ms | 是 |
| review-20261213/20261213-startup-off.log | 2026-12-13 21:35 | 否 | 397 | 禁用 CMI 的启动基线 | 是 |
| review-20261213/20261213-quit-on.log | 2026-12-13 21:52 | 否 | 407 | CMI 启用的 QuitProbe 关闭测量；调用退出到进程结束 2.912 秒 | 是 |
| review-20261213/20261213-quit-off.log | 2026-12-13 21:55 | 否 | 398 | CMI 禁用的关闭基线；3.409 秒 | 是 |
| review-20261213/20261213-p0-mgr.log | 2026-12-13 22:07 | 否 | 537 | MGR 当前构建定向探针；Orobas 泄漏 Koishi 的证据 | 是 |
| review-20261213/run_startup.py | 2026-12-13 21:30 | 否 | 3.7 | 启动 A/B 测量脚本 | 是 |
| review-20261213/run_quit.py | 2026-12-13 21:40 | 否 | 3.1 | 关闭测量脚本 | 是 |
| review-20261213/run_p0_mgr.py | 2026-12-13 22:00 | 否 | 2.9 | MGR 定向探针脚本 | 是 |
| review-20261213/QuitProbe/QuitProbe.cs | 2026-12-13 21:37 | 否 | 1.3 | 临时关闭探针源码 | 是 |
| review-20261213/QuitProbe/QuitProbe.csproj | 2026-12-13 21:37 | 否 | 1.7 | 临时关闭探针项目 | 是 |
| review-20261213/QuitProbe/mod_manifest.json | 2026-12-13 21:37 | 是 | 0.2 | 临时关闭探针清单 | 否 |
| 20261212-2042-111-mp-host.stdout | 2026-12-12 20:42 | 否 | 169.8 | 0.111.1 本地双实例房主；策略下发、ack、同 seed 开局；无 CMI 异常 | 是 |
| 20261212-2042-111-mp-host.stderr | 2026-12-12 20:42 | 是 | 0.1 | 房主 stderr；无头渲染 Invalid Task ID | 否 |
| 20261212-2042-111-mp-client.stdout | 2026-12-12 20:42 | 否 | 170.4 | 0.111.1 本地双实例客机；应用房主策略；同 seed 开局 | 是 |
| 20261212-2042-111-mp-client.stderr | 2026-12-12 20:42 | 是 | 0 | 客机 stderr；空 | 否 |
| 20261212-2042-111-mp-client-settings.json | 2026-12-12 20:42 | 否 | 0.3 | 客机策略后本地设置；仍为自动、多人关闭、手动空 | 是 |
| run-mp-pair.ps1 | 2026-12-12 20:40 | 否 | 1.9 | 双实例启动/资源采样脚本 | 是 |
| run-mp-host.ps1 | 2026-12-12 20:20 | 否 | 0.5 | 单实例房主启动脚本 | 是 |
| 20261212-0548-111-headless.stdout | 2026-12-12 05:48 | 否 | 318.2 | 0.5.0 审阅修复后 0.111.1 无头加载；56 补丁、0 失败、策略服务、页面注册、主菜单 | 是 |
| 20261212-0548-111-headless.stderr | 2026-12-12 05:48 | 是 | 108.7 | 同次 stderr；第三方模组既有输出 | 否 |
| 20261212-0548-111-headless.exit | 2026-12-12 05:48 | 是 | 0 | 脚本主动结束记录 | 否 |
| 20261212-0516-111-headless.stdout | 2026-12-12 05:16 | 否 | 318.2 | 0.5.0 0.111.1 无头加载：56 补丁、0 失败、策略服务就绪、设置页注册、主菜单 | 是 |
| 20261212-0516-111-headless.stderr | 2026-12-12 05:16 | 是 | 108.7 | 同次 stderr；含第三方模组既有输出 | 否 |
| 20261212-0516-111-headless.exit | 2026-12-12 05:16 | 是 | 0 | 脚本主动结束记录；未写退出码 | 否 |
| 20261212-0519-111-autoslay.stdout | 2026-12-12 05:19 | 否 | 318.8 | 临时 AutoSlayer 探针；90 秒只到主菜单，未开始跑局 | 是 |
| 20261212-0519-111-autoslay.stderr | 2026-12-12 05:19 | 是 | 124.1 | 同次 stderr；含第三方模组既有输出 | 否 |
| 20261212-0554-111-autoslay.stdout | 2026-12-12 05:54 | 否 | 318.8 | 临时 AutoSlayer 探针 180 秒；仍只到主菜单，未开始跑局 | 是 |
| 20261212-0554-111-autoslay.stderr | 2026-12-12 05:54 | 是 | 124.1 | 同次 stderr | 否 |
| 20261212-0626-111-single.stdout | 2026-12-12 06:26 | 否 | 490.6 | 0.111.1 单机 AutoSlayer：静默角色，第一幕 17 层、第二幕 6 层；CMI 隔离生效；4 分钟主动结束 | 是 |
| 20261212-0626-111-single.stderr | 2026-12-12 06:26 | 是 | 191.3 | 同次 stderr；第三方模组既有输出 | 否 |
| 20261212-0626-111-single.autoslay.log | 2026-12-12 06:26 | 否 | 65.6 | AutoSlay 独立日志；开局、房间、战斗与奖励 | 是 |
| run-f14-111.ps1 | 2026-12-12 06:20 | 否 | 0.8 | 延迟 AutoSlayer 触发器启动脚本 | 是 |
| run-autoslay-111.ps1 | 2026-12-12 05:19 | 否 | 0.8 | 临时 AutoSlayer 启动与 90 秒结束脚本 | 是 |

## 0.4.0

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| 20261212-0333-115-headless.stdout | 2026-12-12 03:35 | 否 | 362.5 | 0.4.0 首轮 0.115.0 无头加载；54 补丁、0 失败、设置页注册；启动未查询 | 是 |
| 20261212-0333-115-headless.stderr | 2026-12-12 03:35 | 是 | 78 | 同次 stderr；含其他模组既有错误 | 否 |
| 20261212-0333-115-headless.game.log | 2026-12-12 03:35 | 否 | 435 | 同次 Godot 日志；CMI 主菜单就绪、无 UGC 查询 | 是 |
| 20261212-0336-115-query.stdout | 2026-12-12 03:37 | 否 | 362.7 | 0.4.0 查询探针（版本号仍 0.3.7）；43 个工坊 ID、42 个标题、`zhs->schinese` | 是 |
| 20261212-0336-115-query.stderr | 2026-12-12 03:37 | 是 | 78 | 同次 stderr；含其他模组既有错误 | 否 |
| 20261212-0336-115-query.game.log | 2026-12-12 03:37 | 否 | 436 | 同次 Godot 日志；查询 start/complete | 是 |
| 20261212-0338-115-final-load.stdout | 2026-12-12 03:39 | 否 | 362.2 | 最终 0.4.0（0.111 构建 DLL）在 0.115.0 加载；54 补丁、0 失败；无启动查询 | 是 |
| 20261212-0338-115-final-load.stderr | 2026-12-12 03:39 | 是 | 79 | 同次 stderr；含其他模组既有错误 | 否 |
| 20261212-0338-115-final-load.game.log | 2026-12-12 03:39 | 否 | 436 | 同次 Godot 日志；主菜单就绪；无 `[workshop]` 查询启动 | 是 |
| run-111-load.ps1 | 2026-12-12 03:51 | 否 | 1.3 | 0.111.1 无头加载脚本;启动后轮询主菜单就绪,再主动结束;修复绝对路径 | 是 |
| 20261212-0352-111-runtime.stdout | 2026-12-12 03:53 | 否 | 302.5 | 0.111.1 无头加载:52 补丁、0 失败、57 模组、3 个角色模组、页面注册、启动未查询 | 是 |
| 20261212-0352-111-runtime.stdout.stderr | 2026-12-12 03:53 | 是 | 132.1 | 同次 stderr;含第三方模组既有输出 | 否 |
| 20261212-0352-111-runtime.exit | 2026-12-12 03:53 | 是 | 0 | 主动结束记录;脚本未写入退出码 | 否 |

## 0.3.7

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| 20261212-0010-111-ui-hint.stdout | 2026-12-12 03:09 | 否 | 422 | 0.111.1 无头：0.3.7.0、52 补丁、本地化 51 条、页面注册；视觉未验证 | 是 |

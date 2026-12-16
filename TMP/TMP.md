# 临时文件登记

- 建立时间：2026-11-17 02:16
- 覆盖版本：0.3.7、0.4.0、0.5.0、0.5.1、0.5.2、0.5.3、0.5.4、0.5.5、0.5.6、0.5.7。0.0.0 至 0.3.6 见 [001-临时文件登记.md](001-临时文件登记.md)。
- 说明：版本表路径相对 `TMP/<version>/`；文件大小单位为 KB。

## 0.5.7

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| runtime111-20261217/build/（目录） | 2026-12-17 01:22 | 否 | 893.5 | 0.111.1 复验的当前候选两轮重建、对照候选、状态探针、构建日志与首次编译失败日志 | 是 |
| runtime111-20261217/state-runs/runtime111-057-state-1/（目录） | 2026-12-17 01:26 | 否 | 349596.0 | 0.111.1 状态探针的隔离 APPDATA 副本与移出的候选、探针备份；按目录登记 | 是 |
| runtime111-20261217/enet-runs/runtime111-057-late-1/（目录） | 2026-12-17 01:27 | 否 | 348293.3 | 0.111.1 三进程本地 ENet 的隔离 APPDATA 与移出的候选、探针备份；按目录登记 | 是 |
| build/（目录） | 2026-12-16 21:33 | 是 | 1086.4 | 中间候选、初版探针与构建日志；验证后被 final-20261216 取代 | 否 |
| final-20261216/（目录） | 2026-12-16 22:45 | 是 | 667.0 | 提交 `57ce337` 后最终 `candidate-115`/`candidate-111`、最终探针和构建日志；哈希见 071-R | 是 |
| state-runs/（目录） | 2026-12-16 22:29 | 是 | 699200.8 | 0.5.7 状态探针隔离 APPDATA 副本与备份；含最终 verified-057-state-1 | 是 |
| scenario-runs/（目录） | 2026-12-16 22:44 | 是 | 6348070.9 | 真实内置大厅全部运行副本；含本轮四次 followup 运行；摘要见 8.TEST/0.5.7/followup-20261217 | 是 |
| loss-runs/（目录） | 2026-12-16 22:49 | 是 | 1742676.9 | UDP 丢包轮隔离 APPDATA 与备份；含最终 verified-057-loss-1 | 是 |
| rejoin-runs/（目录） | 2026-12-16 22:51 | 是 | 2087372.6 | 强杀/rejoin 测试 APPDATA 与备份；含最终 verified-057-rejoin-1 | 是 |
| pre-final-trials/（目录） | 2026-12-16 22:56 | 是 | 1369.8 | 开发期失败/修正轨迹摘要、提交前构建摘要及旧日志；不作为最终通过证据 | 是 |
| final-smoke-1.out、final-reload-1.out、scenario-reload-1.out（文件组） | 2026-12-16 22:42 | 是 | 68.9 | 提交前构建轮驱动控制台输出；保留为追溯 | 否 |
| verified-smoke-1.out、verified-reload-1.out、verified-state-1.out（文件组） | 2026-12-16 22:44 | 是 | 44.3 | 提交后最终状态/真实新建/读档驱动控制台输出；摘要文件已入 8.TEST/0.5.7 | 是 |
| followup-20261217/（目录） | 2026-12-17 00:31 | 是 | 115.1 | 本轮池审计探针构建输出、驱动输出与临时记录 | 否 |
| followup-owned-use-1.driver.out | 2026-12-17 00:26 | 是 | 23.1 | 实际使用轮驱动控制台输出 | 否 |

## 0.5.6

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| build/（目录） | 2026-12-16 20:17 | 是 | 623.5 | 最终 0.5.6 的两份候选、0.111.1 引用探针及 3 个构建日志；0 错误、0 警告 | 是 |
| state-runs/056-cross-probe-1/（目录） | 2026-12-16 20:18 | 是 | 349579.8 | 0.111.1 隔离 APPDATA 与备份；29/30，夹具找不到模组事件 | 否 |
| state-runs/056-cross-probe-2/（目录） | 2026-12-16 20:21 | 是 | 349581.4 | 0.111.1 隔离 APPDATA 与备份；29/30，夹具重复克隆可变章节 | 否 |
| state-runs/056-cross-probe-3/（目录） | 2026-12-16 20:22 | 是 | 349581.5 | 0.111.1 隔离 APPDATA 与备份；临时跨版本候选 30/185 通过 | 是 |
| state-runs/056-111-probe-1/（目录） | 2026-12-16 20:23 | 是 | 349581.4 | 0.111.1 隔离 APPDATA 与备份；临时 0.111 引用候选 30/185 通过 | 是 |
| state-runs/056-final-cross-probe-1/（目录） | 2026-12-16 20:30 | 是 | 349599.6 | 最终提交后 0.115.0 引用候选在 0.111.1 的隔离 APPDATA 与备份；30/185 通过 | 是 |
| state-runs/056-final-111-probe-1/（目录） | 2026-12-16 20:31 | 是 | 349587.5 | 最终提交后 0.111.1 引用候选在 0.111.1 的隔离 APPDATA 与备份；30/185 通过 | 是 |
| enet-runs/056-cross-late-join-1/（目录） | 2026-12-16 20:24 | 是 | 348284.9 | 临时跨版本候选三进程 ENet 的隔离 APPDATA 与备份；11 项通过 | 否 |
| enet-runs/056-final-cross-late-join-1/（目录） | 2026-12-16 20:32 | 是 | 347921.9 | 最终跨版本候选三进程 ENet 的隔离 APPDATA 与备份；11 项通过 | 是 |

## 0.5.5

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| rt111-20261216/（目录） | 2026-12-16 20:00 | 是 | 117.2 | 用留存 0.111.1/0.111.0 兼容引用构建的 0.5.5 状态探针与日志；供 0.111.1 实测 | 是 |
| state-runs/111-probe-1/（目录） | 2026-12-16 20:01 | 是 | 349583.9 | 0.111.1 隔离 APPDATA 与备份；0.5.5 candidate-111 29/178 通过 | 是 |
| state-runs/111-cross-probe-1/（目录） | 2026-12-16 20:07 | 是 | 349571.9 | 0.111.1 隔离 APPDATA 与备份；0.5.5 candidate-115 28/29，缺四参数断开方法 | 是 |
| enet-runs/111-late-join-1/（目录） | 2026-12-16 20:03 | 是 | 347905.8 | 0.111.1 三进程 ENet 隔离 APPDATA 与备份；0.5.5 candidate-111 11 项通过 | 是 |
| build-main/（目录） | 2026-12-16 06:56 | 是 | 611.1 | 迭代候选、0.111.1 引用候选、状态探针输出与构建日志；最终版已被 final-20261216 取代 | 否 |
| game-decompiled/（目录） | 2026-12-16 06:29 | 是 | 221.6 | 0.115.0 `NetMessageBus`、`NetHostGameService`、`NetClientGameService` 反编译；核对接收线程与缓冲 | 是 |
| game-full/（目录） | 2026-12-16 06:32 | 是 | 20308.6 | 0.115.0 全量反编译单文件；定位所有 `NetService.Update()` 调用点 | 是 |
| sidecar-decompiled/（目录） | 2026-12-16 06:27 | 是 | 136.7 | RitsuLib 0.6.23 类型消息注册、接收管线、会话管理与主循环调度反编译 | 是 |
| probe-check/（目录） | 2026-12-16 06:56 | 是 | 119.9 | 状态探针类型与接线测试的中间构建输出 | 否 |
| state-runs/probe-1/（目录） | 2026-12-16 06:57 | 是 | 349565.3 | 首轮隔离 APPDATA 与临时进程备份；13/24，夹具默认 schema 错 | 否 |
| state-runs/probe-2/（目录） | 2026-12-16 06:59 | 是 | 349567 | 第二轮 APPDATA 与备份；22/24，两个夹具错误 | 否 |
| state-runs/probe-3/（目录） | 2026-12-16 07:01 | 是 | 349569.5 | 第三轮 APPDATA 与备份；24/0，版本提升前逻辑候选 | 否 |
| state-runs/probe-4/（目录） | 2026-12-16 07:09 | 是 | 349570.1 | 第四轮 APPDATA 与备份；0.5.5 候选 24/0 | 否 |
| state-runs/probe-5/（目录） | 2026-12-16 07:43 | 是 | 349588.4 | 第五轮 APPDATA 与备份；28/29，暴露真实 ChangeCharacter 重试目标错误 | 否 |
| state-runs/probe-6/（目录） | 2026-12-16 07:46 | 是 | 349588.6 | 第六轮 APPDATA 与备份；28/29 且进程超时，失败过程保留 | 否 |
| state-runs/probe-7/（目录） | 2026-12-16 07:52 | 是 | 349587.7 | 第七轮 APPDATA 与备份；修正后 29/0 | 否 |
| state-runs/final-probe-1/（目录） | 2026-12-16 07:57 | 是 | 349589.4 | 最终 0.5.5 候选隔离 APPDATA 与临时进程备份；29/0、178 断言 | 否 |
| enet-runs/late-join-1/（目录） | 2026-12-16 07:03 | 是 | 348345.4 | 首轮三进程本地 ENet APPDATA 与备份；9 项条件通过 | 否 |
| enet-runs/late-join-2/（目录） | 2026-12-16 07:11 | 是 | 347641 | 第二轮三进程 ENet APPDATA 与备份；11 项条件通过 | 否 |
| enet-runs/final-late-join-1/（目录） | 2026-12-16 08:01 | 是 | 347641.7 | 最终 0.5.5 候选三进程 ENet APPDATA 与备份；11 项条件通过 | 否 |
| final-20261216/build/candidate-111/（目录） | 2026-12-16 07:57 | 是 | 244.9 | 最终留存 0.111.1 引用编译候选；仅编译，未运行 | 是 |
| final-20261216/build/candidate-115/（目录） | 2026-12-16 07:57 | 是 | 244.9 | 最终 0.115.0 引用运行候选 DLL 与构建输出 | 是 |
| final-20261216/build/state-probe/（目录） | 2026-12-16 07:57 | 是 | 116.9 | 最终状态探针 DLL 与构建输出 | 是 |
| final-20261216/build/candidate-111.log | 2026-12-16 07:57 | 是 | 0.5 | 最终 0.111.1 引用构建日志；0 错误、0 警告 | 是 |
| final-20261216/build/candidate-115.log | 2026-12-16 07:57 | 是 | 0.5 | 最终 0.115.0 引用构建日志；0 错误、0 警告 | 是 |
| final-20261216/build/state-probe.log | 2026-12-16 07:57 | 是 | 0.3 | 最终状态探针构建日志；0 错误、0 警告 | 是 |
| build-proto-1.log | 2026-12-16 06:51 | 是 | 2.6 | 首次编译日志；4 个 `Environment` 类型歧义错误，不计为候选 | 否 |
| build-proto-2.log | 2026-12-16 06:51 | 是 | 0.4 | 首次修正后编译；0 错误、0 警告（版本号未升） | 否 |
| build-proto-3.log | 2026-12-16 06:55 | 是 | 0.4 | 局末/房主会话修正后的源码编译；0 错误、0 警告（版本号未升） | 否 |
| game-full-decompile.log | 2026-12-16 06:32 | 是 | 0 | 全量反编译命令输出；空 | 否 |
| probe-build-1.log | 2026-12-16 06:56 | 是 | 0.4 | 探针首次构建；0 错误、0 警告 | 否 |
| review-fix-build-1.log | 2026-12-16 07:42 | 是 | 0.4 | 独立审阅修正后的中间编译；0 错误、0 警告 | 否 |

## 0.5.4

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| build-20261216/compile-115/（目录） | 2026-12-16 02:30 | 是 | 213.2 | 首次编译候选协议改动的 4 个输出；用于迭代检查 | 是 |
| build-20261216/candidate-115/（目录） | 2026-12-16 03:01 | 是 | 214.4 | 0.115.0 引用候选输出；供探针加载与本地 ENet 使用 | 是 |
| build-20261216/candidate-111/（目录） | 2026-12-16 03:02 | 是 | 214.4 | 留存 0.111.1 引用编译输出；仅用于编译检查 | 是 |
| build-20261216/state-probe/（目录） | 2026-12-16 03:01 | 是 | 65.9 | MultiplayerStateProbe 输出；供后续状态探针使用 | 是 |
| build-20261216/sts2-ref-111/（目录） | 2026-12-16 03:02 | 是 | 17662.5 | 留存 0.111.1 sts2.dll 与当前 Harmony/Godot/Steamworks 支持程序集副本；仅编译引用 | 是 |
| build-20261216/compile-1.log | 2026-12-16 02:24 | 是 | 0.3 | 首次协议改动编译日志；0 错误 0 警告 | 是 |
| build-20261216/compile-2.log | 2026-12-16 02:30 | 是 | 0.3 | 复核修正后编译日志；0 错误 0 警告 | 是 |
| build-20261216/candidate-build.log | 2026-12-16 03:01 | 是 | 0.3 | 最终 0.115.0 引用构建日志；0 错误 0 警告 | 是 |
| build-20261216/candidate-111-build.log | 2026-12-16 03:02 | 是 | 0.3 | 最终 0.111.1 引用构建日志；0 错误 0 警告 | 是 |
| build-20261216/state-probe-build.log | 2026-12-16 03:01 | 是 | 0.2 | 最终状态探针构建日志；0 错误 0 警告 | 是 |
| state-runs/state-1/（目录） | 2026-12-16 02:43 | 是 | 349224.2 | 状态探针首轮 APPDATA 副本与自建临时模组备份；3,769 文件；别名文件名错误，候选未加载，超时 240.739 秒 | 是 |
| state-runs/state-2/（目录） | 2026-12-16 02:45 | 是 | 349469.6 | 状态探针第二轮 APPDATA 副本与备份；3,769 文件；较前候选 9/0 PASS，49.343 秒 | 是 |
| state-runs/state-3/（目录） | 2026-12-16 02:53 | 是 | 349483.7 | 状态探针第三轮 APPDATA 副本与备份；3,769 文件；较前候选 9/0 PASS，52.153 秒 | 是 |
| state-runs/state-4/（目录） | 2026-12-16 03:02 | 是 | 349483.7 | 最终候选状态探针 APPDATA 副本与备份；3,769 文件；9/0、61 断言 PASS，48.432 秒 | 是 |
| enet-runs/late-join-1/（目录） | 2026-12-16 02:56 | 是 | 348704.8 | 首次 ENet 晚加入 APPDATA 副本与 failed-driver 临时模组备份；3,771 文件；驱动文本/字节流错误，未进入场景 | 是 |
| enet-runs/late-join-2/（目录） | 2026-12-16 02:59 | 是 | 348277.6 | 较前候选 ENet 晚加入 APPDATA 副本与备份；三进程运行使用 | 是 |
| enet-runs/late-join-3/（目录） | 2026-12-16 03:06 | 是 | 348277.8 | 最终候选 ENet 晚加入 APPDATA 副本与备份；三进程运行使用 | 是 |
| decompile-f05-f08/（目录） | 2026-12-16 04:13 | 是 | 14.6 | CardPoolModel、UnlockState、CardMultiplayerConstraint 的只读反编译摘录；用于核对 F-08 未过滤基线与约束；3 个文件 | 是 |
| followup-20261216/build/candidate-115/（目录） | 2026-12-16 04:18 | 是 | 217.7 | 0.115.0 引用最终候选输出；供探针与本地 ENet 使用 | 是 |
| followup-20261216/build/candidate-111/（目录） | 2026-12-16 04:30 | 是 | 217.7 | 留存 0.111.1 引用编译输出；仅用于编译检查 | 是 |
| followup-20261216/build/state-probe/（目录） | 2026-12-16 04:27 | 是 | 83.7 | 持久探针最终输出；供状态与并发探针加载 | 是 |
| followup-20261216/build/candidate-115.log | 2026-12-16 04:18 | 是 | 0.5 | 0.115.0 引用候选构建日志；0 错误 0 警告 | 是 |
| followup-20261216/build/candidate-111.log | 2026-12-16 04:30 | 是 | 0.4 | 0.111.1 引用编译日志；0 错误 0 警告 | 是 |
| followup-20261216/build/state-probe.log | 2026-12-16 04:22 | 是 | 4.3 | 首次探针编译失败原始日志；`Godot.Environment`/`System.Environment` 名称冲突 | 是 |
| followup-20261216/build/state-probe-build-1.log | 2026-12-16 04:22 | 是 | 4.3 | 首次探针编译失败日志副本 | 否 |
| followup-20261216/build/state-probe-build-2.log | 2026-12-16 04:23 | 是 | 0.3 | 去掉多余 using 后探针编译通过日志；0 错误 0 警告 | 是 |
| followup-20261216/build/state-probe-build-3.log | 2026-12-16 04:27 | 是 | 0.3 | 修正 F05 夹具并提前安装卡池补丁后的最终探针构建；0 错误 0 警告 | 是 |
| followup-runs/probe-1/（目录） | 2026-12-16 04:25 | 是 | 349504.4 | 持久探针首轮 APPDATA 副本与备份；3,769 文件；3 个夹具失败，不计产品结果 | 是 |
| followup-runs/probe-2/（目录） | 2026-12-16 04:29 | 是 | 349513.9 | 持久探针最终轮 APPDATA 副本与备份；3,769 文件；15/0、99 断言 PASS，53.199 秒 | 是 |
| enet-runs/late-join-4/（目录） | 2026-12-16 04:37 | 是 | 347951.7 | ENet 晚加入 APPDATA 副本与备份；3,773 文件；驱动只认旧文案而超时，功能日志显示旧 ACK 已按序号忽略 | 是 |
| enet-runs/late-join-5/（目录） | 2026-12-16 04:41 | 是 | 348364.4 | ENet 晚加入最终 APPDATA 副本与备份；三进程运行使用 | 是 |
| final-20261216/build/candidate-115/（目录） | 2026-12-16 05:36 | 否 | 217.8 | 最终 0.115.0 引用候选构建输出；4 文件；供最终持久探针加载 | 是 |
| final-20261216/build/candidate-111/（目录） | 2026-12-16 05:36 | 否 | 217.8 | 最终留存 0.111.1 引用编译输出；4 文件；仅用于编译检查 | 是 |
| final-20261216/build/state-probe/（目录） | 2026-12-16 05:28 | 否 | 86.0 | 含 F-12 场景的持久探针构建输出；4 文件；供真实游戏运行 | 是 |
| final-20261216/build/candidate-115.log | 2026-12-16 05:36 | 否 | 0.5 | 最终 0.115.0 引用候选构建日志；0 错误、0 警告；版本核对通过 | 是 |
| final-20261216/build/candidate-111.log | 2026-12-16 05:36 | 否 | 0.5 | 最终留存 0.111.1 引用编译日志；0 错误、0 警告；版本核对通过 | 是 |
| final-20261216/build/state-probe-build.log | 2026-12-16 05:28 | 否 | 0.3 | 最终持久探针构建日志；0 错误、0 警告 | 是 |
| final-20261216/build/preflight-115.log | 2026-12-16 05:26 | 否 | 0.5 | 源码提交前的 0.115.0 引用预检构建日志；0 错误、0 警告 | 是 |
| final-20261216/build/negative-version-check.log | 2026-12-16 05:27 | 否 | 0.2 | 覆盖 FileVersion 后的门禁反例日志；目标失败 | 是 |
| final-20261216/gate-fixtures/installed-newer/mod_manifest.json | 2026-12-16 05:27 | 否 | 0.0 | 假定的 RitsuLib 0.6.24 已安装清单；仅用于验证高版本硬门禁 | 是 |
| final-20261216/gate-fixtures/without-fail-on-newer.log | 2026-12-16 05:27 | 否 | 0.2 | 版本检查脚本未加 -FailOnNewer 的对照输出；仅警告 | 是 |
| final-20261216/gate-fixtures/with-fail-on-newer.log | 2026-12-16 05:27 | 否 | 0.2 | 版本检查脚本加入 -FailOnNewer 的反例输出；退出码 1 | 是 |
| final-runs/（目录） | 2026-12-16 05:28 | 是 | 699037.1 | final-probe-1/2 的 APPDATA 副本与临时模组备份；7,538 文件 | 否 |
| final-20261216/obj-115/（目录） | 2026-12-16 05:26 | 是 | 38.6 | 自定义中间目录构建冲突时的临时文件；15 文件 | 否 |
| final-20261216/ref-111/（目录） | 2026-12-16 05:36 | 是 | 17662.5 | 留存 0.111.1 sts2.dll 与当前支持程序集副本；4 文件 | 否 |

## 0.5.3

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| fault-build/（目录） | 2026-12-15 21:09 | 是 | 135 | RQ-012 FaultInjectionProbe 的最终构建 bin/obj | 是 |
| appdata-fault-115-1/（目录） | 2026-12-15 20:48 | 是 | 347728 | 旧 0.5.2 首轮诊断用 APPDATA 副本；未禁用 Loadout | 否 |
| appdata-fault-115-2-cards/（目录） | 2026-12-15 21:00 | 是 | 347620 | 卡片套件迭代用 APPDATA 副本；禁用 Loadout | 否 |
| appdata-fault-115-3-noncards/（目录） | 2026-12-15 21:04 | 是 | 346661 | 非卡牌迭代用 APPDATA 副本；Loadout 卡住主线程，测试超时结束 | 否 |
| appdata-fault-115-4-cards/（目录） | 2026-12-15 21:15 | 是 | 347585 | 0.5.3 升版前修复候选的卡片轮 APPDATA 副本 | 否 |
| appdata-fault-115-4-noncards/（目录） | 2026-12-15 21:12 | 是 | 347635 | 同候选的非卡牌轮 APPDATA 副本 | 否 |
| appdata-fault-115-5-cards/（目录） | 2026-12-15 21:26 | 是 | 347588 | 最终 0.5.3 DLL 卡片轮 APPDATA 副本 | 否 |
| appdata-fault-115-5-noncards/（目录） | 2026-12-15 21:23 | 是 | 347629 | 最终 0.5.3 DLL 非卡牌轮 APPDATA 副本 | 否 |
| build111-053/（目录） | 2026-12-15 21:18 | 是 | 27 | 使用自定义输出路径对照 0.111.1 构建的失败中间产物；obj 冲突 | 否 |
| final-053-115/（目录） | 2026-12-15 21:19 | 是 | 156 | 0.115.0 引用本地构建输出；用于候选对照 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-1/（目录） | 2026-12-15 20:44 | 是 | 32 | 首轮探针 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-2-cards/（目录） | 2026-12-15 20:57 | 是 | 35 | 卡片套件迭代探针 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-3-noncards/（目录） | 2026-12-15 21:01 | 是 | 34 | 非卡牌迭代探针；进程被驱动结束 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-4-cards/（目录） | 2026-12-15 21:12 | 是 | 35 | 候选卡片轮探针 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-4-noncards/（目录） | 2026-12-15 21:09 | 是 | 35 | 候选非卡牌轮探针 | 否 |
| game-mod-backup/FaultInjectionProbe-after-115-5-cards/（目录） | 2026-12-15 21:23 | 是 | 35 | 最终 0.5.3 卡片轮探针 | 是 |
| game-mod-backup/FaultInjectionProbe-after-115-5-noncards/（目录） | 2026-12-15 21:20 | 是 | 35 | 最终 0.5.3 非卡牌轮探针 | 是 |
| game-mod-backup/CharacterModIsolation-before-rq012-fix/（目录） | 2026-12-15 20:57 | 是 | 158 | 旧 0.5.2 DLL 与清单备份；本地构建修复前回退副本 | 是 |
| build-FaultInjectionProbe.log | 2026-12-15 20:43 | 是 | 0.4 | 探针首次构建失败记录（Environment/UiHelper 两处编译错误） | 否 |
| build-FaultInjectionProbe-2.log | 2026-12-15 20:56 | 是 | 0.3 | 探针第二版构建 | 否 |
| build-FaultInjectionProbe-3.log | 2026-12-15 21:01 | 是 | 0.3 | 探针移除冗余清空判定后的构建 | 否 |
| build-FaultInjectionProbe-4.log | 2026-12-15 21:09 | 是 | 0.3 | 探针最终版构建 | 是 |
| build-cmi-rq012-fix.log | 2026-12-15 20:53 | 是 | 0.7 | 修复后、升版前的中间构建 | 否 |
| build-cmi-0.5.3.log | 2026-12-15 21:18 | 是 | 0.5 | 0.5.3 最终构建（0.115.0 引用）；RitsuLib 0.6.23 与下限一致 | 是 |
| build-cmi-0.5.3-final.log | 2026-12-15 21:42 | 是 | 0.4 | 从恢复后的最终源码重编；0.111.1 引用；核对包与部署副本字节一致 | 是 |
| build-cmi-0.5.3-against-111.log | 2026-12-15 21:18 | 是 | 9.4 | 0.111.1 对照构建首次失败：自定义 obj 未排除旧 obj，重复程序集特性 | 否 |
| build-cmi-0.5.3-against-111-retry.log | 2026-12-15 21:19 | 是 | 0.4 | 0.111.1 对照构建重试 | 是 |
| fault-diag/stall-115-3-clrstack.txt | 2026-12-15 21:08 | 是 | 5.8 | 停滞进程主线程栈文本；位于 NLoadoutPanelButton.UpdateRainbowColor | 是 |
| fault-diag/stall-115-3.dmp | 2026-12-15 21:08 | 是 | 9711929 | 约 9.5 GB 的 dotnet-dump 全内存转储；仅本机诊断，严禁上传 | 是 |
| review-20261215/appdata-review/（目录） | 2026-12-15 23:48 | 否 | 347547.8 | 0.5.3 审阅独立测试 APPDATA 副本（来自既有测试副本，含 3763 个文件） | 是 |
| review-20261215/fault-build/（目录） | 2026-12-16 00:22 | 否 | 136.2 | 从受跟踪 FaultInjectionProbe 源码重建的探针 bin/obj 与构建日志；测试后未在游戏 mods 留下副本 | 是 |
| review-20261215/game-mod-backup/FaultInjectionProbe-after-review115-noncards-1/（目录） | 2026-12-16 00:22 | 否 | 34.8 | DEFECT 非卡牌复测探针 | 是 |
| review-20261215/game-mod-backup/FaultInjectionProbe-after-review115-cards-1/（目录） | 2026-12-16 00:25 | 否 | 34.8 | DEFECT 卡牌复测探针 | 是 |
| review-20261215/game-mod-backup/FaultInjectionProbe-after-review115-mgr-noncards-1/（目录） | 2026-12-16 00:28 | 否 | 34.8 | MGR 补充复测探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-on-r1/（目录） | 2026-12-16 00:04 | 否 | 6.2 | 启用 CMI 正常关闭 r1 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-on-r2/（目录） | 2026-12-16 00:10 | 否 | 6.2 | 启用 CMI 正常关闭 r2 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-on-r3/（目录） | 2026-12-16 00:12 | 否 | 6.2 | 启用 CMI 关闭 r3 探针（该轮因无关 Loadout 停滞剔除） | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-on-r4/（目录） | 2026-12-16 00:19 | 否 | 6.2 | 启用 CMI 正常关闭补测 r4 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-off-r1/（目录） | 2026-12-16 00:06 | 否 | 6.2 | 禁用 CMI 正常关闭 r1 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-off-r2/（目录） | 2026-12-16 00:08 | 否 | 6.2 | 禁用 CMI 正常关闭 r2 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-quit-off-r3/（目录） | 2026-12-16 00:17 | 否 | 6.2 | 禁用 CMI 正常关闭 r3 探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-mod_manifest.json/（目录） | 2026-12-16 00:01 | 否 | 6.2 | 驱动变量遮蔽前的首个成功关闭轮探针 | 是 |
| review-20261215/game-mod-backup/QuitProbe-after-failed-deploybug/（目录） | 2026-12-16 00:03 | 否 | 6.2 | 驱动故障后残留探针的归档 | 是 |
| review-20261216-build/build-115/（目录） | 2026-12-16 00:21 | 否 | 205.5 | 用当前 0.115.0 引用独立复建 0.5.3 的输出 | 是 |
| review-20261216-build/build-111/（目录） | 2026-12-16 00:22 | 否 | 205.5 | 用留存 0.111.1 引用独立复建 0.5.3 的输出 | 是 |
| review-20261216-build/build-repro/（目录） | 2026-12-16 00:21 | 否 | 205.5 | 0.115 引用下指定原 SourceRevisionId 的复建对照 | 是 |
| review-20261216-build/build-111-repro/（目录） | 2026-12-16 00:22 | 否 | 205.5 | 0.111.1 引用下指定原 SourceRevisionId 的复建对照 | 是 |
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
| fix-20261216/decompiled/StartRunLobbyPlayer.cs | 2026-12-16 02:04 | 否 | 0.1 | ilspy 命名空间查询失败输出 | 否 |
| fix-20261216/decompiled/LoadRunLobbyPlayer.cs | 2026-12-16 02:04 | 否 | 0.1 | ilspy 命名空间查询失败输出 | 否 |
| fix-20261216/decompiled/ModManager.cs | 2026-12-16 02:36 | 否 | 48.6 | 0.115.0 ModManager 反编译；确认测试别名文件命名与加载行为 | 是 |

## 0.5.2

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| build-P0Probe-111.log | 2026-12-14 18:17 | 否 | 3.4 | 0.111.1 P0Probe 构建；0 错误、5 个可空警告 | 是 |
| P0Probe-111/（目录） | 2026-12-14 18:17 | 否 | 98 | 0.111.1 P0Probe 构建产物 | 是 |
| appdata-111-load/（目录） | 2026-12-14 18:20 | 是 | 58368 | 0.111.1 加载测试 APPDATA 副本 | 否 |
| appdata-111-probe/（目录） | 2026-12-14 18:26 | 是 | 58368 | 0.111.1 手动 MGR 测试 APPDATA 副本 | 否 |
| appdata-111-auto/（目录） | 2026-12-14 18:28 | 是 | 57344 | 0.111.1 自动 MGR 测试 APPDATA 副本 | 否 |
| appdata-111-auto-vanilla/（目录） | 2026-12-14 18:30 | 是 | 58368 | 首次原版局测试 APPDATA 副本；启动停滞 | 否 |
| appdata-111-auto-vanilla2/（目录） | 2026-12-14 18:50 | 是 | 57344 | 原版摄政测试 APPDATA 副本 | 否 |
| game-mod-backup/P0Probe-111-used/（目录） | 2026-12-14 18:51 | 否 | 98 | 0.111.1 测试用 P0Probe | 是 |
| build-111-ritsu0622.log | 2026-12-14 16:54 | 否 | 0.4 | 0.111.1 参考程序集 + RitsuLib 0.6.22 构建 | 是 |
| ref-111-ritsu0622/（目录） | 2026-12-14 16:54 | 否 | 18432 | 构建引用：0.111.1 sts2 + 0.115 GodotSharp/Harmony/Steamworks | 是 |
| ritsu0622-out/（目录） | 2026-12-14 16:54 | 否 | 157.5 | 0.6.22 重构建 DLL 暂存 | 否 |
| package-0622/（目录） | 2026-12-14 17:05 | 否 | 1279 | 新候选包四文件；manifest 0.6.22 | 是 |
| package-0622/extracted/（目录） | 2026-12-14 17:05 | 否 | 1279 | 新包解压校验副本；DLL/manifest 比对通过 | 是 |
| CharacterModIsolation-0.5.2-pre-0622.zip | 2026-12-14 17:05 | 否 | 1286 | 0.6.21 旧候选包备份 | 是 |
| game-mod-backup/P0Probe-used-0622/（目录） | 2026-12-14 17:03 | 否 | 98 | 0.115 内容探针临时测试模组 | 是 |
| build-111/final.log | 2026-12-14 01:54 | 否 | 1 | 0.111.1 0.5.2 构建；0 错误、0 警告；历史 | 是 |
| build-115/build.log | 2026-12-14 01:54 | 否 | 1 | 0.115.0 0.5.2 编译；0 错误、0 警告；历史 | 是 |
| build-111/review-fix.log | 2026-12-14 04:51 | 否 | 0.5 | 0.111.1 0.5.2 复核后构建 | 是 |
| build-115/review-fix.log | 2026-12-14 04:51 | 否 | 0.4 | 0.115.0 0.5.2 复核后编译 | 是 |
| state-test.stdout | 2026-12-14 04:16 | 否 | 160.5 | 第一轮状态测试 | 否 |
| state-test2.stdout | 2026-12-14 04:17 | 否 | 159.9 | 0.111.1 旧版状态测试：单个旧策略哈希 | 否 |
| state-test3.stdout | 2026-12-14 04:43 | 否 | 160.6 | 0.111.1 状态测试：两个旧哈希；guard/hash-chain 前 | 否 |
| state-test4.stdout | 2026-12-14 04:45 | 否 | 160.8 | 0.111.1 状态测试：guard、hash-chain、两个旧 ack、当前 ack | 是 |
| review-appdata/（目录） | 2026-12-14 04:35 | 是 | 3072000 | 0.5.2 测试 APPDATA 副本；日志另存 preserved-logs/ | 否 |
| test-appdata/（目录） | 2026-12-14 04:35 | 是 | 1400000 | 0.5.2 测试 APPDATA 副本；日志另存 preserved-logs/ | 否 |
| state-test-appdata/（目录） | 2026-12-14 04:35 | 是 | 337000 | 0.5.2 单进程状态测试 APPDATA；日志另存 | 否 |
| preserved-logs/（目录） | 2026-12-14 05:33 | 否 | 51600 | 从测试 APPDATA 保留的 .log 与兼容报告；供追溯 | 是 |
| test-build/（目录） | 2026-12-14 04:35 | 否 | 98 | 0.5.2 测试构建目录；未入库 | 否 |
| game-mod-backup/（目录） | 2026-12-14 05:05 | 否 | 65000 | P0Probe、MPTestProbe、RitsuLibLocalTest 与 P0Probe-115 备份 | 否 |
| matrix/（目录） | 2026-12-14 06:05 | 否 | 15 | 0.115 测试设置变体与 CMI 总开关配置；日志在 8.TEST | 是 |
| game-mod-backup/MPTestProbe-after-tests/（目录） | 2026-12-14 06:59 | 否 | 20.8 | MPTestProbe 测试备份 | 是 |
| game-mod-backup/P0Probe-115-after-tests/（目录） | 2026-12-14 06:03 | 否 | 97.3 | P0Probe-115 测试备份 | 是 |
| game-mod-backup/QuitProbe-after-tests/（目录） | 2026-12-14 06:50 | 否 | 6.2 | QuitProbe 测试备份 | 是 |
| game-mod-backup/STS2-RitsuLib-local-after-tests/（目录） | 2026-12-14 07:10 | 否 | 62932.1 | 本地 RitsuLib 0.6.21 测试副本 | 是 |
| game-mod-backup/MPTestProbe-steam-after/（目录） | 2026-12-14 16:42 | 否 | 37 | 真实 Steam 双端尝试所用测试探针备份 | 是 |
| candidate/build.log | 2026-12-14 05:51 | 否 | 0.4 | 临时 0.111 sts2 + 0.115 Godot/Steamworks 构建 | 否 |
| candidate/out/（目录） | 2026-12-14 05:51 | 否 | 157.5 | 临时构建输出 | 否 |
| candidate/refs111/（目录） | 2026-12-14 05:51 | 否 | 17800 | 临时参考程序集：0.111 sts2/Harmony + 0.115 Godot/Steamworks | 否 |
| candidate/package/（目录） | 2026-12-14 05:55 | 否 | 1635 | 0.5.2 候选包四文件 | 是 |
| candidate/extracted/（目录） | 2026-12-14 05:55 | 否 | 1635 | 候选包解压校验副本；DLL 与 manifest 比对通过 | 是 |
| decompiled-1111/StartRunLobby.cs | 2026-12-14 01:20 | 否 | 31 | 0.111.1 大厅反编译，用于确认移除顺序 | 是 |
| test-mods/MPTestProbe/（目录） | 2026-12-14 02:05 | 否 | 16 | 三人 ENet 测试模组 | 是 |
| test-mods/P0Probe/（目录） | 2026-12-14 02:05 | 否 | 82 | Orobas 探针 | 是 |
| test-mods/RitsuLibLocalTest/（目录） | 2026-12-14 02:05 | 否 | 63488 | 本地 RitsuLib 测试副本 | 是 |
| test-logs/（目录） | 2026-12-14 02:10 | 否 | 2500 | 0.5.2 原始测试 stdout/stderr；含本机路径，未入库 | 是 |

## 0.5.1

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| review-20261213/p0-mgr.stdout | 2026-12-13 22:58 | 否 | 537 | 修复后 MGR 4 角色模组；66 补丁、Orobas 6、读档策略 2/2 | 是 |
| review-20261213/p0-mgr-before-patchfix.stdout | 2026-12-13 22:38 | 否 | 535 | 第一轮修复；61 补丁、5 缺失、Orobas 7 | 是 |
| review-20261213/p0-summary-2.txt | 2026-12-13 22:58 | 否 | 4 | Orobas 复测摘要 | 是 |
| review-20261213/settings.enabled.save | 2026-12-13 22:52 | 否 | 13.4 | 0.5.1 探针设置副本 | 是 |
| review-20261213/run_p0_mgr.py | 2026-12-13 22:52 | 是 | 3.1 | 0.5.1 探针脚本；已复制到 8.TEST | 是 |
| mp-pair-20261213e/（目录） | 2026-12-13 23:00 | 否 | 350 | 绝对路径客户端的 ENet 测试；房主/客机日志 | 是 |
| test-mods/STS2-RitsuLib/（目录） | 2026-12-13 22:47 | 否 | 63488 | 测试用本地 RitsuLib 副本 | 是 |
| test-mods/MPTestProbe/（目录） | 2026-12-13 22:55 | 否 | 16 | 测试用 ENet 探针 | 是 |
| test-mods/P0Probe/（目录） | 2026-12-13 22:35 | 否 | 82 | 测试用 P0/P4 探针 | 是 |
| build-115/（目录） | 2026-12-13 23:00 | 是 | 400 | 0.115 参考程序集编译产物 | 是 |
| accidental-game-TMP/（目录） | 2026-12-13 22:48 | 是 | 99 | 相对 OutDir 产生的游戏目录临时日志 | 否 |
| accidental-game-TMP-original/（目录） | 2026-12-13 22:48 | 是 | 99 | 原游戏目录 TMP 移动副本 | 否 |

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
| review-20261213/QuitProbe/（目录） | 2026-12-13 21:37 | 否 | 4 | 临时关闭探针源码与构建 | 是 |
| review-20261213/deployed-QuitProbe/（目录） | 2026-12-13 21:46 | 是 | 16 | 部署副本 | 否 |
| review-20261213/deployed-P0Probe/（目录） | 2026-12-13 22:00 | 是 | 75 | 探针部署副本 | 否 |
| review-20261213/decompiled-review/（目录） | 2026-12-13 21:31 | 否 | 60 | 子代理反编译的大厅类源码；仅审阅 | 是 |
| review-20261213/build-release/（目录） | 2026-12-13 21:47 | 否 | 400 | 0.111.1 Release 临时构建 | 是 |
| review-20261213/build-115/（目录） | 2026-12-13 21:51 | 否 | 400 | 0.115.0 编译临时产物 | 是 |
| mp-pair-host.stdout | 2026-12-12 20:42 | 否 | 169.8 | 本地双实例房主日志；已复制到 8.TEST | 是 |
| mp-pair-host.stderr | 2026-12-12 20:42 | 是 | 0.1 | 房主 stderr；无头渲染提示 | 否 |
| mp-pair-client.stdout | 2026-12-12 20:42 | 否 | 170.4 | 本地双实例客机日志；已复制到 8.TEST | 是 |
| mp-pair-client.stderr | 2026-12-12 20:42 | 是 | 0 | 客机 stderr；空 | 否 |
| run-mp-pair.ps1 | 2026-12-12 20:40 | 否 | 1.9 | 双实例启动/资源采样脚本 | 是 |
| run-mp-host.ps1 | 2026-12-12 20:20 | 否 | 0.5 | 单实例房主启动脚本 | 是 |
| MPTestProbe/Probe.cs | 2026-12-12 20:32 | 否 | 6.3 | 临时 ENet 双实例探针源码 | 是 |
| MPTestProbe/MPTestProbe.csproj | 2026-12-12 20:32 | 否 | 0.8 | 临时探针项目 | 是 |
| MPTestProbe/bin/Release/MPTestProbe.dll | 2026-12-12 20:32 | 否 | 13.0 | 临时探针构建 | 是 |
| MPTestProbe/mod_manifest.json | 2026-12-12 20:32 | 是 | 0.3 | 临时探针清单 | 否 |
| MPTestProbe-deployed/（目录） | 2026-12-12 20:54 | 否 | 15 | 部署副本 | 是 |
| STS2-RitsuLib-local/（目录） | 2026-12-12 20:54 | 否 | 63488 | 本地 RitsuLib 0.6.21 副本；Steam 关闭测试用 | 是 |
| mp-client-appdata/（目录） | 2026-12-12 20:42 | 否 | 280 | 客机隔离 APPDATA；含本地设置证据 | 是 |
| trigger-111.stdout | 2026-12-12 06:26 | 否 | 490.6 | 单机 AutoSlayer 实际局；第一幕 17 层、第二幕 6 层；已复制到 8.TEST | 是 |
| trigger-111.stderr | 2026-12-12 06:26 | 是 | 191.3 | 同次 stderr | 否 |
| trigger.autoslay.log | 2026-12-12 06:26 | 否 | 65.6 | AutoSlay 独立日志 | 是 |
| run-f14-111.ps1 | 2026-12-12 06:20 | 否 | 0.6 | 延迟 AutoSlayer 触发器启动脚本 | 是 |
| AutoSlayTrigger/TriggerMod.cs | 2026-12-12 06:22 | 否 | 0.8 | 临时延迟触发器源码 | 是 |
| AutoSlayTrigger/AutoSlayTrigger.csproj | 2026-12-12 06:22 | 否 | 0.8 | 临时触发器项目 | 是 |
| AutoSlayTrigger/bin/Release/AutoSlayTrigger.dll | 2026-12-12 06:22 | 是 | 6.5 | 临时触发器 | 否 |
| AutoSlayTrigger/mod_manifest.json | 2026-12-12 06:22 | 是 | 0.3 | 临时触发器清单 | 否 |
| reviewfix-111.stdout | 2026-12-12 05:48 | 否 | 318.2 | 审阅修复后 0.111.1 无头加载；56 补丁、0 失败；已复制到 8.TEST | 是 |
| reviewfix-111.stdout.stderr | 2026-12-12 05:48 | 是 | 108.7 | 同次 stderr | 否 |
| reviewfix-111.exit | 2026-12-12 05:48 | 是 | 0 | 脚本主动结束记录 | 否 |
| final-111.stdout | 2026-12-12 05:16 | 否 | 318.2 | 0.5.0 0.111.1 最终无头加载；56 补丁、0 失败；已复制到 8.TEST | 是 |
| final-111.stdout.stderr | 2026-12-12 05:16 | 是 | 108.7 | 同次 stderr；第三方模组既有输出 | 否 |
| final-111.exit | 2026-12-12 05:16 | 是 | 0 | 脚本主动结束记录 | 否 |
| headless-111.stdout | 2026-12-12 05:08 | 是 | 318.1 | 0.5.0 首轮 0.111.1 加载；已成功但脚本未就绪 | 否 |
| headless-111.stdout.stderr | 2026-12-12 05:08 | 是 | 107.4 | 同次 stderr | 否 |
| headless-111.exit | 2026-12-12 05:08 | 是 | 0 | 首轮结束记录 | 否 |
| autoslay2-111.stdout | 2026-12-12 05:54 | 否 | 318.8 | 180 秒 AutoSlayer 探针；仍只到主菜单 | 是 |
| autoslay2-111.stderr | 2026-12-12 05:54 | 是 | 124.1 | 同次 stderr | 否 |
| autoslay-111.stdout | 2026-12-12 05:19 | 否 | 318.8 | 临时 AutoSlayer 探针；90 秒只到主菜单 | 是 |
| autoslay-111.stderr | 2026-12-12 05:19 | 是 | 124.1 | 同次 stderr | 否 |
| run-autoslay-111.ps1 | 2026-12-12 05:19 | 否 | 0.8 | 临时 AutoSlayer 启动脚本 | 是 |
| policy-probe/Program.cs | 2026-12-12 05:12 | 否 | 3.0 | 策略哈希/序列化往返探针源码 | 是 |
| policy-probe/policy-probe.csproj | 2026-12-12 05:12 | 否 | 0.4 | 策略探针项目文件 | 是 |
| 115refs/sts2.dll | 2026-12-12 05:09 | 否 | 10659 | 0.115.0 编译引用副本 | 是 |
| 115refs/0Harmony.dll | 2026-12-12 05:09 | 是 | 2273 | 编译引用副本 | 否 |
| 115refs/GodotSharp.dll | 2026-12-12 05:09 | 是 | 5482 | 编译引用副本 | 否 |
| 115refs/Steamworks.NET.dll | 2026-12-12 05:09 | 是 | 379 | 编译引用副本 | 否 |
| build-115/Debug/CharacterModIsolation.dll | 2026-12-12 05:24 | 否 | 156.5 | 0.115.0 编译产物 | 是 |
| package/CharacterModIsolation.dll | 2026-12-12 05:25 | 否 | 156.5 | 0.5.0 打包 staging；0.111.1 构建 | 是 |
| package/CharacterModIsolation.pck | 2026-12-12 05:25 | 是 | 518.4 | 0.5.0 打包 staging 封面资源 | 否 |
| package/mod_image.png | 2026-12-12 05:25 | 是 | 958.4 | 0.5.0 打包 staging 封面图 | 否 |
| package/mod_manifest.json | 2026-12-12 05:25 | 否 | 0.5 | 0.5.0 打包 staging 清单 | 是 |
| AutoSlayProbe-deployed/AutoSlayProbe.dll | 2026-12-12 05:19 | 是 | 13.0 | 临时探针 DLL | 否 |
| AutoSlayProbe-deployed/mod_manifest.json | 2026-12-12 05:19 | 是 | 0.3 | 临时探针清单 | 否 |
| review-ritsu/classes.txt | 2026-12-13 22:00 | 是 | 316.4 | 审阅用 RitsuLib 类型清单 | 否 |
| review-ritsu/mcr.cs | 2026-12-13 22:01 | 是 | 176.6 | 审阅用反编译中间源码 | 否 |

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
| 0.4.0-build-probe.log | 2026-12-12 03:33 | 是 | 0.5 | 0.4.0 构建探针原始日志 | 否 |
| 0.4.0-build-probe-query.log | 2026-12-12 03:35 | 是 | 0.5 | 0.4.0 查询探针构建原始日志 | 否 |

## 0.3.7

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| build.log | 2026-12-12 03:07 | 否 | 0.5 | 0.3.7 Release 构建日志；0 警告、0 错误；RitsuLib 0.6.19 | 是 |
| settings-before-test.json | 2026-12-12 03:08 | 否 | 0.4 | 0.3.7 无头测试前的 CMI 设置备份 | 是 |

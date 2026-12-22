# 临时文件登记

- 建立时间：2026-11-17 02:16
- 覆盖版本：0.3.7、0.4.0、0.5.0、0.5.1、0.5.2、0.5.3、0.5.4、0.5.5、0.5.6、0.5.7、0.5.8。0.0.0 至 0.3.6 见 [001-临时文件登记.md](001-临时文件登记.md)。
- 说明：版本表路径相对 `TMP/<version>/`；文件大小单位为 KB。

## 0.5.8

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| wtw-act-fix-20261217/（目录） | 2026-12-17 20:40 | 否 | 3842224.0 | 选幕隔离修复的对照/候选构建、9 份探针构建日志和 11 次隔离 APPDATA 无头运行的 stdout、stderr、结果 JSON、移出的候选与探针；共 41,534 个文件。运行环境副本由游戏测试夹具批量生成，按目录整体登记；最终证据见 081-R | 是 |
| package-20261217/（目录） | 2026-12-17 23:02 | 否 | 6567.8 | 0.5.8 的隔离构建、打包暂存、成品 ZIP 副本、从 ZIP 解压的安装源、`build.log`、`install.log` 与旧 0.5.7 四文件备份；19 个文件，合计 6,725,475 字节；按目录整体登记，见 083-R | 是 |
| release-20261217/（目录） | 2026-12-17 23:57 | 否 | 1303.4 | 0.5.8 GitHub Release 的发布说明、创建命令输出、Release API JSON 与从 GitHub 下载复算的附件；4 个文件，合计 1,334,689 字节；按目录整体登记，见 084-R | 是 |
| reference-classification-20261222/manifest-before.tsv | 2026-12-22 20:30 | 否 | 7631.4 | 参考库迁移前 51,713 个文件的相对路径、大小与 SHA-256；迁移核对依据 | 是 |
| reference-classification-20261222/appdata-before-111.json | 2026-12-22 20:30 | 否 | 0.1 | v0.111.1 运行副本无头测试前的真实 AppData 文件数、总字节数与最新写入时间 | 是 |
| reference-classification-20261222/README.root.before.md | 2026-12-22 20:30 | 否 | 8.8 | 迁移前参考库根 README 备份 | 是 |
| reference-classification-20261222/README.111.before.md | 2026-12-22 20:30 | 否 | 2.0 | 拆分前 111 目录 README 备份 | 是 |
| reference-classification-20261222/ilspy-111.1.log | 2026-12-22 20:26 | 否 | 0.1 | 用 ilspycmd 9.1.0.0 反编译 v0.111.1 程序集的工具输出 | 是 |
| reference-classification-20261222/extract-111.1.log | 2026-12-22 20:27 | 否 | 0.3 | 从 v0.111.1 pck 提取本地化与卡牌索引的脚本输出 | 是 |
| reference-classification-20261222/build-visibility-check.log、build-state-check.log（文件组） | 2026-12-22 20:42 | 否 | 12.0 | 两个测试工程把输出重定向到临时目录时，MSBuild 报重复程序集特性的日志 | 是 |
| reference-classification-20261222/build2-visibility-check.log、build2-state-check.log（文件组） | 2026-12-22 20:44 | 否 | 0.4 | 排除旧 obj 的第二次临时构建尝试日志；因 MSBuild 参数解析错误未得到构建结果 | 否 |
| reference-classification-20261222/csproj-build/（目录） | 2026-12-22 20:42 | 否 | 47.9 | 两个测试工程第一次临时构建产生的 obj/bin 等 30 个文件；按目录整体登记 | 否 |
| reference-classification-20261222/diadem-test/（目录） | 2026-12-22 20:42 | 否 | 7.5 | 钻石头冠本地化脚本第一次临时输出的 16 种语言 32 个文件；按目录整体登记 | 否 |
| reference-classification-20261222/diadem-test2/（目录） | 2026-12-22 20:45 | 否 | 7.5 | 修正输出根后的第二次临时输出，共 32 个文件；按目录整体登记 | 否 |
| reference-classification-20261222/artifacts/diadem-pycache/（目录） | 2026-12-22 20:43 | 否 | 6.5 | 导入钻石头冠脚本时在项目内生成的 Python 缓存，已移入 TMP；1 个文件 | 否 |
| reference-classification-20261222/pck-111.1/README.md | 2026-12-22 20:27 | 否 | 1.9 | 111.1 解包脚本生成的旧说明，正式 README 已另写；保留作过程记录 | 否 |
| autoslay-real-20261222/deployed-probe/AutoSlayerProbe.dll | 2026-12-22 22:45 | 否 | 8.5 | 从运行副本移出的临时 AutoSlayer 探针 DLL；由测试源码构建 | 是 |
| autoslay-real-20261222/deployed-probe/mod_manifest.json | 2026-12-22 22:44 | 否 | 0.3 | 从运行副本移出的临时探针清单 | 是 |
| autoslay-real-20261222/probe-build.log | 2026-12-22 22:45 | 否 | 0.3 | 探针 Release 构建日志；0 警告、0 错误 | 是 |
| autoslay-real-20261222/probe-build-final.log | 2026-12-22 23:10 | 否 | 0.2 | 探针最终重建日志；0 警告、0 错误 | 是 |
| autoslay-real-20261222/real-appdata-before.tsv | 2026-12-22 22:43 | 否 | 651.3 | 测试前真实 AppData 3,835 个文件的路径、大小与 SHA-256 | 是 |
| autoslay-real-20261222/real-appdata-after-attempt1.tsv | 2026-12-22 22:49 | 否 | 651.3 | 首次失败尝试后的真实 AppData 哈希清单；变化 0 | 是 |
| autoslay-real-20261222/real-appdata-final.tsv | 2026-12-22 23:04 | 否 | 651.3 | 最终恢复后的真实 AppData 哈希清单；与测试前一致 | 是 |
| autoslay-real-20261222/steam-remote-before.tsv | 2026-12-22 22:43 | 否 | 55.7 | 测试前 Steam 云缓存 461 个文件的路径、大小与 SHA-256 | 是 |
| autoslay-real-20261222/steam-remote-after-attempt1.tsv | 2026-12-22 22:49 | 否 | 55.7 | 首次失败尝试后的 Steam 云缓存哈希清单 | 是 |
| autoslay-real-20261222/steam-remote-final.tsv | 2026-12-22 23:04 | 否 | 55.7 | 最终恢复后的 Steam 云缓存哈希清单；与测试前一致 | 是 |
| autoslay-real-20261222/runtime-output/history/1797951247.run | 2026-12-22 23:00 | 否 | 128.4 | 成功对局产生的 run 历史文件；已从运行副本移出并保留为对局产物证据 | 是 |

## 0.5.7

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| install-20261217/install.log | 2026-12-17 04:40 | 否 | 1.8 | 0.5.7 安装前后文件大小、时间与哈希核对日志；见 078-R | 是 |
| install-20261217/backup-0.5.3/CharacterModIsolation.dll | 2026-12-17 04:40 | 否 | 156.5 | 原 0.5.3 安装副本的 DLL 备份，用于回退 | 是 |
| install-20261217/backup-0.5.3/CharacterModIsolation.pck | 2026-12-17 04:40 | 否 | 518.4 | 原安装副本的 PCK 备份，用于回退 | 是 |
| install-20261217/backup-0.5.3/mod_image.png | 2026-12-17 04:40 | 否 | 958.4 | 原安装副本的封面图备份，用于回退 | 是 |
| install-20261217/backup-0.5.3/mod_manifest.json | 2026-12-17 04:40 | 否 | 0.5 | 原 0.5.3 安装副本的清单备份，用于回退 | 是 |
| install-20261217/staging-release-0.5.7/CharacterModIsolation.dll | 2026-12-17 04:40 | 否 | 193.0 | 发布 ZIP 解压暂存的 0.5.7 DLL，已用于安装；可由 ZIP 重建 | 否 |
| install-20261217/staging-release-0.5.7/CharacterModIsolation.pck | 2026-12-17 04:40 | 否 | 518.4 | 发布 ZIP 解压暂存的 PCK，已用于安装；可由 ZIP 重建 | 否 |
| install-20261217/staging-release-0.5.7/mod_image.png | 2026-12-17 04:40 | 否 | 958.4 | 发布 ZIP 解压暂存的封面图，已用于安装；可由 ZIP 重建 | 否 |
| install-20261217/staging-release-0.5.7/mod_manifest.json | 2026-12-17 04:40 | 否 | 0.5 | 发布 ZIP 解压暂存的 0.5.7 清单，已用于安装；可由 ZIP 重建 | 否 |
| release-20261217/（目录） | 2026-12-17 04:13 | 否 | 4525.9 | 0.5.7 发布隔离构建、打包暂存、`build.log`、`release-notes.md` 与从 GitHub 下载复验的 ZIP；12 个文件，合计 4,634,501 字节；按目录登记，见 077-R | 是 |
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
| cleanup-20261217/analysis/recycle-probe.txt | 2026-12-17 02:38 | 是 | 0.05 | IFileOperation回收站自检标记；已验证原路径消失且回收站可见 | 否 |
| cleanup-20261217/analysis/recycle-approved-180.json | 2026-12-17 02:51 | 否 | 74.0 | 180个无冲突回收目标清单；路径、大小、SHA-256与回收前核验 | 是 |
| cleanup-20261217/analysis/recycle-before-snapshot.json | 2026-12-17 02:52 | 否 | 3.2 | 回收操作前的回收站条目快照；验证删除记录来源的基线 | 是 |
| cleanup-20261217/analysis/recycle-after-snapshot.json | 2026-12-17 02:52 | 否 | 41.7 | 回收操作后的回收站条目快照；含180个目标原位置记录 | 是 |
| cleanup-20261217/analysis/recycle-result.json | 2026-12-17 02:52 | 否 | 0.6 | 回收执行结果；记录官方IFileOperation、标志位、缺失/回收站匹配计数 | 是 |
| cleanup-20261217/analysis/recycle-manifest.json | 2026-12-17 02:58 | 否 | 376.0 | 逐文件回收复核清单；含238对照、180可回收、58保留冲突及SHA-256 | 是 |
| cleanup-20261217/analysis/tmp-register.json | 2026-12-17 03:01 | 否 | 119.9 | TMP未登记219个文件的逐项用途、复用判定与依据 | 是 |
| wtw-audit-20261217/decompiled/wtw.decompiled.cs | 2026-12-17 18:49 | 否 | 555.8 | 本机五条悟模组 wtw.dll 只读反编译文本，用于 080-R 核对第四层、设置和直接补丁；原文与哈希见报告 | 是 |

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
| fix-20261216/decompiled/StartRunLobbyPlayer.cs | 2026-12-16 02:04 | 是 | 0.1 | ilspy 命名空间查询失败输出 | 否 |
| fix-20261216/decompiled/LoadRunLobbyPlayer.cs | 2026-12-16 02:04 | 是 | 0.1 | ilspy 命名空间查询失败输出 | 否 |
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
| ritsu0622-out/（目录） | 2026-12-14 16:54 | 是 | 157.5 | 0.6.22 重构建 DLL 暂存 | 否 |
| package-0622/（目录） | 2026-12-14 17:05 | 否 | 1279 | 新候选包四文件；manifest 0.6.22 | 是 |
| package-0622/extracted/（目录） | 2026-12-14 17:05 | 否 | 1279 | 新包解压校验副本；DLL/manifest 比对通过 | 是 |
| CharacterModIsolation-0.5.2-pre-0622.zip | 2026-12-14 17:05 | 否 | 1286 | 0.6.21 旧候选包备份 | 是 |
| game-mod-backup/P0Probe-used-0622/（目录） | 2026-12-14 17:03 | 否 | 98 | 0.115 内容探针临时测试模组 | 是 |
| build-111/final.log | 2026-12-14 01:54 | 否 | 1 | 0.111.1 0.5.2 构建；0 错误、0 警告；历史 | 是 |
| build-115/build.log | 2026-12-14 01:54 | 否 | 1 | 0.115.0 0.5.2 编译；0 错误、0 警告；历史 | 是 |
| build-111/review-fix.log | 2026-12-14 04:51 | 否 | 0.5 | 0.111.1 0.5.2 复核后构建 | 是 |
| build-115/review-fix.log | 2026-12-14 04:51 | 否 | 0.4 | 0.115.0 0.5.2 复核后编译 | 是 |
| state-test.stdout | 2026-12-14 04:16 | 是 | 160.5 | 第一轮状态测试 | 否 |
| state-test2.stdout | 2026-12-14 04:17 | 是 | 159.9 | 0.111.1 旧版状态测试：单个旧策略哈希 | 否 |
| state-test3.stdout | 2026-12-14 04:43 | 是 | 160.6 | 0.111.1 状态测试：两个旧哈希；guard/hash-chain 前 | 否 |
| state-test4.stdout | 2026-12-14 04:45 | 否 | 160.8 | 0.111.1 状态测试：guard、hash-chain、两个旧 ack、当前 ack | 是 |
| review-appdata/（目录） | 2026-12-14 04:35 | 是 | 3072000 | 0.5.2 测试 APPDATA 副本；日志另存 preserved-logs/ | 否 |
| test-appdata/（目录） | 2026-12-14 04:35 | 是 | 1400000 | 0.5.2 测试 APPDATA 副本；日志另存 preserved-logs/ | 否 |
| state-test-appdata/（目录） | 2026-12-14 04:35 | 是 | 337000 | 0.5.2 单进程状态测试 APPDATA；日志另存 | 否 |
| preserved-logs/（目录） | 2026-12-14 05:33 | 否 | 51600 | 从测试 APPDATA 保留的 .log 与兼容报告；供追溯 | 是 |
| test-build/（目录） | 2026-12-14 04:35 | 是 | 98 | 0.5.2 测试构建目录；未入库 | 否 |
| game-mod-backup/CharacterModIsolation-115-73df.dll | 2026-12-14 05:52 | 是 | 157.5 | 0.5.2 测试前从游戏目录移出的 CharacterModIsolation 0.115 构建备份 | 否 |
| game-mod-backup/MPTestProbe/（目录） | 2026-12-14 04:44 | 是 | 20.8 | 0.5.2 测试前的 MPTestProbe 探针备份；测试后副本另有保留登记 | 否 |
| game-mod-backup/P0Probe/（目录） | 2026-12-14 04:46 | 是 | 167.1 | 0.5.2 测试前的 P0Probe 探针备份；测试后副本另有保留登记 | 否 |
| game-mod-backup/P0Probe-115/（目录） | 2026-12-14 05:35 | 是 | 83.8 | 0.5.2 测试前的 P0Probe 0.115 探针备份 | 否 |
| game-mod-backup/P0Probe-115-after-candidate/（目录） | 2026-12-14 05:35 | 是 | 83.8 | 0.5.2 候选验证后的 P0Probe 0.115 探针备份 | 否 |
| game-mod-backup/RitsuLibLocalTest/（目录） | 2026-12-14 04:07 | 是 | 62932.1 | 0.5.2 测试用的 RitsuLib 本地探针副本；测试后保留副本另记 | 否 |
| matrix/（目录） | 2026-12-14 06:05 | 否 | 15 | 0.115 测试设置变体与 CMI 总开关配置；日志在 8.TEST | 是 |
| game-mod-backup/MPTestProbe-after-tests/（目录） | 2026-12-14 06:59 | 否 | 20.8 | MPTestProbe 测试备份 | 是 |
| game-mod-backup/P0Probe-115-after-tests/（目录） | 2026-12-14 06:03 | 否 | 97.3 | P0Probe-115 测试备份 | 是 |
| game-mod-backup/QuitProbe-after-tests/（目录） | 2026-12-14 06:50 | 否 | 6.2 | QuitProbe 测试备份 | 是 |
| game-mod-backup/STS2-RitsuLib-local-after-tests/（目录） | 2026-12-14 07:10 | 否 | 62932.1 | 本地 RitsuLib 0.6.21 测试副本 | 是 |
| game-mod-backup/MPTestProbe-steam-after/（目录） | 2026-12-14 16:42 | 否 | 37 | 真实 Steam 双端尝试所用测试探针备份 | 是 |
| candidate/build.log | 2026-12-14 05:51 | 是 | 0.4 | 临时 0.111 sts2 + 0.115 Godot/Steamworks 构建 | 否 |
| candidate/out/（目录） | 2026-12-14 05:51 | 是 | 157.5 | 临时构建输出 | 否 |
| candidate/refs111/（目录） | 2026-12-14 05:51 | 是 | 17800 | 临时参考程序集：0.111 sts2/Harmony + 0.115 Godot/Steamworks | 否 |
| candidate/package/（目录） | 2026-12-14 05:55 | 否 | 1635 | 0.5.2 候选包四文件 | 是 |
| candidate/extracted/（目录） | 2026-12-14 05:55 | 否 | 1635 | 候选包解压校验副本；DLL 与 manifest 比对通过 | 是 |
| decompiled-1111/StartRunLobby.cs | 2026-12-14 01:20 | 否 | 31 | 0.111.1 大厅反编译，用于确认移除顺序 | 是 |
| test-mods/MPTestProbe/（目录） | 2026-12-14 02:05 | 否 | 16 | 三人 ENet 测试模组 | 是 |
| test-mods/P0Probe/（目录） | 2026-12-14 02:05 | 否 | 82 | Orobas 探针 | 是 |
| test-mods/RitsuLibLocalTest/（目录） | 2026-12-14 02:05 | 否 | 63488 | 本地 RitsuLib 测试副本 | 是 |
| test-logs/（目录） | 2026-12-14 02:10 | 否 | 2500 | 0.5.2 原始测试 stdout/stderr；含本机路径，未入库 | 是 |
| build-111/build.log | 2026-12-14 01:54 | 否 | 0.5 | RitsuLib 0.6.21 下 0.5.2 的早期构建日志；先还原依赖并部署，0 警告 0 错误 | 否 |
| build-111/CharacterModIsolation.dll | 2026-12-14 04:51 | 否 | 157.5 | 0.5.2 的 0.111.1 构建 RitsuLib 0.6.21 候选 DLL | 是 |
| build-111/CharacterModIsolation.dll.pre-0622 | 2026-12-14 16:54 | 否 | 157.5 | 升级 RitsuLib 0.6.22 前旧候选 DLL 改名的备份副本 | 否 |
| build-111/final2.log | 2026-12-14 02:22 | 否 | 0.5 | RitsuLib 0.6.21 下 0.5.2 的早期重编日志（final2）；0 警告 0 错误 | 否 |
| build-111/final3.log | 2026-12-14 03:34 | 否 | 0.5 | RitsuLib 0.6.21 下 0.5.2 的早期重编日志（final3）；0 警告 0 错误 | 否 |
| build-111/revert.log | 2026-12-14 03:52 | 否 | 0.5 | 名为 revert 的 RitsuLib 0.6.21 重编日志；0 警告 0 错误并部署 | 否 |
| build-115/CharacterModIsolation.dll | 2026-12-14 04:51 | 否 | 157.5 | 0.5.2 用 0.115.0 引用构建的测试 DLL | 是 |
| build-mpprobe-final.log | 2026-12-14 03:45 | 否 | 0.8 | RitsuLib 0.6.22 复测的 MPTestProbe 构建日志；1 个 CS8602 警告、0 错误 | 否 |
| build-p0probe-final.log | 2026-12-14 03:34 | 否 | 3.3 | RitsuLib 0.6.22 复测的 P0Probe final 构建日志；含既有可空性警告、0 错误 | 否 |
| build-p0probe-final2.log | 2026-12-14 03:37 | 否 | 3.3 | RitsuLib 0.6.22 复测的 P0Probe final 第二次构建日志；含既有警告、0 错误 | 否 |
| decompiled-1111/err.txt | 2026-12-14 01:17 | 否 | 0 | 反编译 0.111.1 StartRunLobby 的输出目录内空错误记录（0 字节） | 否 |
| game-cmi-before-0622/CharacterModIsolation.dll | 2026-12-14 16:54 | 否 | 157.5 | 换入 RitsuLib 0.6.22 前留存的游戏内 CMI 0.5.2 旧 DLL 回退备份（0.6.21） | 否 |
| game-cmi-before-0622/mod_manifest.json | 2026-12-14 16:54 | 否 | 0.5 | 0.6.21 旧候选 CMI 0.5.2 的清单回退备份（RitsuLib 下限 0.6.21） | 否 |
| ritsu0622-mgr.stdout | 2026-12-14 16:59 | 否 | 0.4 | RitsuLib 0.6.22 首轮 MGR 复测摘要；300 秒超时未入局 | 否 |
| ritsu0622-mgr2.stdout | 2026-12-14 17:02 | 否 | 7.7 | RitsuLib 0.6.22 第二轮 MGR 内容探针的中间摘要 stdout；被最终 8.TEST 日志取代 | 否 |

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
| mp-pair-20261213/mp-pair-client.stderr | 2026-12-13 22:41 | 否 | 0 | 双实例首轮尝试客机 stderr；0 字节空文件 | 否 |
| mp-pair-20261213/mp-pair-client.stdout | 2026-12-13 22:42 | 否 | 14.0 | 双实例首轮尝试客机 stdout；仅主菜单启动日志，未加入房主 | 否 |
| mp-pair-20261213/mp-pair-host.stderr | 2026-12-13 22:41 | 否 | 9.9 | 双实例首轮尝试房主 stderr；记录 CMI 缺 STS2-RitsuLib 依赖的加载异常 | 否 |
| mp-pair-20261213/mp-pair-host.stdout | 2026-12-13 22:41 | 否 | 22.5 | 0.5.1 双实例首轮尝试房主 stdout；CMI 因缺 RitsuLib 依赖未加载 | 否 |
| mp-pair-20261213/run.log | 2026-12-13 22:46 | 否 | 0.1 | 首轮尝试的 150/300 秒内存采样与 killed 结束标记 | 否 |
| mp-pair-20261213b/mp-pair-client.stderr | 2026-12-13 22:48 | 否 | 0 | b 轮尝试客机 stderr；0 字节空文件 | 否 |
| mp-pair-20261213b/mp-pair-client.stdout | 2026-12-13 22:48 | 否 | 14.2 | b 轮尝试客机 stdout；仅主菜单启动日志，未加入房主 | 否 |
| mp-pair-20261213b/mp-pair-host.stderr | 2026-12-13 22:48 | 否 | 0.1 | b 轮尝试房主 stderr；仅无头纹理参数为空的 Godot 报错 | 否 |
| mp-pair-20261213b/mp-pair-host.stdout | 2026-12-13 22:48 | 否 | 159.6 | b 轮尝试房主 stdout；仅策略服务就绪，未进入探针开房阶段 | 否 |
| mp-pair-20261213b/run.log | 2026-12-13 22:53 | 否 | 0.1 | b 轮尝试的 150/300 秒资源采样与 killed 结束标记 | 否 |
| mp-pair-20261213c/mp-pair-client.stderr | 2026-12-13 22:54 | 否 | 0 | c 轮尝试客机 stderr；0 字节空文件 | 否 |
| mp-pair-20261213c/mp-pair-client.stdout | 2026-12-13 22:54 | 否 | 14.5 | c 轮尝试客机 stdout；仅主菜单启动日志，未加入房主 | 否 |
| mp-pair-20261213c/mp-pair-host.stderr | 2026-12-13 22:54 | 否 | 0.1 | c 轮尝试房主 stderr；仅无头渲染 Invalid Task ID 报错 | 否 |
| mp-pair-20261213c/mp-pair-host.stdout | 2026-12-13 22:56 | 否 | 160.5 | c 轮尝试房主 stdout；探针开房并按准备，未形成客机握手 | 否 |
| mp-pair-20261213c/run.log | 2026-12-13 22:59 | 否 | 0.1 | c 轮尝试的 150/300 秒资源采样与 killed 结束标记 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1/settings.save | 2026-12-13 23:00 | 否 | 14.0 | 客机 APPDATA 中 default/1 的游戏设置存档副本（settings.save） | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1/settings.save.backup | 2026-12-13 23:00 | 否 | 14.0 | 客机 APPDATA 中 default/1 设置存档的自动备份副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/CharacterModIsolation/settings.json | 2026-12-13 23:00 | 否 | 0.3 | 客机 APPDATA 中 CMI 模组 CharacterModIsolation 的设置文件副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/CharacterModIsolation/settings.json.backup | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 中 CMI 模组设置文件的备份副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/debug_creature_presets.json | 2026-12-13 23:00 | 否 | 0.0 | 客机 APPDATA 中 RitsuLib 的调试生物预设配置副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/debug_state_presets.json | 2026-12-13 23:00 | 否 | 0.0 | 客机 APPDATA 中 RitsuLib 的调试状态预设配置副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/modded/profile1/debug_tools_interface_state.json | 2026-12-13 23:00 | 否 | 0.1 | 客机 APPDATA 中 RitsuLib modded/profile1 的调试工具界面状态副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/modded/profile1/progress_records_mirror.save | 2026-12-13 23:00 | 否 | 0.8 | 客机 APPDATA 中 RitsuLib modded/profile1 的进度记录镜像存档副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/modded/profile1/progress_records_mirror.save.backup | 2026-12-13 23:00 | 否 | 0.8 | 客机 APPDATA 中 RitsuLib 进度记录镜像存档的备份副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/ritsulib-search-settings.json | 2026-12-13 23:00 | 否 | 0.1 | 客机 APPDATA 中 RitsuLib 搜索设置文件的副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/settings.json | 2026-12-13 23:00 | 否 | 3.4 | 客机 APPDATA 中 RitsuLib 主设置文件的副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/settings.json.backup | 2026-12-13 23:00 | 否 | 3.4 | 客机 APPDATA 中 RitsuLib 主设置文件的备份副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/amethyst-rounded.theme.json | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 副本内 RitsuLib amethyst 外观主题的圆角版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/amethyst.theme.json | 2026-12-13 23:00 | 否 | 1.1 | 客机 APPDATA 副本内 RitsuLib amethyst 外观主题的标准版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/default-rounded.theme.json | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 副本内 RitsuLib default 外观主题的圆角版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/default.theme.json | 2026-12-13 23:00 | 否 | 4.4 | 客机 APPDATA 副本内 RitsuLib default 外观主题的标准版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/forest-rounded.theme.json | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 副本内 RitsuLib forest 外观主题的圆角版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/forest.theme.json | 2026-12-13 23:00 | 否 | 1.1 | 客机 APPDATA 副本内 RitsuLib forest 外观主题的标准版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/ocean-rounded.theme.json | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 副本内 RitsuLib ocean 外观主题的圆角版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/ocean.theme.json | 2026-12-13 23:00 | 否 | 1.1 | 客机 APPDATA 副本内 RitsuLib ocean 外观主题的标准版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/oled-rounded.theme.json | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 副本内 RitsuLib oled 外观主题的圆角版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/oled.theme.json | 2026-12-13 23:00 | 否 | 1.2 | 客机 APPDATA 副本内 RitsuLib oled 外观主题的标准版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/paper-rounded.theme.json | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 副本内 RitsuLib paper 外观主题的圆角版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/paper.theme.json | 2026-12-13 23:00 | 否 | 1.1 | 客机 APPDATA 副本内 RitsuLib paper 外观主题的标准版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/sakura-rounded.theme.json | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 副本内 RitsuLib sakura 外观主题的圆角版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/sakura.theme.json | 2026-12-13 23:00 | 否 | 1.1 | 客机 APPDATA 副本内 RitsuLib sakura 外观主题的标准版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/terracotta-rounded.theme.json | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 副本内 RitsuLib terracotta 外观主题的圆角版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/terracotta.theme.json | 2026-12-13 23:00 | 否 | 1.1 | 客机 APPDATA 副本内 RitsuLib terracotta 外观主题的标准版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/warm-rounded.theme.json | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 副本内 RitsuLib warm 外观主题的圆角版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/com.ritsukage.sts2-RitsuLib/shell_themes/warm.theme.json | 2026-12-13 23:00 | 否 | 1.2 | 客机 APPDATA 副本内 RitsuLib warm 外观主题的标准版配置 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/DarvRelicPoolMod/settings.json | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 中第三方模组 DarvRelicPoolMod 的设置文件副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/mod_data/PrismaticGemFilter/settings.json | 2026-12-13 23:00 | 否 | 0.1 | 客机 APPDATA 中第三方模组 PrismaticGemFilter 的设置文件副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/modded/profile1/saves/prefs.save | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 中 modded profile1 的偏好设置存档副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/modded/profile1/saves/progress.save | 2026-12-13 23:00 | 否 | 0.8 | 客机 APPDATA 中 modded profile1 的进度存档副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/modded/profile1/saves/progress.save.backup | 2026-12-13 23:00 | 否 | 0.8 | 客机 APPDATA 中 modded profile1 进度存档的备份副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/profile1/saves/prefs.save | 2026-12-13 23:00 | 否 | 0.4 | 客机 APPDATA 中 profile1 的偏好设置存档副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/profile1/saves/progress.save | 2026-12-13 23:00 | 否 | 0.8 | 客机 APPDATA 中 profile1 的进度存档副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/settings.save | 2026-12-13 23:00 | 否 | 14.0 | 客机 APPDATA 中 default/1000 的游戏设置存档副本（settings.save） | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/default/1000/settings.save.backup | 2026-12-13 23:00 | 否 | 14.0 | 客机 APPDATA 中 default/1000 设置存档的自动备份副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/logs/godot.log | 2026-12-13 23:00 | 否 | 169.1 | 客机 APPDATA 快照内的 Godot 引擎运行日志副本（godot.log） | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/logs/godot2026-12-12T20.48.11.log | 2026-12-13 23:00 | 否 | 14.2 | 客机 APPDATA 快照内按时间命名的旧 Godot 日志副本（2026-12-12） | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/sentry.dat | 2026-12-13 23:00 | 否 | 0.1 | 客机 APPDATA 中 Sentry 遥测组件的本地数据文件副本（sentry.dat） | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/sentry/c92d4714-609b-477c-484a-8b238f6a0966.run/__sentry-breadcrumb1 | 2026-12-13 23:00 | 否 | 9.0 | 客机 APPDATA 中 Sentry 遥测面包屑缓冲文件副本（breadcrumb1） | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/sentry/c92d4714-609b-477c-484a-8b238f6a0966.run/__sentry-breadcrumb2 | 2026-12-13 23:00 | 否 | 0 | 客机 APPDATA 中 Sentry 面包屑缓冲副本（breadcrumb2） | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/sentry/c92d4714-609b-477c-484a-8b238f6a0966.run/__sentry-event | 2026-12-13 23:00 | 否 | 1.7 | 客机 APPDATA 中 Sentry 本地事件缓存文件副本（__sentry-event） | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/sentry/installation_id | 2026-12-13 23:00 | 否 | 0.1 | 客机 APPDATA 中 Sentry 遥测的本地安装标识文件副本 | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/sentry/metadata | 2026-12-13 23:00 | 否 | 0 | 客机 APPDATA 中 Sentry 遥测的元数据文件副本（metadata） | 否 |
| mp-pair-20261213d/mp-client-appdata/SlayTheSpire2/sentry/settings.dat | 2026-12-13 23:00 | 否 | 0.0 | 客机 APPDATA 中 Sentry 遥测组件的本地设置文件副本 | 否 |
| mp-pair-20261213d/mp-pair-client.stderr | 2026-12-13 23:00 | 否 | 0.3 | d 轮尝试客机 stderr；无头渲染 RID 报错与空纹理参数告警 | 否 |
| mp-pair-20261213d/mp-pair-client.stdout | 2026-12-13 23:01 | 否 | 14.5 | d 轮尝试客机 stdout；仅主菜单启动日志，未加入房主 | 否 |
| mp-pair-20261213d/mp-pair-host.stderr | 2026-12-13 23:00 | 否 | 0.5 | d 轮尝试房主 stderr；无头渲染 RID 报错与 Invalid Task ID | 否 |
| mp-pair-20261213d/mp-pair-host.stdout | 2026-12-13 23:02 | 否 | 160.5 | d 轮尝试房主 stdout；探针开房并按准备，客机未加入握手 | 否 |
| mp-pair-20261213d/run.log | 2026-12-13 23:05 | 否 | 0.1 | d 轮尝试的 150/300 秒内存采样与 killed 结束标记 | 否 |
| review-20261213/p0-mgr.stderr | 2026-12-13 22:40 | 否 | 91.1 | 0.5.1 修复后 MGR 复测正式采样的 stderr 伴随日志 | 否 |
| review-20261213/p0-summary.txt | 2026-12-13 22:38 | 否 | 2.9 | 0.5.1 第一轮 MGR 探针的早期摘要（p0-summary-2.txt 的旧版） | 否 |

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
| autoslay-p0-111.stderr | 2026-12-12 06:14 | 否 | 123.7 | 带 P0Probe 的 AutoSlayer 早期尝试 stderr；含 AutoSlay 相对日志路径错误 | 否 |
| autoslay-p0-111.stdout | 2026-12-12 06:14 | 否 | 318.6 | 带 P0Probe 的 AutoSlayer 早期尝试 stdout；未进入跑局 | 否 |
| autoslay3-111.stderr | 2026-12-12 06:01 | 否 | 121.5 | 第三次 AutoSlayer 尝试的 stderr；含 AutoSlay 相对日志路径错误 | 否 |
| autoslay3-111.stdout | 2026-12-12 06:01 | 否 | 318.8 | AutoSlayProbe 模式下第三次 AutoSlayer 尝试的 stdout；未进入跑局 | 否 |
| autoslay4-111.stderr | 2026-12-12 06:10 | 否 | 122.3 | 第四次 AutoSlayer 尝试的 stderr；含相对日志路径错误与未观察任务异常 | 否 |
| autoslay4-111.stdout | 2026-12-12 06:06 | 否 | 318.8 | AutoSlayProbe 模式下第四次 AutoSlayer 尝试的 stdout；未进入跑局 | 否 |
| AutoSlayTrigger-deployed/AutoSlayTrigger.dll | 2026-12-12 06:22 | 否 | 6.5 | 延迟触发 AutoSlayer 的临时测试模组部署副本 DLL | 否 |
| AutoSlayTrigger-deployed/mod_manifest.json | 2026-12-12 06:22 | 否 | 0.3 | AutoSlayTrigger 临时延迟触发器的部署清单副本 | 否 |
| AutoSlayTrigger/bin/Release/AutoSlayTrigger.deps.json | 2026-12-12 06:22 | 否 | 0.4 | AutoSlayTrigger 临时触发器 Release 构建的依赖清单 | 否 |
| AutoSlayTrigger/bin/Release/AutoSlayTrigger.pdb | 2026-12-12 06:22 | 否 | 12.1 | AutoSlayTrigger 临时触发器 Release 构建的调试符号 | 否 |
| AutoSlayTrigger/bin/Release/AutoSlayTrigger.runtimeconfig.json | 2026-12-12 06:22 | 否 | 0.4 | AutoSlayTrigger 临时触发器 Release 构建的运行时配置 | 否 |
| AutoSlayTrigger/obj/AutoSlayTrigger.csproj.nuget.dgspec.json | 2026-12-12 06:22 | 否 | 2.2 | AutoSlayTrigger 的 NuGet 还原项目规格缓存（dgspec） | 否 |
| AutoSlayTrigger/obj/AutoSlayTrigger.csproj.nuget.g.props | 2026-12-12 06:22 | 否 | 1.1 | NuGet 为 AutoSlayTrigger 生成的属性导入缓存（g.props） | 否 |
| AutoSlayTrigger/obj/AutoSlayTrigger.csproj.nuget.g.targets | 2026-12-12 06:22 | 否 | 0.1 | NuGet 为 AutoSlayTrigger 生成的目标导入缓存（g.targets） | 否 |
| AutoSlayTrigger/obj/project.assets.json | 2026-12-12 06:22 | 否 | 2.0 | AutoSlayTrigger 的还原依赖资产解析缓存（project.assets.json） | 否 |
| AutoSlayTrigger/obj/project.nuget.cache | 2026-12-12 06:22 | 否 | 0.2 | AutoSlayTrigger 的 NuGet 还原结果缓存（project.nuget.cache） | 否 |
| AutoSlayTrigger/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-12 06:22 | 否 | 0.2 | MSBuild 自动生成的 .NET 9 目标框架程序集属性源码（AutoSlayTrigger） | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.AssemblyInfo.cs | 2026-12-12 06:22 | 否 | 1.0 | MSBuild 自动生成的 AutoSlayTrigger 程序集信息源码 | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.AssemblyInfoInputs.cache | 2026-12-12 06:22 | 否 | 0.1 | AutoSlayTrigger 程序集信息输入哈希缓存（AssemblyInfoInputs） | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.assets.cache | 2026-12-12 06:22 | 否 | 0.1 | AutoSlayTrigger 的资产解析缓存（assets.cache） | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.csproj.AssemblyReference.cache | 2026-12-12 06:22 | 否 | 19.5 | AutoSlayTrigger 的项目程序集引用缓存（AssemblyReference） | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.csproj.CoreCompileInputs.cache | 2026-12-12 06:22 | 否 | 0.1 | AutoSlayTrigger 的核心编译输入哈希缓存（CoreCompileInputs） | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.csproj.FileListAbsolute.txt | 2026-12-12 06:22 | 否 | 1.8 | AutoSlayTrigger 的构建输出文件清单记录（FileListAbsolute） | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.dll | 2026-12-12 06:22 | 否 | 6.5 | AutoSlayTrigger 的 obj 编译中间程序集 DLL | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-12 06:22 | 否 | 0.7 | MSBuild 为 AutoSlayTrigger 自动生成的 EditorConfig 配置（构建缓存） | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.genruntimeconfig.cache | 2026-12-12 06:22 | 否 | 0.1 | AutoSlayTrigger 的运行时配置生成缓存（genruntimeconfig） | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.GlobalUsings.g.cs | 2026-12-12 06:22 | 否 | 0.3 | MSBuild 自动生成的 AutoSlayTrigger 全局 using 源码 | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.pdb | 2026-12-12 06:22 | 否 | 12.1 | AutoSlayTrigger 的 obj 编译中间调试符号 PDB | 否 |
| AutoSlayTrigger/obj/Release/AutoSlayTrigger.sourcelink.json | 2026-12-12 06:22 | 否 | 0.2 | AutoSlayTrigger 的 SourceLink 源码映射元数据（sourcelink.json） | 否 |
| AutoSlayTrigger/obj/Release/ref/AutoSlayTrigger.dll | 2026-12-12 06:22 | 否 | 5.5 | AutoSlayTrigger 的 ref 引用程序集 DLL（编译中间产物） | 否 |
| AutoSlayTrigger/obj/Release/refint/AutoSlayTrigger.dll | 2026-12-12 06:22 | 否 | 5.5 | AutoSlayTrigger 的 refint 内部引用程序集 DLL（编译中间产物） | 否 |
| build-115/Debug/CharacterModIsolation.deps.json | 2026-12-12 05:46 | 否 | 0.4 | 0.115.0 编译版 CMI 0.5.0 的 SDK 依赖声明附属文件 | 否 |
| build-115/Debug/CharacterModIsolation.pdb | 2026-12-12 05:46 | 否 | 55.8 | 0.115.0 编译版 CMI 0.5.0 的调试符号；未被报告引用 | 否 |
| build-115/Debug/CharacterModIsolation.runtimeconfig.json | 2026-12-12 05:46 | 否 | 0.3 | 0.115.0 编译版 CMI 0.5.0 的 SDK 运行时配置附属文件 | 否 |
| f14-111.stderr | 2026-12-12 06:20 | 否 | 109.0 | 带 F14F15 开关的 P0Probe 无头尝试 stderr；仅第三方模组与无头渲染噪声 | 否 |
| f14-111.stdout | 2026-12-12 06:20 | 否 | 318.7 | 带 CMI_PROBE_F14F15 开关的 P0Probe 无头运行 stdout；仅加载到主菜单 | 否 |
| mp-host-1.stderr | 2026-12-12 20:33 | 否 | 0.2 | 0.5.0 单实例房主首次尝试 stderr；仅无头渲染 Invalid Task ID 与空纹理参数报错 | 否 |
| mp-host-1.stdout | 2026-12-12 20:33 | 否 | 13.7 | 0.5.0 单实例房主首次尝试 stdout；仅到主菜单，未启动探针流程 | 否 |
| mp-host-2.stderr | 2026-12-12 20:37 | 否 | 0.1 | 0.5.0 单实例房主第二次尝试 stderr；仅无头渲染 Invalid Task ID 告警 | 否 |
| mp-host-2.stdout | 2026-12-12 20:39 | 否 | 158.7 | 0.5.0 单实例房主第二次尝试 stdout；探针开房并按准备但无客机握手 | 否 |
| MPTestProbe/bin/Release/MPTestProbe.deps.json | 2026-12-12 20:32 | 否 | 0.4 | MPTestProbe 临时 ENet 探针的 Release 构建依赖清单 | 否 |
| MPTestProbe/bin/Release/MPTestProbe.pdb | 2026-12-12 20:41 | 否 | 14.6 | MPTestProbe 临时 ENet 探针的 Release 构建调试符号 | 否 |
| MPTestProbe/bin/Release/MPTestProbe.runtimeconfig.json | 2026-12-12 20:32 | 否 | 0.4 | MPTestProbe 临时 ENet 探针的 Release 构建运行时配置 | 否 |
| MPTestProbe/obj/MPTestProbe.csproj.nuget.dgspec.json | 2026-12-12 20:32 | 否 | 2.2 | MPTestProbe 的 NuGet 还原项目规格缓存（dgspec） | 否 |
| MPTestProbe/obj/MPTestProbe.csproj.nuget.g.props | 2026-12-12 20:32 | 否 | 1.1 | NuGet 为 MPTestProbe 生成的属性导入缓存（g.props） | 否 |
| MPTestProbe/obj/MPTestProbe.csproj.nuget.g.targets | 2026-12-12 20:32 | 否 | 0.1 | NuGet 为 MPTestProbe 生成的目标导入缓存（g.targets） | 否 |
| MPTestProbe/obj/project.assets.json | 2026-12-12 20:32 | 否 | 2.0 | MPTestProbe 的还原依赖资产解析缓存（project.assets.json） | 否 |
| MPTestProbe/obj/project.nuget.cache | 2026-12-12 20:32 | 否 | 0.2 | MPTestProbe 的 NuGet 还原结果缓存（project.nuget.cache） | 否 |
| MPTestProbe/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-12 20:32 | 否 | 0.2 | MSBuild 自动生成的 .NET 9 目标框架程序集属性源码（MPTestProbe） | 否 |
| MPTestProbe/obj/Release/MPTestProbe.AssemblyInfo.cs | 2026-12-12 20:32 | 否 | 1.0 | MSBuild 自动生成的 MPTestProbe 程序集信息源码 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.AssemblyInfoInputs.cache | 2026-12-12 20:32 | 否 | 0.1 | MPTestProbe 程序集信息输入哈希缓存（AssemblyInfoInputs） | 否 |
| MPTestProbe/obj/Release/MPTestProbe.assets.cache | 2026-12-12 20:32 | 否 | 0.1 | MPTestProbe 的资产解析缓存（assets.cache） | 否 |
| MPTestProbe/obj/Release/MPTestProbe.csproj.AssemblyReference.cache | 2026-12-12 20:32 | 否 | 19.5 | MPTestProbe 的项目程序集引用缓存（AssemblyReference） | 否 |
| MPTestProbe/obj/Release/MPTestProbe.csproj.CoreCompileInputs.cache | 2026-12-12 20:32 | 否 | 0.1 | MPTestProbe 的核心编译输入哈希缓存（CoreCompileInputs） | 否 |
| MPTestProbe/obj/Release/MPTestProbe.csproj.FileListAbsolute.txt | 2026-12-12 20:32 | 否 | 1.7 | MPTestProbe 的构建输出文件清单记录（FileListAbsolute） | 否 |
| MPTestProbe/obj/Release/MPTestProbe.dll | 2026-12-12 20:41 | 否 | 14.0 | MPTestProbe 的 obj 编译中间程序集 DLL | 否 |
| MPTestProbe/obj/Release/MPTestProbe.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-12 20:32 | 否 | 0.7 | MSBuild 为 MPTestProbe 生成的编辑器配置（GeneratedMSBuildEditorConfig） | 否 |
| MPTestProbe/obj/Release/MPTestProbe.genruntimeconfig.cache | 2026-12-12 20:32 | 否 | 0.1 | MPTestProbe 的运行时配置生成缓存（genruntimeconfig） | 否 |
| MPTestProbe/obj/Release/MPTestProbe.GlobalUsings.g.cs | 2026-12-12 20:32 | 否 | 0.3 | MSBuild 自动生成的 MPTestProbe 全局 using 源码 | 否 |
| MPTestProbe/obj/Release/MPTestProbe.pdb | 2026-12-12 20:41 | 否 | 14.6 | MPTestProbe 的 obj 编译中间调试符号 PDB | 否 |
| MPTestProbe/obj/Release/MPTestProbe.sourcelink.json | 2026-12-12 20:32 | 否 | 0.2 | MPTestProbe 的 SourceLink 源码映射元数据（sourcelink.json） | 否 |
| MPTestProbe/obj/Release/ref/MPTestProbe.dll | 2026-12-12 20:32 | 否 | 6.0 | MPTestProbe 的 ref 引用程序集 DLL（编译中间产物） | 否 |
| MPTestProbe/obj/Release/refint/MPTestProbe.dll | 2026-12-12 20:41 | 否 | 6.0 | MPTestProbe 的 refint 内部引用程序集 DLL（编译中间产物） | 否 |
| P0Probe-deployed/mod_manifest.json | 2026-12-12 06:12 | 否 | 0.3 | P0Probe-deployed 临时归属探针的部署清单（id P0Probe，0.1.0） | 否 |
| P0Probe-deployed/P0Probe.dll | 2026-12-12 06:12 | 否 | 32.0 | 0.5.0 调试期临时部署的 P0 归属探针程序集副本（0.1.0） | 否 |
| policy-probe/bin/Release/net9.0/CharacterModIsolation.dll | 2026-12-12 05:46 | 否 | 157.5 | 策略探针输出目录内的 CMI 0.5.0 引用副本（DLL） | 否 |
| policy-probe/bin/Release/net9.0/CharacterModIsolation.pdb | 2026-12-12 05:46 | 否 | 55.8 | 策略探针输出目录内的 CMI 0.5.0 调试符号副本 | 否 |
| policy-probe/bin/Release/net9.0/policy-probe.deps.json | 2026-12-12 05:08 | 否 | 0.8 | policy-probe 控制台探针的依赖清单（deps.json） | 否 |
| policy-probe/bin/Release/net9.0/policy-probe.dll | 2026-12-12 05:50 | 否 | 9.0 | 策略哈希与 JSON 往返临时控制台探针的程序集（policy-probe.dll） | 否 |
| policy-probe/bin/Release/net9.0/policy-probe.exe | 2026-12-12 05:50 | 否 | 152.5 | policy-probe 控制台探针的 Windows 应用宿主可执行文件 | 否 |
| policy-probe/bin/Release/net9.0/policy-probe.pdb | 2026-12-12 05:50 | 否 | 13.1 | policy-probe 控制台探针的调试符号 PDB | 否 |
| policy-probe/bin/Release/net9.0/policy-probe.runtimeconfig.json | 2026-12-12 05:08 | 否 | 0.3 | policy-probe 控制台探针的运行时配置（runtimeconfig.json） | 否 |
| policy-probe/obj/policy-probe.csproj.nuget.dgspec.json | 2026-12-12 05:08 | 否 | 2.2 | policy-probe 的 NuGet 还原项目规格缓存（dgspec） | 否 |
| policy-probe/obj/policy-probe.csproj.nuget.g.props | 2026-12-12 05:08 | 否 | 1.1 | NuGet 为 policy-probe 生成的属性导入缓存（g.props） | 否 |
| policy-probe/obj/policy-probe.csproj.nuget.g.targets | 2026-12-12 05:08 | 否 | 0.1 | NuGet 为 policy-probe 生成的目标导入缓存（g.targets） | 否 |
| policy-probe/obj/project.assets.json | 2026-12-12 05:08 | 否 | 2.0 | policy-probe 的还原依赖资产解析缓存（project.assets.json） | 否 |
| policy-probe/obj/project.nuget.cache | 2026-12-12 05:08 | 否 | 0.2 | policy-probe 的 NuGet 还原结果缓存（project.nuget.cache） | 否 |
| policy-probe/obj/Release/net9.0/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-12 05:08 | 否 | 0.2 | MSBuild 自动生成的 .NET 9 目标框架程序集属性源码（policy-probe） | 否 |
| policy-probe/obj/Release/net9.0/apphost.exe | 2026-12-12 05:50 | 否 | 152.5 | policy-probe 构建生成的 Windows 应用宿主可执行文件（apphost） | 否 |
| policy-probe/obj/Release/net9.0/policy-p.EF0DEC3E.Up2Date | 2026-12-12 05:50 | 否 | 0 | policy-probe 构建的零字节 Up2Date 时间戳标记（中间缓存） | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.AssemblyInfo.cs | 2026-12-12 05:50 | 否 | 1.0 | MSBuild 自动生成的 policy-probe 程序集信息源码 | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.AssemblyInfoInputs.cache | 2026-12-12 05:50 | 否 | 0.1 | policy-probe 程序集信息输入哈希缓存（AssemblyInfoInputs） | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.assets.cache | 2026-12-12 05:08 | 否 | 0.1 | policy-probe 的资产解析缓存（assets.cache） | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.csproj.AssemblyReference.cache | 2026-12-12 05:50 | 否 | 1.5 | policy-probe 的项目程序集引用缓存（AssemblyReference） | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.csproj.CoreCompileInputs.cache | 2026-12-12 05:08 | 否 | 0.1 | policy-probe 的核心编译输入哈希缓存（CoreCompileInputs） | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.csproj.FileListAbsolute.txt | 2026-12-12 05:08 | 否 | 2.3 | policy-probe 的构建输出文件清单记录（FileListAbsolute） | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.dll | 2026-12-12 05:50 | 否 | 9.0 | policy-probe 的 obj 编译中间程序集 DLL | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-12 05:08 | 否 | 0.7 | MSBuild 为 policy-probe 自动生成的 EditorConfig 配置（构建缓存） | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.genruntimeconfig.cache | 2026-12-12 05:08 | 否 | 0.1 | policy-probe 的运行时配置生成缓存（genruntimeconfig） | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.GlobalUsings.g.cs | 2026-12-12 05:08 | 否 | 0.3 | MSBuild 自动生成的 policy-probe 全局 using 源码 | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.pdb | 2026-12-12 05:50 | 否 | 13.1 | policy-probe 的 obj 编译中间调试符号 PDB | 否 |
| policy-probe/obj/Release/net9.0/policy-probe.sourcelink.json | 2026-12-12 05:50 | 否 | 0.2 | policy-probe 的 SourceLink 源码映射元数据（sourcelink.json） | 否 |
| policy-probe/obj/Release/net9.0/ref/policy-probe.dll | 2026-12-12 05:50 | 否 | 5.5 | policy-probe 的 ref 引用程序集 DLL（编译中间产物） | 否 |
| policy-probe/obj/Release/net9.0/refint/policy-probe.dll | 2026-12-12 05:50 | 否 | 5.5 | policy-probe 的 refint 内部引用程序集 DLL（编译中间产物） | 否 |
| review-20261213/p0-mgr.stderr | 2026-12-13 22:06 | 否 | 92.9 | 0.5.0 MGR 定向探针正式采样的 stderr 伴随输出 | 否 |
| review-20261213/quit-off-stderr.log | 2026-12-13 21:45 | 否 | 91.0 | 0.5.0 禁用 CMI 退出测速的 stderr 伴随日志 | 否 |
| review-20261213/quit-on-stderr.log | 2026-12-13 21:42 | 否 | 108.5 | 0.5.0 启用 CMI 退出测速的 stderr 伴随日志 | 否 |
| review-20261213/startup-off-1.stderr | 2026-12-13 21:35 | 否 | 85.9 | 0.5.0 禁用 CMI 启动测速首轮的 stderr 伴随日志 | 否 |
| review-20261213/startup-off-stderr.log | 2026-12-13 21:39 | 否 | 87.2 | 0.5.0 禁用 CMI 启动测速早期重跑的 stderr 日志 | 否 |
| review-20261213/startup-off-stdout.log | 2026-12-13 21:39 | 否 | 397.3 | 0.5.0 禁用 CMI 启动测速早期重跑的 stdout 日志 | 否 |
| review-20261213/startup-on-1.stderr | 2026-12-13 21:35 | 否 | 85.7 | 0.5.0 启用 CMI 启动测速首轮的 stderr 伴随日志 | 否 |
| review-20261213/startup-on-stderr.log | 2026-12-13 21:57 | 否 | 10.8 | 0.5.0 启用 CMI 启动测速早期失败尝试的 stderr 日志 | 否 |
| review-20261213/startup-on-stdout.log | 2026-12-13 21:57 | 否 | 24.8 | 0.5.0 启用 CMI 启动测速早期失败尝试的短 stdout 日志 | 否 |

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
| build-111/CharacterModIsolation.deps.json | 2026-12-12 03:38 | 否 | 0.4 | 0.4.0 0.111.1 构建的依赖声明文件；报告未引用 | 否 |
| build-111/CharacterModIsolation.dll | 2026-12-12 03:38 | 否 | 101.0 | 0.4.0 用 0.111.1 程序集构建并通过加载测试的交付测试 DLL | 是 |
| build-111/CharacterModIsolation.pdb | 2026-12-12 03:38 | 否 | 35.0 | 0.4.0 0.111.1 构建测试 DLL 的调试符号；报告未引用 | 否 |
| build-111/CharacterModIsolation.runtimeconfig.json | 2026-12-12 03:38 | 否 | 0.4 | 0.4.0 0.111.1 构建的运行时配置文件；报告未引用 | 否 |
| build-115/CharacterModIsolation.deps.json | 2026-12-12 03:38 | 否 | 0.4 | 0.4.0 0.115.0 编译检查构建的依赖声明文件 | 否 |
| build-115/CharacterModIsolation.dll | 2026-12-12 03:38 | 否 | 101.0 | 0.4.0 用 0.115.0 程序集仅作编译检查的 DLL，未交付 | 否 |
| build-115/CharacterModIsolation.pdb | 2026-12-12 03:38 | 否 | 35.0 | 0.4.0 0.115.0 编译检查构建的调试符号；未被引用 | 否 |
| build-115/CharacterModIsolation.runtimeconfig.json | 2026-12-12 03:38 | 否 | 0.4 | 0.4.0 0.115.0 编译检查构建的运行时配置文件 | 否 |

## 0.3.7

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| build.log | 2026-12-12 03:07 | 否 | 0.5 | 0.3.7 Release 构建日志；0 警告、0 错误；RitsuLib 0.6.19 | 是 |
| settings-before-test.json | 2026-12-12 03:08 | 否 | 0.4 | 0.3.7 无头测试前的 CMI 设置备份 | 是 |

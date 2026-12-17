# Changelog

本文件遵循 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/) 与语义化版本。版本更新日志的详细记录在 `7.ChangeLog/`，本文件只保留面向使用者的摘要。

## [0.5.8] - 2026-12-17

### Fixed

- 自动隔离角色模组时，选幕回退不再把已剔除的章节重新放回。原版没有同索引默认章节时，结果只省略该章节。真实 `wtw 1.0.0` 在隔离策略下，`GetRandomList` 与 `GetDefaultList` 都从错误的四幕恢复为原版三幕。
- 选幕补位只取未在列表中的原版默认章节，不重复追加已有章节，也不把其他模组的受保护第四层当原版回退。
- 新增 `ActModel.GetDefaultList` 后置过滤。游玩五条悟时仍保护 `wtw`，其第四层继续保留。

### Changed

- 版本升到 0.5.8。2026-12-17 23:05 完成本地打包 `CharacterModIsolation-0.5.8.zip` 并安装到默认 `mods/CharacterModIsolation`；23:57:51 发布 GitHub Release `v0.5.8`，API 确认 Latest、非草稿、非预发布，附件与安装成品一致。用户反馈在 0.115 与 0.111 各开两局实际测试无问题，RQ-004 已验收；未上传 Steam 工坊。用户于 23:00 批准搁置 `GetDefaultList` 提前清空待定上下文的条件性风险（F-02），不要求修改；原有识别、归属、设置页和七类过滤结构不变。详见 [081-R](../3.DOCS/081-R-五条悟第四层隔离修复与冲突归因更正.md)、[083-R](../3.DOCS/083-R-0.5.8打包与安装核对.md)、[084-R](../3.DOCS/084-R-0.5.8发布与实机验收收口.md)。

## [Unreleased]

### Changed

- 实机确认与 Steam 版本核对（2026-12-17，产品源码未改）：用户确认默认安装的 0.5.7 简单实测无问题；RQ-009、RQ-011 恢复为已验收，PRD 现为 23 条已验收、2 条已废止。首次核对旧 Steam 上传为 0.5.3；用户于 05:28–05:29 重新上传 0.5.7，上传器快照四个内容文件哈希与发布包一致，公开接口更新时间同步前进；本机订阅缓存尚未刷新。见 `3.DOCS/079-R`。
- 安装与验收更正（2026-12-17，产品源码未改）：用户 03:55 的实机测试实际版本经确认是 0.5.3。默认安装副本已于 04:40 从已发布的 0.5.7 ZIP 备份并升级：清单 `0.5.7`、DLL `0.5.7.0`、SHA-256 `CC04D4B0…F214D`，旧四文件备份在 `TMP/0.5.7/install-20261217/backup-0.5.3/`；0.5.7 新二进制未重新运行游戏。RQ-009、RQ-011 因后续修复不能由 0.5.3 测试验收，已回退为已实现；其余 17 条保留已验收并限定为 0.5.3 范围，现为 21 条已验收、2 条已实现、2 条已废止。见 `3.DOCS/078-R`。
- 验收与维护收尾（2026-12-17，纯文档，产品源码未改）：用户告知刚完成实机测试且没有问题，要求将其余尚未验收的有效需求全部标为已验收，并说明维护暂告一段落。PRD 的 19 条有效需求由已实现回填为已验收，合计 23 条已验收；RQ-022、RQ-024 仍已废止。此次确认未附具体版本、场景或日志；发布前核对发现默认安装目录为 0.5.3，实际测试版本未确认，历史自动证据与未覆盖边界保留。该轮未打包、未发布，版本号不变；0.5.7 随后于 2026-12-17 打包并发布，见 `3.DOCS/077-R`。
- 0.111.1 运行复验（2026-12-17，产品源码未改）：用户切换后，以当前源码和实际 0.111.1 引用重建 `candidate-111`（`4A3502E3…`）。状态探针在真实 0.111.1 进程通过 33 场景、202 断言；本地 ENet 三进程晚加入 11 项条件通过且退出码均为 0。该轮策略 `active=False`、隔离集为空，只验证握手，不表示活动过滤已验证。此前记录的 `7D132822…` 对应副本已回收，本轮重建哈希不同，差异原因未确认；见 `3.DOCS/073-R`。
- AGENTS.md 治理审计（2026-12-17）：修正当前状态、索引、旧规范取代关系、更新日志重复 `[Unreleased]` 与成品登记中的过期指向；补登 0.111.1 测试与临时产物。基线审计的 238 个应清理旧文件未回收，455 个未登记文件和 39 个状态记录待后续处理；见 `3.DOCS/073-R`。
- 文档澄清：用户于 2026-12-17 批准保留 RQ-011 为内部设计约束。旧局既有的模组卡牌、遗物、药水不会被 CMI 禁用或删改。旧存档待抽事件候选名单只供一次选择临时过滤，选择后恢复，存档保留原条目；隔离持续生效时抽到的事件与旧版相同，关闭事件隔离后原版仍可从完整原名单选择。产品源码、版本号、标签与成品未改。
- 补验与证据更正：在真实 0.115.0 双进程大厅中，用测试控制台把 Watcher 卡牌、遗物、药水写入新局，由游戏自己保存后读档；卡牌可从旧牌组打出，药水可使用，遗物可被游戏识别。真实活动策略下，归属 Watcher 的卡牌结果 91 → 0、遗物 10 → 0、药水 3 → 0，房主与客机在重载前后一致。旧报告把聚合日志中的 `removed=8 kept=39` 误归为 Watcher 专属池；实际来自 `TokenCardPool`，专属池为 83 → 0。详见 `3.DOCS/072-R`；产品行为未改。

## [0.5.7] - 2026-12-17

### Fixed

- 修复真实多人开局间歇失败：房主在客机确认 `HostSessionId` 前发出策略，客机按安全规则忽略后房主不再重发，最终 10 秒超时。客机现在有界暂存当前代次、封套字段与发送者合法的策略，不提前应用、ACK 或建立覆盖层；收到匹配 `Nonce` 的 `SessionHelloReply` 后仅恢复同 `HostSessionId` 的暂存策略并走原校验、应用与确认流程。错误会话、旧代次、会话解绑与局结束清除暂存。

### Changed

- 版本升到 0.5.7。新增 3 个状态场景，共 33 场景、202 断言；新增 0.115.0 内置多人场景、真实 UDP 丢包与主机侧重连握手驱动。`RitsuLib 0.6.23` 下限、协议 schema 2、策略哈希、存档格式、PCK 与 0.5.3 成品未改。
- RQ-011 说明补齐：保护对象为进行中运行存档内已拥有的内容，不是已完成对局记录；CMI 不会因为过滤而禁用旧牌组里的模组卡。0.5.6 保留的是旧存档待抽事件列表数据；原版角色局选择新事件时仍按隔离策略跳过模组事件。

验证：0.115.0 上最终 `candidate-115`（`5B31AC9F…`）通过 33 场景/202 断言、真实内置大厅新建局（强制客机 Hello 延迟 1.5 秒后出现暂存并在确认后应用）、真实读档、真实 host→client UDP 丢包（218 个包，约 10.54 秒握手超时，超时后 10.02 秒断线）与主机侧重连策略握手；当时日志为一次 `cards-source` 查询 `removed=8 kept=39`，曾误归 Watcher 专属池，2026-12-17 池级审计更正为 `TokenCardPool`，`WatcherCardPool` 实际 83 → 0。0.111.1 仅引用编译（`7D132822…`），未运行。完整客户端局内重连恢复原版 0.115.0 未实现；自然线程交错未完全覆盖；真实 Steam 双端不做。2026-12-17 已从当前 main 源码隔离构建并打包为 `CharacterModIsolation-0.5.7.zip`，发布到 GitHub Release `v0.5.7`；ZIP SHA-256 `3DC4A974A56C93BEC14895C3BCD89E0994EAA2923E717B9E26214BE7E775EAD4`，本次新构建 `CC04…` 未重新运行游戏，详见 [071-R](../3.DOCS/071-R-0.5.7旧存档澄清与真实场景补验.md)、[031-S](../2.PLANS/031-S-0.5.7真实场景握手与补验.md)、[072-R](../3.DOCS/072-R-0.5.7旧存档第三方内容实测与过滤证据纠偏.md)、[077-R](../3.DOCS/077-R-0.5.7发布与安装版本核对.md)。

## [0.5.6] - 2026-12-16

### Fixed

- 旧存档恢复的可变章节 `RoomSet.events` 在 `PullNextEvent` 期间不再被原地删除隔离事件。过滤只在临时列表上执行；原版选完事件后恢复原始列表与顺序，并把 `eventsVisited` 映射回原列表。异常、终结器和前缀失败均恢复。
- `INetHostGameService.DisconnectClient` 不再在编译期固定为四参数签名。运行时按当前游戏选择三参数（0.111.1）或四参数（0.115.0，第四参数带空默认值），避免同一 DLL 到旧版本运行取消超时时抛 `MissingMethodException`。

### Changed

- 项目、程序集、文件与清单版本升到 0.5.6，已打 `v0.5.6` tag；未打包成品、未发布。新增 30 场景回归中的 `old-save-pending-event-list-is-not-rewritten`；探针与本地 ENet 驱动支持按游戏版本选择引用构建，并拒绝版本不匹配的环境。
- 按用户确认，RQ-023 记为已验收；真实 Steam 双端明确不做。RQ-011 的“旧存档内容不得删改”记录为内部设计约束：旧牌组/遗物/药水未发现改写路径，待抽事件列表的改写已修复。

验证：0.111.1 上 0.115.0 引用构建 `6f6542d9...` 与 0.111.1 引用构建 `bf941aa6...` 均通过 30 场景、185 断言；0.115.0 引用构建在同一 0.111.1 通过本地 ENet 11 项条件，最终策略哈希 `64870b98...`。0.115.0 对 0.5.6 仅引用编译，0 错误、0 警告；游戏已降级，运行未重跑。详见 [070-R](../3.DOCS/070-R-0.5.6旧存档复核与兼容回归.md)、[030-S](../2.PLANS/030-S-0.5.6跨版本兼容与旧存档事件保留.md)。

## [0.5.5] - 2026-12-16

### Fixed

- 旧会话的 Policy、ACK、Abort 与 hello 回复在应用前失败关闭。房主每次绑定新会话生成随机 `HostSessionId`；客机用一次性 `Nonce` 确认当前房主会话，未确认前不应用策略或取消。
- ACK 同样捕获并核对会话代次；会话、等待、读档结果和取消记录统一由服务锁保护。主循环投递失败时不再在接收线程或计时器线程内联恢复原版大厅方法。
- 读档 ACK 到齐后观察原版 `TryBeginRunForAllPlayers` 任务，并由 `BeginRunLocally` 前缀标记真正开始；检查未开始或任务失败时清除房主覆盖层并向已收到策略的客机发取消。
- `start` 等待期间改角色后，旧等待与覆盖层失效，并通过 `ChangeCharacter` 后置补丁重新进入原版 `BeginRunForAllPlayersIfAllReady`；满足条件时立即建立新的 AttemptId/Sequence 握手。
- 取消新增 `AbortAck` 与 250 ms 重发；收到确认、客机离开或更高序号策略 ACK 时停止。10 秒仍未确认的客机被房主断开并显示 `policy-cleanup-timeout` 错误。
- 局结束后若同一网络服务继续复用，保留已确认的会话身份与客户端序号高水位；`GateRejoin` 现于单一锁内完成策略读取、等待建立与发送。

### Changed

- 握手协议升为 schema 2：`PolicyEnvelope`、`Ack`、`Abort`、`AbortAck` 携带 `HostSessionId`；新增 `run_policy_abort_ack_v2`、`run_policy_session_hello_v2`、`run_policy_session_hello_reply_v2`。策略对象与内容哈希不变。
- 三语言新增 `cmi.multiplayer.error.policy-cleanup-timeout`。项目、程序集、文件与清单版本升到 0.5.5，已打 `v0.5.5` tag；未打包成品、未发布。与 0.5.4 候选、0.5.3 不混跑。

验证：0.115.0、RitsuLib 0.6.23 无头下，最终候选 0.115 引用 `0392e73e...` 的持久探针 29 场景、178 断言通过，覆盖真实 Harmony 读档与改角色接线、局末同会话复用、取消超时断开；最终本地 ENet `final-late-join-1` 11 项条件通过，三进程退出码 0。0.111.1 使用留存引用仅编译，0 错误、0 警告，未运行。真实 Steam、真实读档/重连与多人局内内容移除仍未验证。详见 [068-T](../3.DOCS/068-T-0.5.5会话确认与取消补偿验证.md) 与 [069-R](../3.DOCS/069-R-0.5.5握手新实现独立审阅.md)。

## [0.5.4] - 2026-12-16

### Fixed

- 多人握手每次等待使用独立的 `AttemptId` 与递增 `Sequence`；ACK、Abort、超时和重试回调只对当前尝试生效。相同策略内容的重试保留原 `PolicyHash`，旧 ACK 不再完成新握手。
- `start`、`load` 等待期间实际接纳新玩家时，旧等待与房主覆盖层失效；新玩家准备后要求当前全部客机重新确认。
- 最后一名客机离开、已离开者清理或最终大厅不再满足原版开局条件时，清除等待与覆盖层，不恢复旧原版方法，也不保留无对局的只读策略。
- 客户端按同一序号处理策略、拒绝与 Abort；旧 Abort 与迟到的同轮策略不再清除或重建新迭代的覆盖层。重建 start 策略前向旧轮发送 Abort。
- ACK 回带当前 `Sequence` 和 schema，Abort 带 schema；主机拒绝序号、schema 或尝试标识不匹配的确认，不再只靠尝试标识保护当前等待。
- 设置快照以不可变 holder 单引用发布，构造期间设置失效会重算，不把旧快照标成新版本；运行上下文的集合改为冻结快照，覆盖层发布与策略存储统一锁序；卡池源缓存整体发布并在策略变化时重算。
- 卡池外层过滤异常时，按线程局部 bypass 重调原 `GetUnlockedCards`，返回符合解锁/多人约束的未过滤结果；回退自身异常时保留安全结果并限流记录。
- 异常日志的失败去重按策略纪元重置；同一纪元同类只记首次完整异常，新纪元再次记录。

### Changed

- 握手消息升为 `run_policy_v2`、`run_policy_ack_v2`、`run_policy_abort_v2`，策略对象内容哈希不变；旧、新协议混用按失败关闭，不放行。
- 项目、程序集、文件与清单版本升到 0.5.4，已打 `v0.5.4` tag；未打包成品、未发布。R-02 至 R-05 仍未修。
- 新增并扩展受跟踪的状态/并发探针源码与本地 ENet 驱动；探针不进入产品 DLL、PCK、ZIP。0.115.0 最终 `final-probe-2` 16 场景、104 断言通过；本地 ENet `late-join-5` 通过，使用 F-12 改动前候选；0.111.1 仅编译。详见 [066-R](../3.DOCS/066-R-0.5.4相邻边界说明与F-09至F-17核对.md) 与 [067-R](../3.DOCS/067-R-0.5.4边界独立复核与剩余事项.md)。

## [0.5.3] - 2026-12-15

### Fixed

- 修复 `Orobas.SeaGlassOptions` 的字符列表过滤入口未捕获异常的问题。注入异常现在留在 `AllCharactersPostfix` 内，按 `orobas-characters` 记录并保留原列表；最终选项过滤继续单独保护。
- 降级日志按类别限流，只记录同一类别的首次失败，避免热路径一次故障写入多条相同异常。
- 卡池源缓存只在完整过滤数组计算成功后提交；计算抛异常时不会留下已更新键但结果不完整的缓存。

### Changed

- Orobas 作用域内部的列表过滤、遗物池/药水池清空判定和其他过滤 catch 统一使用 `FilterLog.Failed`；可能部分修改状态的房间生成日志不声称列表未变化。
- RitsuLib 清单下限更新到 0.6.23；项目、程序集、文件和清单版本更新到 0.5.3。

验证：0.115.0、RitsuLib 0.6.23、无头 AutoSlay 下，最终 0.5.3 DLL `82e3dfd0...` 的 13 项故障注入全部通过，44 次命中、12 条限流日志；故障查询与未过滤基线逐项一致，9 项基线含实际移除。两轮均继续到第 14 层并正常退出。0.111.1 使用留存程序集与 RitsuLib 0.6.23 编译，0 警告、0 错误；最终 DLL 未在 0.111.1 运行。完整记录见 [060-E](../3.DOCS/060-E-RQ-012过滤器故障注入验收.md)。

## [0.5.2] - 2026-12-14

### Fixed
- Rebuild the start policy when a peer leaves during the policy handshake. Exclude the departed NetId and require fresh acknowledgements from the remaining peers.
- Ignore peer-leave events from a lobby other than the active waiting lobby. Load policies remain derived from saved players.
- Ignore delayed acknowledgements for the superseded policy hashes across the rebuild chain.
- During rejoin/load handshakes, ignore departures of peers outside the waiting set; do not cancel the original request.
- Keep the start-only rule that an already-acknowledged policy peer leaving schedules a rebuild.

### Changed
- Unified the RitsuLib minimum version at 0.6.22 and added SPEC v0.13 SP-216.
- Added runtime probes for `Orobas.SeaGlassOptions`, the character pool, and both `Orobas.GenerateInitialOptions` branches; probe failures now fail the test runner.
- Rebuilt the 0.5.2 candidate against the stored 0.111.1 `sts2.dll` and RitsuLib 0.6.22; repacked and tagged without a GitHub Release.

### Validation
- 0.111.1: compiled with 0 warnings and 0 errors against the stored 0.111.1 `sts2.dll` and RitsuLib 0.6.22; runtime was not rerun in this dependency retest.
- 0.115.0: RitsuLib 0.6.22; 66 patches, 0 failed; automatic MGR context protected MGR and isolated the other four character mods; Splash, Orobas, and Colorful Philosophers probes passed. Prior full three-act, manual, category, performance, and local ENet results remain from the 0.6.21 candidate. Real Steam transport, save load/reconnect, and in-run multiplayer content removal remain unverified.


## [0.5.1] - 2026-12-13

### Fixed

- Orobas 的 Sea Glass 最终选项按角色归属再过滤；4 个角色模组时不再泄漏被隔离的 Koishi。
- 多人读档策略读取全部存档玩家；未连接玩家不再被漏掉并进入隔离集。
- 会话切换时清理旧策略覆盖层与等待状态。
- 玩家离开、断线、取消准备使当前策略握手失效或移除等待。
- 策略确认后在锁外恢复原版开局回调，避免持锁执行 UI/网络路径。

### Changed

- RitsuLib 清单下限更新到 0.6.21；项目版本、程序集版本、文件版本升到 0.5.1。
- 去掉策略覆盖层路径中的重复规范化。

### Verified

- 0.111.1 Release：0 错误、0 警告；66 个补丁、0 失败；自动识别 4 个角色模组。
- 0.111.1 MGR + 4 角色模组：Orobas 最终 6 个选项，Koishi/Watcher 不出现。
- 0.111.1 读档策略探针：存档 2 人，未连接的 999 号玩家包含在策略中。
- 0.111.1 本地 ENet：房主与客机同策略哈希，客机应用并确认。
- 0.115.0 参考程序集：0 错误、0 警告；未运行。

### Known limits

- 真实 Steam 双端、内容一致性、读档、重连、会话切换、取消准备未运行。
- Orobas 修复只验证选项生成，未点击奖励检查牌组。
- 0.5.1 未发布 GitHub Release。

## [0.5.0] - 2026-12-13

### Added

- Optional multiplayer isolation, off by default. Only the host decides whether a run uses it.
- Host-resolved policy with source, seven category switches, protected/isolated mod sets, player roles, game/CMI/RitsuLib/modset versions, and a policy hash.
- RitsuLib Sidecar policy and acknowledgement messages; clients apply a memory-only overlay.
- Rejoin policy resend; load-run policy renegotiation; visible errors when the handshake fails.

### Changed

- Multiplayer runs without a host policy do not filter and do not fall back to local settings.
- Client `settings.json` is never written. The settings page is read-only while a policy is active.
- Random and rotating characters are rejected when multiplayer isolation is enabled.

### Verified

- 0.111.1 headless load: 56 patches, 0 failures; settings page registered; policy service ready.
- 0.115.0 compile: 0 errors, 0 warnings; runtime not tested.
- Policy hash probe: deterministic, stable across JSON roundtrip.
- 0.111.1 local two-instance ENet: host policy sent, client acknowledged, same hash, same seed, client settings file unchanged.

### Known limits

- Real Steam two-client handshake, content consistency, load, rejoin, and 0.115 runtime are not yet verified.
- 0.5.0 is published as experimental multiplayer; do not call it multiplayer-verified until those tests pass.

## [0.4.0] - 2026-12-12

### Added

- 设置页优先显示已启用 Steam 创意工坊模组在当前游戏语言下的标题。
- 17 种游戏语言到 Steam UGC 语言代码的显式映射。
- 单语言标题缓存、查询代次、语言切换清空与失败回退。

### Changed

- 标题查询只在首次打开设置页并构建列表时触发；一次批量查询。
- 自动模式保留 ` · 模组ID`；手动模式只显示标题或清单名。
- 标题只用于显示；隔离行为未改。

### Verified

- 0.111.1 与 0.115.0 程序集各构建一次：0 错误、0 警告。
- 0.111.1 无头加载：52 补丁、0 失败；设置页注册；启动不查询。
- 0.115.0 设置页标题由用户确认语言正常。
- 0.111.1 构建 DLL 在 0.115.0 无头加载：54 补丁、0 失败；设置页注册；启动不查询。
- 临时探针：43 个工坊 ID、42 个标题、`zhs -> schinese`；探针已删除。
- 证据见 `3.DOCS/041-E-0.4.0工坊标题测试.md`。

### Known limits

- 0.111.1 设置页标题未验证。
- 三语言切换、查询后刷新与旧回调未逐项验证。
- 失败、离线、本地模组回退与旧语言回调未运行。

## [0.3.7] - 2026-12-12

### Added

- 手动候选过滤开关与候选列表之间增加「隔离对象」标题和说明。
- 说明明确：上方开关只筛选列表，不改变哪些模组被隔离。
- `eng`、`zhs`、`zht` 三种语言同步。

### Changed

- 手动区增加独立标题与说明行；隔离集合、保护集、内容过滤与识别来源未改。

### Verified

- 0.111.1 构建：0 错误、0 警告；RitsuLib 0.6.19。
- 0.111.1 无头：0.3.7.0；52 补丁、0 失败；本地化 51 条；设置页注册；主菜单就绪。
- 证据见 `3.DOCS/040-E-0.3.7列表说明测试.md`。

### Known limits

- 视觉、开关切换后的即时刷新未由无头测试覆盖。
- 0.115.x 运行回归未执行。

## [0.3.6] - 2026-12-11

### Added

- 手动模式设置页新增「只显示检测到的角色模组」开关；默认关闭，自动模式不可见。
- 打开后，手动候选列表只显示已启用的检测到角色模组与已勾选模组；已勾选但未检测到的模组继续显示，便于取消勾选。
- 三语言文本与空状态提示。

### Changed

- `SettingsModel` 与设置快照增加 `ManualOnlyDetected`；旧设置文件缺字段时读取为 `false`。
- 手动模式只在开关打开时为设置页候选列表构建自动分类；隔离集合仍只读取 `ManualModIds`。
- 生产日志增加 `manualOnlyDetected` 与 `manualVisible`。

### Verified

- 0.111.1 构建：0 错误、0 警告；RitsuLib 0.6.19。
- 开关关闭：57 个已启用模组，`autoCharacter=0`，`manualVisible=57`；未构建设置页自动分类。
- 开关打开：检测 4 个角色模组，`manualVisible=4`，结果 `[Koishi,MGRMod,STS1Port,Watcher]`。
- 日志：`[patches] installed=52 failed=0`；设置页注册成功。
- 证据见 `3.DOCS/038-E-0.3.6手动候选过滤测试.md`。

### Known limits

- 视觉未验证；开关位置、默认状态、自动模式隐藏需要用户确认。
- 0.115.x 运行回归未执行。
- 开关打开或关闭后的 UI 即时刷新未在无头环境驱动。

## [0.3.5] - 2026-12-11

### Changed

- 兼容目标改为 Slay the Spire 2 `0.111.1`、`0.115.x`；`0.114.x` 转为历史。
- RitsuLib 最低版本改为 `0.6.19`。
- 版本号、程序集版本与清单更新为 `0.3.5`。
- 过滤源码未改；本版本只调整元数据、构建基线与文档。

### Verified

- RitsuLib 版本检查：本机 0.6.19，清单下限 0.6.19，0 警告。
- 0.115.0 实际程序集构建：0 错误、0 警告。
- 0.111.1 实际程序集构建：0 错误、0 警告。
- 0.115.0 用 0.111.1 程序集构建的 DLL 无头加载：54 补丁、0 失败；设置页注册；自动识别 5 个角色模组。
- 0.111.1 加载：52 补丁、0 失败；设置页注册；自动识别 4 个角色模组。
- 0.111.1 原版摄政短局：MGR/Watcher/Koishi 卡池 0；Splash 候选 129、模组 0；色彩哲学家 3 个原版选项。
- 0.111.1 MGR 自动短局：MGR 卡池 91；Watcher/Koishi 0；保护 `MGRMod`，隔离 `Koishi,STS1Port,Watcher`。
- 0.115.0 定向内容审计：原版角色局角色 6、遗物 151、药水 3、卡牌源 18，事件/遭遇/先古无隔离模组残留；MGR/Watcher 卡池 0；Splash 候选 0 残留。证据见 `3.DOCS/037-E-0.3.5测试记录.md`。

### Known limits

- 0.111.1 与 0.115.0 的内容审计都是短局/定向探针，不是完整三幕；不写成完整兼容验收。
- 0.111.1 的 Orobas 实际 `GenerateInitialOptions` 未抓取；原始 `SeaGlassOptions` 探针仍见 Koishi。

### Release

- GitHub Release `v0.3.5`：https://github.com/Rim-World/STS2Mod-Character-Mod-Isolation/releases/tag/v0.3.5
- 附件 `CharacterModIsolation-0.3.5.zip`，SHA-256 `58278e0e021398a68d5d055290293f136bf5351054af7f8ebd14942415b8e2cb`。

## [0.3.4] - 2026-12-03

### Changed

- 设置页手动列表每项只显示模组名称，移除「作为角色模组」前缀与 ID 副标题。
- 删除手动模式下重复的「已启用模组」标题；保留当前角色所属模组的保护说明。
- 更新设置页说明：「自动模式对自动检测到的角色模组生效。手动模式会对所有勾选的模组生效。」
- 英语、简体中文、繁体中文三份本地化同步更新；删除不再使用的文案键。
- 版本号与清单更新为 0.3.4。

### Verified

- `dotnet build -c Release`：0 错误、0 警告。
- 0.111.1 无头加载：CMI 0.3.4.0 正常初始化；50 补丁、0 失败；设置页注册；zhs 本地化 45/45 命中。
- 用户于 2026-12-03 19:21 进游戏查看设置页，确认视觉与文案无误；游戏日志无 CMI 异常。

## [0.3.3] - 2026-12-03

### Fixed

- 局内修改总开关、自动/手动来源或手动勾选后，运行上下文立即重新计算；不再沿用旧缓存。
- 过滤局开始前预热章节遭遇/事件派生缓存；关闭遭遇或事件分类后可以恢复完整宿主列表。

### Changed

- 设置版本改为原子递增；运行上下文缓存键包含设置版本。
- 版本号与清单更新为 0.3.3。

### Verified

- 0.114.0 原版摄政定向探针：总开关关闭/打开、手动 `{Watcher}`、首次读取遭遇缓存后关闭/重新开启分类均通过。
- 0.111.1 同一 0.3.3 包直连复验：50 补丁、0 失败；F-14/F-15 PASS；未做性能测量。
- 性能实测：`InstallAll` 109.5 ms；多数过滤平均低于 0.1 ms；房间生成合成路径 284 us 超目标；仅 0.114.0 Debug。见 `3.DOCS/031-E-F14-F15修复与性能实测.md`。

### Known limits

- 0.3.3 未重新走 023-R 的 A-01 至 A-09；A 项结果针对 0.3.2。
- 多人模式与完整三幕不纳入验收（2026-12-03 用户决定）。
- B-02 旧存档、B-05 随机角色、B-06 性能等仍为选验项，不作为发布门槛。

## [0.3.2] - 2026-12-03

### Added

- 新增 mod 封面 `mod_image.png` 和封面资源包 `CharacterModIsolation.pck`；游戏模组信息面板从 PCK 读取 420×420 封面，Steam 工坊使用 960×960 预览图。

### Changed

- `author` 改为两行：`steam@再玩小卡组找人弄你` 与 `github@Rim-World`。
- 设置页说明改为「设置改动立即生效；已经生成或保存的内容不会重算」，与当前即时读取设置的行为一致。
- 新增 SPEC v0.8 SP-138；旧存档内容保留继续按 SP-119 处理，不重过滤。

### Fixed

- 章节房间生成不再绕过事件、遭遇、先古分类开关。
- 多人判定读取网络会话类型，一个人的 Host/Client 会话不再被当作单人局。
- `RunContext` 的 RunState、网络服务、保护集、隔离集与策略纪元统一加锁。
- 主菜单补丁安装后预热全部卡池 `AllCardIds`，避免过滤结果污染宿主反向索引。
- 动态补丁沿继承链寻找第一个非抽象实现，并按方法去重。
- 空事件/遭遇列表不再进入“全移除”警告路径。

### Verified

- 0.3.2 构建：0 错误、0 警告。
- 0.114.0 主菜单：0.3.2 加载、设置页注册、卡池反向索引预热。
- 运行验证结果以本轮测试日志为准；未测试的多人边界见 README 验证状态。

## [0.3.1] - 2026-12-02

### Changed

- 兼容目标改为 Slay the Spire 2 `0.111.1` 与 `0.114.x`；`0.113.1` 只保留历史验证记录。
- 最低游戏版本改为 `0.111.1`。
- RitsuLib 最低版本改为 `0.6.16`，与当前 `compat/0.114.0` 变体包一致。

### Fixed

- 构建部署目标在 DLL 被游戏占用时现在会使构建失败，不再静默保留旧 DLL；清单复制同样使用 `ErrorAndStop`。

### Verified

- 0.114.0 主菜单预检：0.3.1 加载、52 个补丁安装、0 失败；设置页注册。
- 0.114.0 原版摄政完整局：3 幕 49 层 victory，退出码 0，498 秒；`cards-source removed=11 kept=39`；飞溅 165 候选、0 模组。
- 0.114.0 MGR/Watcher 短局：各自保护当前角色模组、隔离对方；飞溅候选 197、0 模组；180 秒主动结束。
- 0.114.0 同进程三连局：MGR 池 0→91→91，Watcher 池 0→0→0，退出码 0。

### Known limits

- 当前实际程序集为 0.111.1；0.114.0 已验证。
- 0.111.1 已完成加载、原版完整局、P4 与 MGR 短局。
- MGR/Watcher 的 0.114 测试为短局，不是完整三幕。
- 设置页视觉、选人界面、旧存档、多人、随机角色尚未完成人工验收。

## [0.3.0] - 2026-11-23

### Added

- 模组角色局保护当前角色所属模组，隔离其他角色模组。
- `RunContext` 增加 `ProtectedModIds`、`IsolatedModIds`、`CurrentCharacterOwner` 与 `PolicyVersion`。
- 设置页自动状态增加「本局保护此模组」，手动勾选文案改为「作为角色模组」。
- 日志记录模式、当前角色归属、保护集、隔离集与策略版本。

### Changed

- 原版角色局仍然隔离全部角色模组内容。
- 手动模式把勾选模组视为角色模组集合；未勾选模组不参与过滤。
- 隔离集为空时不启用过滤，当前角色内容保留。

### Fixed

- `SourceCache` 只按源数组判断导致跨局串用：同一进程自动模式建缓存后，手动仅保护 Watcher 时 MGR 池仍返回 0。缓存现在按 `PolicyEpoch` 与设置版本重建。
- 0.113.1 的 `AllCards` 源缓存热路径读取 `PolicyVersion`，会在开局 UI 预暖期间反复刷新运行上下文并卡住。改用不触发上下文刷新的 `PolicyEpoch`。

### Verified

- 0.111.1：自动 MGR 局 `MGR 91 / Watcher 0`；自动 Watcher 局反向成立。
- 0.111.1：手动 `{MGRMod,Watcher}` 的 MGR 局通过；手动 `{MGRMod}` 的 MGR 局 `active=False reason=manual-no-other`。
- 0.111.1：两局缓存 Run B 的 MGR 池 91；0.3.0.0 加载、50 补丁、0 失败。
- 0.111.1：最终 DLL 自动 MGR 保护集正确，MGR 池 91、Watcher 池 0、Token 17；推进到 floor 31 后被 MGR 自身 `ShowChanneledNote` 越界中止。
- 0.113.1：自动 Watcher 与自动原版摄政均 3 幕 49 层 victory，退出码 0；两局缓存 Run B 的 MGR 池 91。
- 0.113.1：自动 MGR 保护集审计通过；全跑被 MGR 自身的 `ShowChanneledNote` 越界异常中止。

### Known limits

- 直接读取 `ModelDb` 全局集合仍会看到其他角色模组内容。
- 飞溅、万花筒、Orobas、色彩哲学家与设置页视觉尚未在 0.3.0 逐项复跑。
- MGR 完整局在 0.111.1 与 0.113.1 均受 MGR 0.8.1 自身异常影响。

## [0.2.0] - 2026-11-17

### Added

- 自动模式设置页显示检测到的角色模组：名称、ID、分类、依据与本局过滤状态。
- 仅检测已启用模组；自动识别、手动列表、日志与缓存排除禁用模组。
- 自动模式设置页的空状态与重新检测刷新。
- 0.111.0 兼容目标与 RitsuLib 0.6.14 编译入口。
- 依赖最低版本提高到 RitsuLib 0.6.14；新增 `tools/check-ritsu-version.ps1` 检查本机版本与清单下限。
- 单 DLL 兼容 0.111、0.113 的构建说明。
- 同一 DLL 在 0.111.1、0.113.1 完成加载与 AutoSlayer；0.113.1 摄政 A10 胜利，`removed=1 kept=6`。
- 强制 MGR 角色局验证不隔离：`cmi_active=False reason=mod-character`，MGR 卡组与奖励保留。

### Changed

- 兼容范围改为 0.111.0、0.113.1；0.107.1 停止支持。
- 设置页自动模式只显示已启用且被识别为角色模组的条目；手动模式只显示已启用模组。
- 清单最低版本改为 0.111.0。
- 清单依赖最低版本改为 RitsuLib 0.6.14。

### Removed

- 0.107.1 兼容承诺。

## [0.1.0] - 2026-11-17

### Added

- 项目文件体系：PRD、PLANS、DOCS、ADR、SDD、SPEC、ChangeLog、TMP、TEST、OUTPUT、TOOLS、PRIVACY。
- 可行性调研：角色模组识别 + 三层内容过滤方案。
- 三版本 API 对照：0.107.1、0.111.0、0.113.1。
- 隔离行为规范 0.1 草案。
- 隔离行为规范 0.2 草案：只隔离角色模组内容；新增角色模组自动识别与手动选择。
- 性能影响静态预估：启动、运行时与内存。
- 0.1.0 运行时骨架：入口、设置数据、动态补丁安装、日志、版本校验。
- 自动识别：`ModelDb.AllCharacters` + 具体 `CharacterModel` 子类扫描 + 程序集归属。
- 手动选择：仅隔离勾选集合，完全跳过自动识别。
- 卡牌、遗物、药水、遭遇、事件、先古、章节过滤。
- Orobas Sea Glass 角色列表局部过滤。
- RitsuLib 设置页、自动/手动模式、模组勾选列表、中简繁文案。

### Changed

- 过滤范围由「所有非游戏内容」改为「角色模组内容」；纯卡牌、纯遗物等非角色模组内容保留。
- 隔离来源改为自动/手动互斥；手动模式完全跳过自动识别，只隔离勾选模组。
- 新增 `RQ-019`、`ADR-007`、`008-M` 角色模组识别计划。
- v1 不实现严格生成出口过滤、多人开启开关与工坊上传；只交付本地包。

### Fixed

- 卡牌池过滤补丁误注册为前置补丁，导致 Token 卡池中的角色模组卡未被移除；改为后置补丁。
- 增加 `CardPoolModel.AllCards` 源级过滤：仅挂 `GetUnlockedCards` 后置时，实际查询仍能看到 11 张模组 Token 卡；源级过滤后 Token 池 50→39，直接与反射查询均为 0 残留。
- 0.113.1 完整原版局：摄政、3 幕、victory、退出码 0；卡牌分类 717 个、模组归属 0，全部分类 0 残留。

### Removed

- 无。

## 0.1.0 历史说明

- 以上为 0.1.0 初始骨架阶段的历史记录，不表示当前版本或当前验收状态。
- 0.1.0 当时没有正式发布；后续发行与验证状态见本文件较新的版本段。

# 测试文件登记

- 建立时间：2026-11-17 02:16
- 当前版本：0.3.4（含 0.115.0 预检）
- 说明：0.3.4 在 0.111.1 完成两次无头加载，并由用户进游戏确认设置页；0.115.0 完成一次无头加载（54 补丁、0 失败），AutoSlayer 被发行版门禁阻止，未形成内容级证据。0.3.3 在 0.114.0 完成历史定向探针与性能实测。原始 `.stdout`/`.err`/`.exit` 按 `.gitignore` 保留本地。
- 保留边界：0.3.3、0.3.4、0.3.5 为最近三个版本；0.3.2 及更早的测试文件仍保留，待后续按引用和复用标记清理。
- 清理记录：2026-12-03 09:34，22 个 `8.TEST` 目标、3.79 MiB；清单与结果见 [033-R](../3.DOCS/033-R-逐文件登记与旧版本清理.md)。

## 0.3.4

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| 20261203-1921-manual-ui-check.log | 2026-12-03 19:21 | 否 | 347 | 用户进游戏确认设置页；CMI 50 补丁、0 失败、设置页注册、zhs 45/45；无 CMI 异常 | 是 |
| 20261211-1925-115-headless.stdout | 2026-12-11 19:25 | 否 | 339 | 0.3.4 在 0.115.0 无头加载；54 补丁、0 失败、设置页注册、5 个角色模组自动识别；RitsuLib 0.114 分支 | 是 |
| 20261211-1925-115-headless.stdout.err | 2026-12-11 19:25 | 否 | 76 | 同次 0.115.0 无头加载 stderr；含其他模组既有错误 | 是 |
| 20261211-1925-115-headless.game.log | 2026-12-11 19:25 | 否 | 409 | 同次 0.115.0 无头加载 Godot 日志；CMI 主菜单与补丁记录 | 是 |
| 20261211-115-precheck-build-111.log | 2026-12-11 19:33 | 否 | 1 | 0.111.1 程序集编译预检；0 错误；1 个 RitsuLib 下限警告 | 是 |
| 20261211-1930-115-autoslay-s1.stdout | 2026-12-11 19:30 | 否 | 339 | 0.115.0 AutoSlayer 尝试；发行版门禁未解除，未进入跑局；负证据 | 是 |
| 20261211-1930-115-autoslay-s1.stdout.err | 2026-12-11 19:30 | 否 | 92 | 同次 AutoSlayer 尝试 stderr；未进入跑局 | 否 |
| 20261211-1945-115-autoslay-probe.stdout | 2026-12-11 19:45 | 否 | 320 | 0.115.0 临时探针 AutoSlayer 尝试；加载期退出，未形成产品证据；负证据 | 是 |
| 20261211-1945-115-autoslay-probe.stdout.err | 2026-12-11 19:45 | 否 | 85 | 同次探针尝试 stderr；含其他模组既有错误 | 否 |
| 20261203-1910-headless.stdout.err | 2026-12-03 19:10 | 否 | 104 | 同次首轮 stderr；含其他模组既有错误 | 否 |
| 20261203-1910-headless.exit | 2026-12-03 19:10 | 否 | 0 | 同次首轮超时退出记录；空文件 | 否 |
| 20261203-1912-headless.stdout | 2026-12-03 19:14 | 否 | 305 | 0.3.4 第二轮 0.111.1 无头加载；到达主菜单、50 补丁、设置页注册、zhs 45/45 | 是 |
| 20261203-1912-headless.stdout.err | 2026-12-03 19:14 | 否 | 86 | 同次第二轮 stderr；含其他模组既有错误 | 是 |
| 20261203-1912-headless.exit | 2026-12-03 19:14 | 否 | 0 | 同次第二轮超时退出记录；空文件 | 否 |

## 0.3.3

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| 20261203-0704-f14f15.stdout | 2026-12-03 07:04 | 否 | 335.3 | 首次 F-14/F-15 无计时测试；总开关、手动来源、首次缓存访问通过 | 是 |
| 20261203-0704-f14f15.stdout.err | 2026-12-03 07:04 | 否 | 81.7 | 同次测试 stderr；含其他模组既有错误 | 是 |
| 20261203-0704-f14f15.exit | 2026-12-03 07:04 | 否 | 0 | 同次测试退出记录；空文件 | 是 |
| 20261203-0707-f14f15-perf.stdout | 2026-12-03 07:07 | 否 | 335.6 | 首次计时尝试；F-14/F-15 通过；Harmony 计时安装失败 | 是 |
| 20261203-0707-f14f15-perf.stdout.err | 2026-12-03 07:07 | 否 | 83.3 | 同次计时尝试 stderr；含 Harmony 计时失败 | 是 |
| 20261203-0707-f14f15-perf.exit | 2026-12-03 07:07 | 否 | 0 | 同次计时尝试退出记录；空文件 | 是 |
| 20261203-0711-f14f15-perf2.stdout | 2026-12-03 07:11 | 否 | 337.0 | F-14/F-15 与首次有效性能计时；InstallAll、过滤类别数据 | 是 |
| 20261203-0711-f14f15-perf2.stdout.err | 2026-12-03 07:11 | 否 | 81.1 | 同次计时 stderr | 是 |
| 20261203-0711-f14f15-perf2.exit | 2026-12-03 07:11 | 否 | 0 | 同次计时退出记录；空文件 | 是 |
| 20261203-0714-f14f15-perf3.stdout | 2026-12-03 07:14 | 否 | 337.3 | F-14/F-15、首次访问缓存与稳态性能主证据；性能报告 031-E 引用 | 是 |
| 20261203-0714-f14f15-perf3.stdout.err | 2026-12-03 07:14 | 否 | 83.5 | 同次性能主证据 stderr | 是 |
| 20261203-0714-f14f15-perf3.exit | 2026-12-03 07:14 | 否 | 0 | 同次性能主证据退出记录；空文件 | 是 |
| 20261203-0716-final-f14f15.stdout | 2026-12-03 07:16 | 否 | 335.8 | 0.3.3 最终回归：52 补丁、act prewarm、F-14/F-15 通过；无计时代码 | 是 |
| 20261203-0716-final-f14f15.stdout.err | 2026-12-03 07:16 | 否 | 83.5 | 最终回归 stderr | 是 |
| 20261203-0716-final-f14f15.exit | 2026-12-03 07:16 | 否 | 0 | 最终回归退出记录；空文件 | 是 |
| 20261203-0731-111-f14f15.stdout | 2026-12-03 07:33 | 否 | 306 | 0.111.1 首次 F-14/F-15；F-14 通过，F-15 目标未命中，INCONCLUSIVE；保留负证据 | 是 |
| 20261203-0731-111-f14f15.stdout.err | 2026-12-03 07:33 | 否 | 111 | 同次测试 stderr；含其他模组版本门错误 | 是 |
| 20261203-0731-111-f14f15.exit | 2026-12-03 07:33 | 否 | 0 | 同次测试退出记录；空文件；脚本报告未超时 | 是 |
| 20261203-0731-P0Probe-build-111.log | 2026-12-03 07:31 | 否 | 3.3 | P0Probe 0.111.1 首次构建；0 错误、5 个既有可空性警告 | 是 |
| 20261203-0733-111-f14f15b.stdout | 2026-12-03 07:35 | 否 | 322 | 0.111.1 F-14/F-15 复验通过；0.3.3.0、50 补丁、0 失败；031-E 引用 | 是 |
| 20261203-0733-111-f14f15b.stdout.err | 2026-12-03 07:35 | 否 | 108 | 同次复验 stderr；含其他模组版本门错误 | 是 |
| 20261203-0733-111-f14f15b.exit | 2026-12-03 07:35 | 否 | 0 | 同次复验退出记录；空文件；脚本报告未超时 | 是 |
| 20261203-0733-P0Probe-build-111b.log | 2026-12-03 07:33 | 否 | 3.3 | P0Probe 目标选择修正后的 0.111.1 构建；0 错误、5 个既有警告 | 是 |
| run-f14f15.ps1 | 2026-12-03 07:09 | 否 | 1.0 | F-14/F-15 无头测试包装；启动游戏、超时终止、写退出文件 | 是 |

## 0.3.2

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| 20261203-0.3.2-verify.txt | 2026-12-03 01:20 | 否 | 2.9 | 0.3.2 可提交断言摘要：构建、主菜单、原版/MGR 短局、单 DLL、包哈希与未覆盖边界 | 是 |
| 20261203-0110-regent-short.stdout | 2026-12-03 01:09 | 否 | 545 | 0.114.0 原版摄政短局；0.3.2.0、52 补丁、0 失败、预热 15 池、cards-source 11/39；180 秒超时 | 是 |
| 20261203-0110-regent-short.game.log | 2026-12-03 01:09 | 否 | 29 | 同一短局的 Godot 日志 | 是 |
| 20261203-0110-regent-short.stdout.err | 2026-12-03 01:09 | 否 | 92 | 同一短局的 stderr；含其他模组既有错误 | 是 |
| 20261203-0110-regent-short.exit | 2026-12-03 01:09 | 否 | 0 | 测试驱动超时退出记录；空文件，超时状态以脚本输出为准 | 是 |
| 20261203-0114-mgr-short.stdout | 2026-12-03 01:12 | 否 | 530 | 错误目标 `MGR` 的测试；P0Probe 落到铁甲战士；保留为测试参数错误证据 | 是 |
| 20261203-0114-mgr-short.game.log | 2026-12-03 01:12 | 否 | 21 | 同一错误目标测试的 Godot 日志 | 否 |
| 20261203-0114-mgr-short.stdout.err | 2026-12-03 01:12 | 否 | 79 | 同一错误目标测试的 stderr | 否 |
| 20261203-0114-mgr-short.exit | 2026-12-03 01:12 | 否 | 0 | 同一错误目标测试的超时记录；空文件 | 否 |
| 20261203-0117-mgr-short2.stdout | 2026-12-03 01:15 | 否 | 541 | MGR 正确目标短局；保护 MGR、隔离 Watcher；cards-source 8/42；180 秒超时 | 是 |
| 20261203-0117-mgr-short2.game.log | 2026-12-03 01:15 | 否 | 23 | 同一 MGR 短局的 Godot 日志 | 是 |
| 20261203-0117-mgr-short2.stdout.err | 2026-12-03 01:15 | 否 | 79 | 同一 MGR 短局的 stderr；含其他模组既有错误 | 是 |
| 20261203-0117-mgr-short2.exit | 2026-12-03 01:15 | 否 | 0 | 测试驱动超时记录；空文件 | 是 |
| 20261203-0125-regent-111dll.stdout | 2026-12-03 01:18 | 否 | 515 | 0.111.1 编译 DLL 在 0.114.0 的原版短局；52 补丁、预热 15 池、cards-source 11/39；150 秒超时 | 是 |
| 20261203-0125-regent-111dll.game.log | 2026-12-03 01:18 | 否 | 16 | 同一交叉验证短局的 Godot 日志 | 是 |
| 20261203-0125-regent-111dll.stdout.err | 2026-12-03 01:18 | 否 | 91 | 同一交叉验证短局的 stderr | 是 |
| 20261203-0125-regent-111dll.exit | 2026-12-03 01:18 | 否 | 0 | 测试驱动超时记录；空文件 | 是 |
| pck-cover-test/ | 2026-12-03 05:52 | 否 | 7134 | 封面 PCK 验证工具与产物：ImageTexture `.res`、`.import`、slim PCK、headless `ResourceLoader` 测试；按文件夹登记 | 是 |
| 20261203-0555-cover-pck-verify.txt | 2026-12-03 05:55 | 否 | 1.6 | 封面 PCK 验证摘要：清单、PCK 哈希、构建、headless 资源加载与发布包哈希 | 是 |

## 0.3.1

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| 20261202-2020-114-smoke.log | 2026-12-02 20:16 | 否 | 0 | 尝试写入的 Godot 日志；实际未写入，stdout 为主证据 | 否 |
| 20261202-2020-114-smoke.stdout | 2026-12-02 20:17 | 否 | 382 | 0.114.0 主菜单加载；0.3.1.0、52 补丁、0 失败、设置页注册 | 是 |
| 20261202-2023-114-vanilla.stdout | 2026-12-02 20:27 | 否 | 1038 | 0.114.0 原版摄政完整局；49 层 victory，498 秒；卡牌源 11/39；飞溅 165 候选、0 模组 | 是 |
| 20261202-2032-114-mgr.stdout | 2026-12-02 20:31 | 否 | 511 | 0.114.0 MGR 短局；保护 MGR、隔离 Watcher；卡牌源 8/42；飞溅 197 候选、0 模组；180 秒主动结束 | 是 |
| 20261202-2036-114-cache3.stdout | 2026-12-02 20:32 | 否 | 439 | 0.114.0 同进程三连局；MGR 池 0→91→91，Watcher 池 0→0→0；退出码 0 | 是 |
| 20261202-2038-114-watcher.stdout | 2026-12-02 20:35 | 否 | 672 | 0.114.0 Watcher 短局；保护 Watcher、隔离 MGR；卡牌源 3/47；飞溅 197 候选、0 模组；180 秒主动结束 | 是 |
| 20261202-2110-1111-vanilla-full2.stdout | 2026-12-02 21:07 | 否 | 865 | 0.111.1 原版完整局；50 补丁；cards-source 3/14；飞溅 129、0 模组；49 层上限主动结束，退出码 0 | 是 |
| 20261202-2110-1111-vanilla-full2.game.log | 2026-12-02 21:07 | 否 | 154 | 同一完整局的 Godot 日志 | 是 |
| 20261202-2110-1111-mgr-short.stdout | 2026-12-02 21:10 | 否 | 344 | 0.111.1 MGR 短局；无第二个角色模组；飞溅 161、0 模组；120 秒主动结束 | 是 |
| 20261202-2110-1111-mgr-short.game.log | 2026-12-02 21:10 | 否 | 17 | MGR 短局的 Godot 日志 | 是 |
| 20261202-2250-114-cross111-vanilla-smoke.stdout | 2026-12-02 22:50 | 否 | 523 | 0.111.1 编译 DLL 在 0.114.0 的 150 秒冒烟；52 补丁、P4 飞溅 165 候选、0 模组 | 是 |
| 20261202-2250-114-cross111-vanilla-smoke.game.log | 2026-12-02 22:50 | 否 | 25 | 同一冒烟局的 Godot 日志；到达 Act1 F9 | 是 |
| 20261202-2255-114-cross111-vanilla-full.stdout | 2026-12-02 22:59 | 否 | 939 | 0.111.1 编译 DLL 在 0.114.0 的原版摄政完整局；52 补丁、floor 49 victory；飞溅 165、0 模组 | 是 |
| 20261202-2255-114-cross111-vanilla-full.game.log | 2026-12-02 22:59 | 否 | 138 | 同一完整局的 Godot 日志；outcome=victory，floor 49 | 是 |
| 20261202-2302-114-cross111-mgr-short.stdout | 2026-12-02 23:02 | 否 | 376 | 0.111.1 编译 DLL 在 0.114.0 的 MGR 短局；保护 MGR、飞溅 197、0 模组；150 秒主动结束 | 是 |
| 20261202-2302-114-cross111-mgr-short.game.log | 2026-12-02 23:02 | 否 | 25 | MGR 短局的 Godot 日志；到达 Act1 F9 | 是 |
| 20261202-2100-1111-mgr.exit | 2026-12-02 20:53 | 否 | 0 | 0.111.1 MGR 早期运行退出记录；空文件 | 否 |
| 20261202-2100-1111-mgr.game.log | 2026-12-02 20:53 | 否 | 15.2 | 同次 MGR 早期运行 Godot 日志 | 否 |
| 20261202-2100-1111-mgr.stdout | 2026-12-02 20:53 | 否 | 515.0 | 0.111.1 MGR 早期运行；为 2110 正式短局的前置尝试 | 否 |
| 20261202-2100-1111-vanilla.exit | 2026-12-02 20:56 | 否 | 0 | 0.111.1 原版早期运行退出记录；空文件 | 否 |
| 20261202-2100-1111-vanilla.game.log | 2026-12-02 20:56 | 否 | 11.5 | 同次原版早期运行 Godot 日志 | 否 |
| 20261202-2100-1111-vanilla.stdout | 2026-12-02 20:56 | 否 | 519.3 | 0.111.1 原版早期运行；为 2110 正式完整局的前置尝试 | 否 |
| 20261202-2110-1111-mgr-short.exit | 2026-12-02 21:10 | 否 | 0 | 0.111.1 MGR 短局超时记录；空文件 | 是 |
| 20261202-2110-1111-mgr-short.stdout.err | 2026-12-02 21:09 | 否 | 87.7 | 同次 MGR 短局 stderr；其他模组既有错误 | 是 |
| 20261202-2110-1111-vanilla-full2.exit | 2026-12-02 21:07 | 否 | 0 | 0.111.1 正式完整局退出记录；空文件 | 是 |
| 20261202-2110-1111-vanilla-full2.stdout.err | 2026-12-02 21:07 | 否 | 111.7 | 同次正式完整局 stderr | 是 |
| 20261202-2110-1111-vanilla-full.game.log | 2026-12-02 20:57 | 否 | 10.5 | 0.111.1 原版完整局第一次尝试 Godot 日志 | 否 |
| 20261202-2110-1111-vanilla-full.stdout | 2026-12-02 20:57 | 否 | 416.1 | 0.111.1 原版完整局第一次尝试；未形成最终完整局 | 否 |
| 20261202-2110-1111-vanilla-full.stdout.err | 2026-12-02 20:57 | 否 | 99.2 | 同次尝试 stderr | 否 |
| 20261202-2250-114-cross111-vanilla-smoke.exit | 2026-12-02 22:50 | 否 | 0 | 0.111.1 编译 DLL 在 0.114.0 冒烟退出记录；空文件 | 是 |
| 20261202-2250-114-cross111-vanilla-smoke.stdout.err | 2026-12-02 22:49 | 否 | 77.8 | 同次跨版本冒烟 stderr | 是 |
| 20261202-2255-114-cross111-vanilla-full.exit | 2026-12-02 22:59 | 否 | 0 | 0.111.1 编译 DLL 在 0.114.0 完整局退出记录；空文件 | 是 |
| 20261202-2255-114-cross111-vanilla-full.stdout.err | 2026-12-02 22:59 | 否 | 87.6 | 同次跨版本完整局 stderr | 是 |
| 20261202-2302-114-cross111-mgr-short.exit | 2026-12-02 23:02 | 否 | 0 | 0.111.1 编译 DLL 在 0.114.0 MGR 短局退出记录；空文件 | 是 |
| 20261202-2302-114-cross111-mgr-short.stdout.err | 2026-12-02 23:02 | 否 | 74.0 | 同次跨版本 MGR 短局 stderr | 是 |
| run-headless.ps1 | 2026-12-02 20:56 | 否 | 1.2 | 0.111.1 无头启动包装；设置目标角色、P4 开关与超时终止 | 是 |
| 20261203-0.3.1-verify.txt | 2026-12-03 00:07 | 否 | 2.6 | 0.3.1 可提交断言摘要：0.114.0/0.111.1、跨版本、缓存、发布包与 DLL 哈希 | 是 |

## 0.3.0

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| 20261123-0329-1131-mgr-p0.autoslay.log | 2026-11-23 03:30 | 否 | 3.9 | MGR P0 的 AutoSlayer 结构化日志 | 是 |
| 20261123-0329-1131-mgr-p0.stdout | 2026-11-23 03:30 | 否 | 393.3 | 0.113.1 强制 MGR；开始后保留 15 秒；角色归属、94 卡、12 遗物、3 药水与 10 张开局牌全部 MGRMod | 是 |
| 20261123-0331-1131-watcher-p0.autoslay.log | 2026-11-23 03:32 | 否 | 5.1 | Watcher P0 的 AutoSlayer 结构化日志 | 是 |
| 20261123-0331-1131-watcher-p0.stdout | 2026-11-23 03:32 | 否 | 497.4 | 0.113.1 强制 Watcher；角色归属、91 卡、10 遗物、3 药水与 10 张开局牌全部 Watcher | 是 |
| 20261123-0333-1131-regent-p0.autoslay.log | 2026-11-23 03:33 | 否 | 4.9 | 摄政 P0 的 AutoSlayer 结构化日志 | 是 |
| 20261123-0333-1131-regent-p0.stdout | 2026-11-23 03:33 | 否 | 507.3 | 0.113.1 摄政；角色/Token/遗物/药水过滤与 SourceCache 15 条；直接 ModelDb 泄漏证据 | 是 |
| 20261123-0341-1111-mgr-p0.autoslay.log | 2026-11-23 03:42 | 否 | 3.8 | 0.111.1 MGR P0 的 AutoSlayer 日志 | 是 |
| 20261123-0341-1111-mgr-p0.stdout | 2026-11-23 03:42 | 否 | 375.7 | 0.111.1 强制 MGR；角色归属、94 卡、12 遗物、3 药水与 10 张开局牌全部 MGRMod；Watcher 当时仍被旧清单跳过 | 是 |
| 20261123-0343-1111-regent-p0.autoslay.log | 2026-11-23 03:44 | 否 | 4.2 | 0.111.1 摄政 P0 的 AutoSlayer 日志 | 是 |
| 20261123-0343-1111-regent-p0.stdout | 2026-11-23 03:44 | 否 | 469.8 | 0.111.1 摄政；角色/Token/遗物/药水过滤与 SourceCache 14 条 | 是 |
| 20261123-0345-1111-watcher-p0.autoslay.log | 2026-11-23 03:45 | 否 | 4.8 | 0.111.1 Watcher P0 的 AutoSlayer 日志 | 是 |
| 20261123-0345-1111-watcher-p0.stdout | 2026-11-23 03:45 | 否 | 458.2 | 0.111.1 强制 Watcher；91 卡、10 遗物、3 药水、11 张开局牌；Watcher 成功加载 | 是 |
| 20261123-0357-1111-cache-p0.stdout | 2026-11-23 03:57 | 否 | 394.9 | 同进程 P0 缓存复现：Run A 自动、Run B 手动仅保护 Watcher；MGR 池仍 0 | 是 |
| 20261123-0402-1111-cache-p1.stdout | 2026-11-23 04:02 | 否 | 398 | 同进程 P1 缓存修复：Run B MGR 池 91、Watcher 池 0；SourceCache 重建 | 是 |
| 20261123-0403-1111-mgr-p1.stdout | 2026-11-23 04:03 | 否 | 382.4 | 自动 MGR：protected=[MGRMod]、isolated=[Watcher]；MGR 91、Token 17 | 是 |
| 20261123-0404-1111-watcher-p1.stdout | 2026-11-23 04:04 | 否 | 446.1 | 自动 Watcher：protected=[Watcher]、isolated=[MGRMod]；Watcher 83、Token 22 | 是 |
| 20261123-0405-1111-mgr-manual-p1.stdout | 2026-11-23 04:05 | 否 | 446.1 | 手动 `{MGRMod,Watcher}` 的 MGR 局；结果同自动 MGR | 是 |
| 20261123-0406-1111-mgr-single-p1.stdout | 2026-11-23 04:06 | 否 | 443 | 手动 `{MGRMod}` 的 MGR 局；`active=False reason=manual-no-other` | 是 |
| 20261123-0408-1111-mgr-p1-030.stdout | 2026-11-23 04:08 | 否 | 380.1 | 0.3.0 加载与 MGR 冒烟；`0.3.0.0`、50 补丁、MGR 91 | 是 |
| 20261123-0413-1111-regent-manual-p1.stdout | 2026-11-23 04:13 | 否 | 452.5 | 手动 `{MGRMod,Watcher}` 的原版摄政；移除 2 个角色、Token 14 | 是 |
| 20261123-0414-1111-regent-empty-p1.stdout | 2026-11-23 04:14 | 否 | 384.1 | 手动空集合的原版摄政；`manual-empty`，不过滤 | 是 |
| 20261123-0430-1131-auto-mgr.stdout | 2026-11-23 04:29 | 否 | 408 | 0.113.1 自动 MGR 的日志文件冲突失败；AutoSlayer 无法打开同一路径 | 是 |
| 20261123-0438-1131-auto-mgr.game.log | 2026-11-23 04:38 | 否 | 83.4 | 上一次超时运行的 AutoSlayer 日志 | 是 |
| 20261123-0438-1131-auto-mgr.stdout | 2026-11-23 04:38 | 否 | 589.6 | 0.113.1 自动 MGR；错误目标 ID，实际以铁甲战士运行；300 秒超时截断 | 是 |
| 20261123-0443-1131-auto-mgr.game.log | 2026-11-23 04:44 | 否 | 59.1 | 上一次 MGR 中止的 AutoSlayer 日志 | 是 |
| 20261123-0443-1131-auto-mgr.stdout | 2026-11-23 04:44 | 否 | 657.2 | 0.113.1 强制 MGR；保护集/隔离集正确；全跑在 Act2 被 MGR 自身 `ShowChanneledNote` 越界中止 | 是 |
| 20261123-0450-1131-auto-watcher.game.log | 2026-11-23 04:45 | 否 | 0.6 | 上一次 Watcher 卡住的 AutoSlayer 日志 | 是 |
| 20261123-0450-1131-auto-watcher.stdout | 2026-11-23 04:45 | 否 | 469.7 | 0.113.1 强制 Watcher；P0Probe 选中后 AutoSlayer 在 Embarking 卡住 15 分钟；Watcher 版本不匹配 | 是 |
| 20261123-0510-1131-auto-vanilla.game.log | 2026-11-23 05:00 | 否 | 0.5 | 上一次修复前原版局的 AutoSlayer 日志 | 是 |
| 20261123-0510-1131-auto-vanilla.stdout | 2026-11-23 05:00 | 否 | 391 | 修复前自动原版局；卡池源缓存热路径读取 `PolicyVersion`，卡在 Embarking | 是 |
| 20261123-0525-1131-master-off.game.log | 2026-11-23 05:18 | 否 | 39.7 | 上一次运行的 AutoSlayer 日志 | 是 |
| 20261123-0525-1131-master-off.stdout | 2026-11-23 05:18 | 否 | 493.5 | 误以自动模式启动；确认卡池源缓存问题可复现 | 是 |
| 20261123-0530-1131-master-off.game.log | 2026-11-23 05:21 | 否 | 39.4 | 上一次关闭主开关的 AutoSlayer 日志 | 是 |
| 20261123-0530-1131-master-off.stdout | 2026-11-23 05:21 | 否 | 588.8 | CMI 主开关关闭；原版局开局并推进，证明卡住来自 CMI 过滤路径 | 是 |
| 20261123-0535-1131-manual-mgr-vanilla.game.log | 2026-11-23 05:23 | 否 | 0.6 | 上一次手动 MGR 的 AutoSlayer 日志 | 是 |
| 20261123-0535-1131-manual-mgr-vanilla.stdout | 2026-11-23 05:23 | 否 | 477 | 手动 `{MGRMod}` 原版局；卡在 Embarking，无 run-start | 是 |
| 20261123-0540-1131-mgr-nofiltercards.game.log | 2026-11-23 05:28 | 否 | 39.7 | 上一次关闭卡牌过滤的 AutoSlayer 日志 | 是 |
| 20261123-0540-1131-mgr-nofiltercards.stdout | 2026-11-23 05:28 | 否 | 496.3 | 手动 `{MGRMod}`，关闭 `FilterCards`；开局与 P0Probe 审计通过 | 是 |
| 20261123-0550-1131-nosource.game.log | 2026-11-23 05:38 | 否 | 34 | 上一次关闭源补丁的 AutoSlayer 日志 | 是 |
| 20261123-0550-1131-nosource.stdout | 2026-11-23 05:38 | 否 | 573.9 | 关闭 `card-source` 补丁；开局通过，定位到 `AllCards` 源补丁 | 是 |
| 20261123-0555-1131-source-noversion.game.log | 2026-11-23 05:41 | 否 | 35 | 上一次无版本检查的 AutoSlayer 日志 | 是 |
| 20261123-0555-1131-source-noversion.stdout | 2026-11-23 05:41 | 否 | 582.4 | 移除源缓存版本检查；开局通过，定位到 `PolicyVersion` 热路径 | 是 |
| 20261123-0600-1131-epoch-fix.game.log | 2026-11-23 05:44 | 否 | 23.8 | 上一次修复验证的 AutoSlayer 日志 | 是 |
| 20261123-0600-1131-epoch-fix.stdout | 2026-11-23 05:44 | 否 | 561.4 | 使用 `PolicyEpoch` 原始纪元；手动 MGR 原版局开局、审计与三池过滤通过 | 是 |
| 20261123-0605-1131-auto-vanilla-fixed.game.log | 2026-11-23 05:51 | 否 | 133.8 | 同一完整局的 AutoSlayer 日志 | 是 |
| 20261123-0605-1131-auto-vanilla-fixed.stdout | 2026-11-23 05:52 | 否 | 924.1 | 0.113.1 自动原版完整局；摄政 49 层 victory、6 原版角色、Token 39、0 残留 | 是 |
| 20261123-0615-1131-cache.stdout | 2026-11-23 05:53 | 否 | 375.6 | 两局缓存驱动第一次失败；反射参数数量不匹配 | 是 |
| 20261123-0620-1131-cache.stdout | 2026-11-23 05:55 | 否 | 405.5 | 0.113.1 两局缓存：Run A MGR 0，Run B MGR 91；Token 39→42 | 是 |
| 20261123-0622-1111-final-load.game.log | 2026-11-23 06:21 | 否 | 353.4 | 同一加载的 Godot 日志 | 是 |
| 20261123-0622-1111-final-load.stdout | 2026-11-23 06:21 | 否 | 356.5 | 0.111.1 最终 DLL 加载；0.3.0.0、50 补丁、0 失败、主菜单就绪 | 是 |
| 20261123-0625-1131-auto-watcher-fixed.game.log | 2026-11-23 06:03 | 否 | 144.1 | 同一 Watcher 局的 AutoSlayer 日志 | 是 |
| 20261123-0625-1131-auto-watcher-fixed.stdout | 2026-11-23 06:03 | 否 | 845.3 | 0.113.1 自动 Watcher；49 层 victory、Watcher 83/Token 47、MGR 池 0 | 是 |
| 20261123-0630-1111-auto-mgr-final.autoslay.log | 2026-11-23 06:29 | 否 | 646.8 | 0.111.1 MGR 最终测试 AutoSlay 日志；补登记 | 是 |
| 20261123-0630-1111-auto-mgr-final.game.log | 2026-11-23 06:29 | 否 | 96.5 | 同一局的 Godot 日志；文件名的 AutoSlayer 日志被 Godot 日志覆盖，stdout 为主证据 | 是 |
| 20261123-0630-1111-auto-mgr-final.stdout | 2026-11-23 06:29 | 否 | 653.2 | 0.111.1 自动 MGR 最终 DLL；保护 MGR、隔离 Watcher；MGR 池 91、Watcher 池 0、Token 17；推进到 floor 31 后被 MGR 自身 `ShowChanneledNote` 越界中止 | 是 |
| 20261123-0632-1111-cache-final.game.log | 2026-11-23 06:30 | 否 | 394 | 同一缓存驱动的 Godot 日志；退出码 0 | 是 |
| 20261123-0632-1111-cache-final.stdout | 2026-11-23 06:30 | 否 | 397.5 | 0.111.1 最终 DLL 两局缓存；Run A MGR 池 0，Run B MGR 池 91；Watcher 池 83→0；设置恢复 Auto | 是 |
| 20261123-0635-1111-auto-vanilla-final.autoslay.log | 2026-11-23 06:39 | 否 | 142.2 | 同一局的 AutoSlayer 结构化日志；floor 49 主动放弃 | 是 |
| 20261123-0635-1111-auto-vanilla-final.godot.log | 2026-11-23 06:39 | 否 | 868.7 | 同一局的 Godot 日志 | 是 |
| 20261123-0635-1111-auto-vanilla-final.stdout | 2026-11-23 06:39 | 否 | 878.2 | 0.111.1 最终 DLL 自动原版摄政；5 原版角色、12 原版池、Token 14、cards-source 11→14；floor 49 上限放弃，退出码 0 | 是 |
| 20261123-1939-1111-p4-mgr.autoslay.log | 2026-11-23 19:41 | 否 | 31.3 | 第一次 MGR P4 的 AutoSlayer 日志；150 秒主动结束 | 是 |
| 20261123-1939-1111-p4-mgr.stdout | 2026-11-23 19:41 | 否 | 498.1 | 第一次 MGR P4；飞溅通过；Kaleidoscope/Orobas 因探针 new 模型重复注册失败，保留失败证据 | 是 |
| 20261123-1946-1111-p4-watcher.autoslay.log | 2026-11-23 19:45 | 否 | 34.7 | Watcher P4 的 AutoSlayer 日志；150 秒主动结束 | 是 |
| 20261123-1946-1111-p4-watcher.stdout | 2026-11-23 19:45 | 否 | 570.3 | Watcher P4；Splash 17 次、候选 isolated=0；Kaleidoscope allowed=True；Orobas 6 个含 Watcher | 是 |
| 20261123-1949-1111-p4-vanilla.autoslay.log | 2026-11-23 19:47 | 否 | 34.5 | 原版 P4 的 AutoSlayer 日志；150 秒主动结束 | 是 |
| 20261123-1949-1111-p4-vanilla.stdout | 2026-11-23 19:47 | 否 | 590.6 | 原版摄政 P4；Splash 19 次、候选 isolated=0；Kaleidoscope allowed=True；Orobas 5 个原版 | 是 |
| 20261123-1951-1111-p4-mgr-fixed.autoslay.log | 2026-11-23 19:50 | 否 | 28.2 | MGR P4 修正版的 AutoSlayer 日志；150 秒主动结束 | 是 |
| 20261123-1951-1111-p4-mgr-fixed.stdout | 2026-11-23 19:50 | 否 | 574.2 | MGR P4 修正版；Splash 17 次；Kaleidoscope allowed=True；Orobas 6 个含 MGR | 是 |
| 20261123-1954-1111-p4-color.stdout | 2026-11-23 19:51 | 否 | 381.6 | 0.111.1 `--scenario` 尝试；游戏停在主菜单，保留失败证据 | 是 |
| 20261123-1958-1111-p4-color-mgr.autoslay.log | 2026-11-23 19:55 | 否 | 15.2 | 色彩哲学家运行的 AutoSlayer 日志；100 秒主动结束 | 是 |
| 20261123-1958-1111-p4-color-mgr.stdout | 2026-11-23 19:55 | 否 | 534.7 | 色彩哲学家程序化事件；MGR 局 3 个原版选项，选项键不含 MGR/Watcher | 是 |
| 20261123-2000-1111-p4-cache3.stdout | 2026-11-23 19:56 | 否 | 451.8 | 同进程三连局 A/B/C；MGR 池 0→91→91；Watcher 池 0；退出码 0 | 是 |
| 20261123-2005-1111-p4-manual-mgr.stdout | 2026-11-23 19:58 | 否 | 416.3 | 手动 `{Watcher}` 选择 MGR；保护 MGR、隔离 Watcher；MGR 池 91；退出码 0 | 是 |
| 20261123-2010-1111-p4-verify.txt | 2026-11-23 20:00 | 否 | 1.1 | P4 断言汇总；42 项通过 | 是 |
| 20261125-0018-1131-p4-mgr.game.log | 2026-11-25 00:21 | 否 | 30.4 | 0.113.1 P4 MGR 测试 Godot 日志；补登记 | 是 |
| 20261125-0018-1131-p4-mgr.stdout | 2026-11-25 00:21 | 否 | 490.3 | 0.113.1 MGR P4；Splash 21 次、候选 197、`isolated=0`；Orobas 7；色彩哲学家 3 个原版选项；cards-source 8/42；exit 124 | 是 |
| 20261125-0028-1131-p4-watcher.game.log | 2026-11-25 00:24 | 否 | 40.5 | 0.113.1 P4 Watcher 测试 Godot 日志；补登记 | 是 |
| 20261125-0028-1131-p4-watcher.stdout | 2026-11-25 00:24 | 否 | 608.8 | 0.113.1 Watcher P4；Splash 19 次、候选 197；Orobas 7 含 Watcher；cards-source 3/47；exit 124 | 是 |
| 20261125-0038-1131-p4-vanilla.game.log | 2026-11-25 00:27 | 否 | 39.6 | 0.113.1 P4 原版测试 Godot 日志；补登记 | 是 |
| 20261125-0038-1131-p4-vanilla.stdout | 2026-11-25 00:27 | 否 | 626.2 | 0.113.1 原版摄政 P4；Splash 16 次、候选 165；Orobas 6 原版；cards-source 11/39；exit 124 | 是 |
| 20261125-0048-1131-p4-cache3.stdout | 2026-11-25 00:29 | 否 | 445 | 0.113.1 同进程三连局；MGR 池 0→91→91、Watcher 池 0；设置恢复 Auto；退出码 0 | 是 |
| 20261125-0058-1131-p4-manual-mgr.stdout | 2026-11-25 00:30 | 否 | 426.2 | 0.113.1 手动 `{Watcher}` 选择 MGR；保护 MGR、隔离 Watcher；MGR 池 91；退出码 0 | 是 |
| 20261125-0105-1131-p4-verify.txt | 2026-11-25 00:30 | 否 | 1.2 | 0.113.1 P4 断言汇总；44 项通过 | 是 |
| P0Probe/CacheDriver.cs | 2026-11-23 05:53 | 否 | 12.7 | P0 缓存驱动源码 | 是 |
| P0Probe/F14F15Driver.cs | 2026-12-03 07:33 | 否 | 17.9 | F-14/F-15 定向探针驱动；0.3.3 复用 | 是 |
| P0Probe/P0Probe.csproj | 2026-11-23 03:28 | 否 | 1.7 | P0Probe 项目文件 | 是 |
| P0Probe/P4CacheDriver.cs | 2026-11-23 19:57 | 否 | 13.7 | P4 缓存驱动源码 | 是 |
| P0Probe/P4Probe.cs | 2026-11-23 19:53 | 否 | 15 | P4 探针源码 | 是 |
| P0Probe/ProbeMod.cs | 2026-11-23 19:37 | 否 | 15.6 | P0Probe 入口与补丁安装 | 是 |
| P0Probe/bin/Debug/P0Probe.deps.json | 2026-12-03 07:02 | 是 | 0.4 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/bin/Debug/P0Probe.dll | 2026-12-03 07:22 | 是 | 77 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/bin/Debug/P0Probe.pdb | 2026-12-03 07:22 | 是 | 31.6 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/bin/Debug/P0Probe.runtimeconfig.json | 2026-12-03 07:02 | 是 | 0.3 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/bin/Release/P0Probe.deps.json | 2026-11-23 03:29 | 是 | 0.4 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/bin/Release/P0Probe.dll | 2026-12-03 07:33 | 是 | 72.5 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/bin/Release/P0Probe.pdb | 2026-12-03 07:33 | 是 | 27.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/bin/Release/P0Probe.runtimeconfig.json | 2026-11-23 03:29 | 是 | 0.4 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/build-111.log | 2026-11-23 03:38 | 否 | 0.3 | P0Probe 0.111.1 构建日志；0 错误、5 个既有警告 | 是 |
| P0Probe/build.log | 2026-11-23 03:29 | 否 | 0.3 | P0Probe 构建日志；0 错误、5 个既有警告 | 是 |
| P0Probe/mod_manifest.json | 2026-11-23 03:28 | 否 | 0.3 | P0Probe 清单 | 是 |
| P0Probe/obj/Debug/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-12-03 07:02 | 是 | 0.2 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.AssemblyInfo.cs | 2026-12-03 07:02 | 是 | 1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.AssemblyInfoInputs.cache | 2026-12-03 07:02 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.GeneratedMSBuildEditorConfig.editorconfig | 2026-12-03 07:02 | 是 | 0.7 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.GlobalUsings.g.cs | 2026-12-03 07:02 | 是 | 0.3 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.assets.cache | 2026-12-03 07:02 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.csproj.AssemblyReference.cache | 2026-12-03 07:02 | 是 | 19.5 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.csproj.CoreCompileInputs.cache | 2026-12-03 07:22 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.csproj.FileListAbsolute.txt | 2026-12-03 07:02 | 是 | 1.4 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.dll | 2026-12-03 07:22 | 是 | 77 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.genruntimeconfig.cache | 2026-12-03 07:02 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.pdb | 2026-12-03 07:22 | 是 | 31.6 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Debug/P0Probe.sourcelink.json | 2026-12-03 07:02 | 是 | 0.2 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/P0Probe.csproj.nuget.dgspec.json | 2026-11-23 03:29 | 是 | 2.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/P0Probe.csproj.nuget.g.props | 2026-11-23 03:29 | 是 | 1.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/P0Probe.csproj.nuget.g.targets | 2026-11-23 03:29 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-11-23 03:29 | 是 | 0.2 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.AssemblyInfo.cs | 2026-12-03 07:31 | 是 | 1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.AssemblyInfoInputs.cache | 2026-12-03 07:31 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.GeneratedMSBuildEditorConfig.editorconfig | 2026-11-23 03:29 | 是 | 0.7 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.GlobalUsings.g.cs | 2026-11-23 03:29 | 是 | 0.3 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.assets.cache | 2026-11-23 03:29 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.csproj.AssemblyReference.cache | 2026-12-03 07:31 | 是 | 19.5 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.csproj.CoreCompileInputs.cache | 2026-12-03 07:31 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.csproj.FileListAbsolute.txt | 2026-11-23 03:29 | 是 | 1.4 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.dll | 2026-12-03 07:33 | 是 | 72.5 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.genruntimeconfig.cache | 2026-11-23 03:29 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.pdb | 2026-12-03 07:33 | 是 | 27.1 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/Release/P0Probe.sourcelink.json | 2026-12-03 07:31 | 是 | 0.2 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/project.assets.json | 2026-11-23 03:29 | 是 | 2 | 构建中间文件/产物；可由源码重建 | 否 |
| P0Probe/obj/project.nuget.cache | 2026-11-23 03:29 | 是 | 0.2 | 构建中间文件/产物；可由源码重建 | 否 |
| f14f15-probe-build.log | 2026-12-03 07:02 | 否 | 3.8 | P0Probe F-14/F-15 首次构建；0 错误；补登记 | 是 |
| f14f15-probe-build2.log | 2026-12-03 07:02 | 否 | 3.3 | P0Probe F-14/F-15 第二次构建；补登记 | 是 |
| f14f15-probe-build3.log | 2026-12-03 07:06 | 否 | 3.3 | P0Probe F-14/F-15 第三次构建；补登记 | 是 |
| verify-p4-113.sh | 2026-11-25 00:27 | 否 | 5.6 | 0.113.1 P4 日志断言脚本；覆盖三局特殊路径、色彩哲学家、手动未勾选与三连局 | 是 |
| verify-p4.sh | 2026-11-23 20:00 | 否 | 5.5 | P4 日志断言脚本；覆盖飞溅、万花筒、Orobas、色彩哲学家、手动未勾选当前模组与三连局 | 是 |

## 0.2.0

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| 2026-11-17-2030-1131-0.2.0-load.stdout | 2026-11-17 20:30 | 是 | 226.4 | 0.113.1 首次加载尝试；保留为失败证据；补登记 | 否 |
| 2026-11-17-2035-1131-0.2.0-load.log | 2026-11-17 20:31 | 是 | 224 | 0.113.1 加载中间尝试日志；补登记 | 否 |
| 2026-11-17-2035-1131-0.2.0-load.stdout | 2026-11-17 20:31 | 是 | 0.1 | 0.113.1 加载中间尝试输出；补登记 | 否 |
| 2026-11-17-2037-1131-0.2.0-load.log | 2026-11-17 20:32 | 否 | 222.7 | 0.113.1 0.2.0 无头加载；51 补丁；设置页 enabled=38 autoCharacter=1 [MGRMod] | 是 |
| 2026-11-17-2037-1131-0.2.0-load.stdout | 2026-11-17 20:32 | 否 | 225 | 0.2.0 无头完整输出 | 是 |
| 2026-11-17-2040-1131-disabled-mgr.log | 2026-11-17 20:33 | 否 | 203.8 | MGR 禁用后无头加载；enabled=37 autoCharacter=0 [] | 是 |
| 2026-11-17-2040-1131-disabled-mgr.stdout | 2026-11-17 20:33 | 否 | 205.8 | 禁用 MGR 完整输出 | 是 |
| 2026-11-17-2046-autoslay-standard-seed1.stdout | 2026-11-17 20:40 | 是 | 217.3 | 无测试闸门的 0.2.0 启动输出；未进入 AutoSlayer | 否 |
| 2026-11-17-2051-autoslay-godot.log | 2026-11-17 20:57 | 否 | 551 | AutoSlayer 0.2.0 游戏日志；51 补丁、MGR 移除、探针记录 | 是 |
| 2026-11-17-2051-autoslay-standard-seed1.log | 2026-11-17 20:57 | 否 | 130.6 | 0.2.0 测试闸门 AutoSlayer standard seed=1；摄政 A10、3 幕、49 层、victory | 是 |
| 2026-11-17-2051-autoslay-standard-seed1.stdout | 2026-11-17 20:57 | 否 | 557 | AutoSlayer 0.2.0 完整标准输出 | 是 |
| 2026-11-17-2106-1111-0.2.0-load.stdout | 2026-11-17 21:06 | 是 | 228.6 | 0.111.1 首次 45 秒超时加载；未到主菜单 | 否 |
| 2026-11-17-2112-1111-load-long.stdout | 2026-11-17 21:07 | 否 | 245.2 | 0.111.1 加载；49 补丁；enabled=34 autoCharacter=1 [MGRMod] | 是 |
| 2026-11-17-2119-1111-autoslay-standard-seed1.stdout | 2026-11-17 21:10 | 是 | 251 | 0.111.1 首次 AutoSlayer；测试闸门最低版本错误，未开始 | 否 |
| 2026-11-17-2126-1111-autoslay-standard-seed1.stdout | 2026-11-17 21:33 | 否 | 582.8 | 0.111.1 测试闸门 AutoSlayer standard seed=1；摄政 A10，49 层上限后放弃，过滤 1 个角色 | 是 |
| 2026-11-17-2136-1111-disabled-mgr-godot.log | 2026-11-17 21:38 | 否 | 204.7 | 禁用 MGR 测试的游戏日志副本 | 是 |
| 2026-11-17-2136-1111-disabled-mgr.stdout | 2026-11-17 21:35 | 否 | 206.5 | 0.111.1 禁用 MGR 无头加载；mods=34 character=0，enabled=33 autoCharacter=0 [] | 是 |
| 2026-11-17-2147-1111-ritsu-0614-load.stdout | 2026-11-17 21:48 | 否 | 225 | RitsuLib 0.6.14 依赖下限复核；49 补丁、主菜单、自动识别通过 | 是 |
| 2026-11-17-2158-1131-same-binary-load.stdout | 2026-11-17 21:59 | 否 | 218.2 | 同一 DLL 在 0.113.1 加载；51 补丁、设置页、自动识别通过 | 是 |
| 2026-11-17-2203-1131-same-binary-autoslay-godot.log | 2026-11-17 22:08 | 否 | 130.7 | 同一 DLL 的 0.113.1 AutoSlayer 游戏日志 | 是 |
| 2026-11-17-2203-1131-same-binary-autoslay.stdout | 2026-11-17 22:08 | 否 | 554 | 同一 DLL 的 0.113.1 AutoSlayer；摄政 A10、49 层 victory；`removed=1 kept=6` | 是 |
| 2026-11-17-2222-mgr-forced-run.stdout | 2026-11-17 22:22 | 否 | 270.7 | 强制 MGR 角色局；`cmi_active=False reason=mod-character`；MGR 卡组/奖励保留；无过滤日志 | 是 |
| 20261117-2347-full-vanilla-regent.stdout | 2026-11-17 23:55 | 是 | 606 | 首次完整原版局；摄政，49 层上限放弃；补登记 | 否 |
| 20261117-2359-probe-smoke.stdout | 2026-11-18 00:00 | 否 | 336.4 | 兼容 0.111.1 的探针短启动；补登记 | 是 |
| 20261118-0008-card-diag.stdout | 2026-11-18 00:05 | 否 | 345.4 | Token 卡残留诊断；补登记 | 是 |
| 20261118-0012-callback-diag.stdout | 2026-11-18 00:07 | 是 | 290.8 | 卡池回调诊断；探针参数错误；补登记 | 否 |
| 20261118-0017-result-diag.stdout | 2026-11-18 00:12 | 否 | 348.2 | 卡池前后结果诊断；补登记 | 是 |
| 20261118-0022-flag-diag.stdout | 2026-11-18 00:14 | 否 | 357.6 | 过滤开关与回调诊断；补登记 | 是 |
| 20261118-0028-inner-diag.stdout | 2026-11-18 00:18 | 否 | 360.8 | 卡池内部诊断；补登记 | 是 |
| 20261118-0034-cardfix-smoke.stdout | 2026-11-18 00:22 | 否 | 354.6 | 卡池补丁后置修复短验证；补登记 | 是 |
| 20261118-0038-full-vanilla-fixed-godot.log | 2026-11-18 00:33 | 否 | 636.9 | 修复后完整原版局 Godot 日志；补登记 | 是 |
| 20261118-0038-full-vanilla-fixed.stdout | 2026-11-18 00:33 | 否 | 643.9 | 修复后完整原版局；补登记 | 是 |
| 20261118-0055-1131-token-diag.log | 2026-11-18 00:54 | 是 | 0 | 0.113.1 Token 诊断启动；未完成字符选择；补登记 | 否 |
| 20261118-0055-1131-token-diag.stdout | 2026-11-18 00:56 | 是 | 267.4 | 0.113.1 Token 诊断输出；未完成字符选择；补登记 | 否 |
| 20261118-0100-1131-token-check.stdout | 2026-11-18 01:01 | 否 | 330.8 | 0.113.1 Token 源级过滤预检；补登记 | 是 |
| 20261118-0104-1131-full-vanilla.stdout | 2026-11-18 01:09 | 否 | 628.9 | 0.113.1 完整原版局；victory；补登记 | 是 |
| 20261118-0122-1111-full-splash.stdout | 2026-11-18 01:21 | 是 | 6.8 | 0.111.1 飞溅测试首次启动；缺少 `SteamAppId`，停在 Steam 初始化错误，未开局 | 否 |
| 20261118-0136-1111-full-splash.autoslay.log | 2026-11-18 01:32 | 是 | 2 | 飞溅测试失败尝试的 AutoSlayer 日志；补登记 | 否 |
| 20261118-0136-1111-full-splash.stdout | 2026-11-18 01:32 | 是 | 326.3 | 0.111.1 飞溅测试第二次启动；探针 `CardSelectCmd` 异步补丁签名错误，安装失败，未开局 | 否 |
| 20261118-0142-1111-full-splash.autoslay.log | 2026-11-18 01:42 | 否 | 150.1 | 飞溅完整局 AutoSlay 结构化日志 | 是 |
| 20261118-0142-1111-full-splash.exit | 2026-11-18 01:42 | 否 | 0 | 飞溅完整局退出码记录；`exit=0` | 是 |
| 20261118-0142-1111-full-splash.stdout | 2026-11-18 01:42 | 否 | 768.6 | 0.111.1 飞溅完整局；3 幕 49 层上限放弃、退出码 0；58 次实际飞溅、129 候选、全部 0 模组；分类覆盖 0 | 是 |
| verify-splash.sh | 2026-11-18 01:34 | 否 | 0.9 | 飞溅日志断言脚本；检查候选、实际出牌、生成结果与选择候选均无角色模组归属 | 是 |
| 2026-11-17-2046-autoslay-standard-seed1.log | 2026-11-17 20:46 | 是 | 0 | 0.2.0 无测试闸门；未创建 AutoSlayer 日志，超时 | 否 |
| 2026-11-17-2347-full-vanilla-regent.stdout | 2026-11-17 23:55 | 是 | 606 | 首次完整原版局；摄政 A10，3 幕 49 层上限放弃；分类覆盖探针未运行 | 否 |
| 2026-11-17-2359-probe-smoke.stdout | 2026-11-18 00:00 | 是 | 337 | 兼容 0.111.1 的探针短启动；强制摄政与分类覆盖成功 | 是 |
| 2026-11-18-0008-card-diag.stdout | 2026-11-18 00:05 | 是 | 346 | Token 卡残留诊断；显示 11 张角色模组卡在 TokenCardPool | 是 |
| 2026-11-18-0012-callback-diag.stdout | 2026-11-18 00:07 | 是 | 291 | 卡池回调诊断；回调探针参数绑定错误导致覆盖率中断 | 否 |
| 2026-11-18-0017-result-diag.stdout | 2026-11-18 00:12 | 是 | 349 | 卡池前后结果诊断；修复前 before/after 均 25 | 是 |
| 2026-11-18-0022-flag-diag.stdout | 2026-11-18 00:14 | 是 | 358 | 过滤开关与回调诊断；cardsActive=True、sampleShould=True | 是 |
| 2026-11-18-0028-inner-diag.stdout | 2026-11-18 00:18 | 是 | 361 | 修复前卡池内部诊断；确认补丁未执行卡牌移除 | 是 |
| 2026-11-18-0034-cardfix-smoke.stdout | 2026-11-18 00:22 | 是 | 355 | 卡牌池补丁改为后置后的短验证；`cards removed=11 kept=14` | 是 |
| 2026-11-18-0038-full-vanilla-fixed.stdout | 2026-11-18 00:33 | 是 | 644 | 修复后完整原版局；5 类过滤、分类覆盖、49 层上限放弃 | 是 |
| 2026-11-18-0038-full-vanilla-fixed-godot.log | 2026-11-18 00:33 | 是 | 637 | 修复后完整局游戏日志副本 | 是 |
| 2026-11-18-0055-1131-token-diag.log | 2026-11-18 00:55 | 是 | 0 | 0.113.1 Token 诊断启动；字符界面选择未完成，无有效局内记录 | 否 |
| 2026-11-18-0055-1131-token-diag.stdout | 2026-11-18 00:55 | 是 | 267 | 0.113.1 Token 诊断输出；字符界面选择未完成 | 否 |
| 2026-11-18-0100-1131-token-check.stdout | 2026-11-18 01:00 | 是 | 331 | 0.113.1 Token 源级过滤预检；Token 50→39，分类覆盖 0，100 秒终止 | 是 |
| 2026-11-18-0104-1131-full-vanilla.stdout | 2026-11-18 01:11 | 是 | 629 | 0.113.1 完整原版局；摄政、3 幕、victory、退出码 0；`cards-source removed=11 kept=39`；分类覆盖 0 残留 | 是 |

## 0.1.0

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| 2026-11-17-1131-verify-auto.txt | 2026-11-17 04:53 | 否 | 0.2 | 自动模式日志校验输出 | 是 |
| 2026-11-17-1131-主菜单加载与51补丁.log | 2026-11-17 04:53 | 否 | 216.5 | 最终 0.113.1 无头加载，51 个补丁，设置页注册 | 是 |
| 2026-11-17-1910-色彩哲学家-scenario.log | 2026-11-17 19:11 | 否 | 1.1 | 未装补丁的对照场景；证明场景模式绕过主菜单时补丁未安装 | 是 |
| 2026-11-17-1910-色彩哲学家-scenario.stdout | 2026-11-17 19:11 | 否 | 206.5 | 未装补丁的完整对照输出 | 是 |
| 2026-11-17-1914-色彩哲学家-scenario-已装补丁.log | 2026-11-17 19:12 | 是 | 1.1 | 色彩哲学家场景中间尝试日志；补登记 | 否 |
| 2026-11-17-1914-色彩哲学家-scenario.stdout | 2026-11-17 19:12 | 是 | 207.6 | 色彩哲学家场景中间尝试输出；补登记 | 否 |
| 2026-11-17-1915-色彩哲学家-scenario-补丁已装.log | 2026-11-17 19:13 | 否 | 1.1 | 成功场景日志；51 补丁、MGR 移除、3 个原版选项、9 张摄政原版卡 | 是 |
| 2026-11-17-1915-色彩哲学家-scenario.stdout | 2026-11-17 19:13 | 否 | 212.1 | 成功场景完整游戏输出；含补丁安装、自动识别、过滤与奖励探针 | 是 |
| 2026-11-17-1916-autoslay-godot.log | 2026-11-17 19:22 | 否 | 554.8 | AutoSlayer 全跑游戏日志；含 51 补丁、MGR 角色移除；MGR_MOD 仅启动注册 | 是 |
| 2026-11-17-1916-autoslay-standard-seed1.log | 2026-11-17 19:21 | 否 | 130.8 | 内置 AutoSlayer standard seed=1；摄政 A10、3 幕、49 层、victory | 是 |
| 2026-11-17-1916-autoslay-standard-seed1.stdout | 2026-11-17 19:21 | 否 | 563.1 | AutoSlayer 全跑标准输出 | 是 |
| 2026-11-17-MGR启用-verify.txt | 2026-11-17 05:00 | 否 | 0.3 | MGR 自动识别日志校验输出 | 是 |
| 2026-11-17-MGR启用-手动模式-verify.txt | 2026-11-17 05:04 | 否 | 0.2 | MGR 手动模式日志校验输出 | 是 |
| 2026-11-17-MGR启用-手动模式.log | 2026-11-17 05:04 | 否 | 230.6 | MGR 启用时手动模式仍不运行自动识别 | 是 |
| 2026-11-17-MGR启用-自动识别.log | 2026-11-17 04:59 | 否 | 233.2 | MGRMod 临时启用后的自动识别；character=1 | 是 |
| 2026-11-17-发布前最终加载-verify.txt | 2026-11-17 05:08 | 否 | 0.2 | 发布前最终日志校验输出 | 是 |
| 2026-11-17-发布前最终加载.log | 2026-11-17 05:08 | 否 | 218.4 | 发布前最终 DLL 无头加载；51 补丁、设置页、自动识别 | 是 |
| 2026-11-17-手动模式-51补丁-verify.txt | 2026-11-17 04:54 | 否 | 0.2 | 手动模式日志校验输出 | 是 |
| 2026-11-17-手动模式-51补丁.log | 2026-11-17 04:54 | 否 | 217.3 | 手动模式无头加载，确认不运行自动识别 | 是 |
| 2026-11-17-手动模式-verify.txt | 2026-11-17 04:53 | 是 | 0.3 | 手动模式中间校验输出；补登记 | 否 |
| 2026-11-17-手动模式跳过自动识别.log | 2026-11-17 04:53 | 是 | 209.8 | 早期手动模式验证日志，补丁数 47 | 否 |
| 2026-11-17-最终构建-verify.txt | 2026-11-17 05:01 | 否 | 0.2 | 最终构建日志校验输出 | 是 |
| 2026-11-17-最终构建-主菜单加载.log | 2026-11-17 05:01 | 否 | 215.9 | 0.1.0 最终构建无头加载；51 补丁、设置页、自动识别 | 是 |
| 2026-11-17-首次主菜单加载.log | 2026-11-17 04:53 | 是 | 205.7 | 首次 0.113.1 无头加载，47 个补丁 | 否 |
| AutoSlayProbe/AutoSlayProbe.csproj | 2026-11-17 19:09 | 否 | 1.7 | AutoSlay 探针项目文件 | 是 |
| AutoSlayProbe/ProbeMod.cs | 2026-11-18 01:32 | 否 | 28.7 | AutoSlay 探针源码；含选择、分类覆盖与飞溅审计 | 是 |
| AutoSlayProbe/bin/Release/AutoSlayProbe.deps.json | 2026-11-17 19:09 | 是 | 0.4 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/bin/Release/AutoSlayProbe.dll | 2026-11-18 01:33 | 是 | 36 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/bin/Release/AutoSlayProbe.pdb | 2026-11-18 01:33 | 是 | 17.9 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/bin/Release/AutoSlayProbe.runtimeconfig.json | 2026-11-17 19:09 | 是 | 0.4 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/deployed/AutoSlayProbe/AutoSlayProbe.dll | 2026-11-17 19:12 | 否 | 13 | 临时 AutoSlay/场景探针源码与构建；最低游戏版本 0.111.0；2026-11-18 增加摄政选择、分类覆盖、卡池回调、飞溅注入与候选审计；文件 AutoSlayProbe.dll | 是 |
| AutoSlayProbe/deployed/AutoSlayProbe/mod_manifest.json | 2026-11-17 19:09 | 否 | 0.3 | AutoSlay 探针清单 | 是 |
| AutoSlayProbe/mod_manifest.json | 2026-11-17 21:25 | 否 | 0.3 | AutoSlay 探针清单 | 是 |
| AutoSlayProbe/obj/AutoSlayProbe.csproj.nuget.dgspec.json | 2026-11-17 19:09 | 是 | 2.2 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/AutoSlayProbe.csproj.nuget.g.props | 2026-11-17 19:09 | 是 | 1.1 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/AutoSlayProbe.csproj.nuget.g.targets | 2026-11-17 19:09 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/.NETCoreApp,Version=v9.0.AssemblyAttributes.cs | 2026-11-17 19:09 | 是 | 0.2 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.AssemblyInfo.cs | 2026-11-18 01:20 | 是 | 1 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.AssemblyInfoInputs.cache | 2026-11-18 01:20 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.GeneratedMSBuildEditorConfig.editorconfig | 2026-11-17 19:09 | 是 | 0.7 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.GlobalUsings.g.cs | 2026-11-17 19:09 | 是 | 0.3 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.assets.cache | 2026-11-17 19:09 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.csproj.AssemblyReference.cache | 2026-11-18 01:20 | 是 | 19.5 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.csproj.CoreCompileInputs.cache | 2026-11-17 19:09 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.csproj.FileListAbsolute.txt | 2026-11-17 21:08 | 是 | 1.6 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.dll | 2026-11-18 01:33 | 是 | 36 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.genruntimeconfig.cache | 2026-11-17 19:09 | 是 | 0.1 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.pdb | 2026-11-18 01:33 | 是 | 17.9 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/Release/AutoSlayProbe.sourcelink.json | 2026-11-18 01:20 | 是 | 0.2 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/project.assets.json | 2026-11-17 19:09 | 是 | 2 | 构建中间文件/产物；可由源码重建 | 否 |
| AutoSlayProbe/obj/project.nuget.cache | 2026-11-17 19:09 | 是 | 0.2 | 构建中间文件/产物；可由源码重建 | 否 |
| autoslay/colorful-philosophers.scenario | 2026-11-17 19:10 | 否 | 0.1 | 批量目录；补登记；文件 colorful-philosophers.scenario | 是 |
| verify-headless.sh | 2026-11-17 05:00 | 否 | 1.5 | 无头日志校验脚本 | 是 |
| 游戏内验收清单.md | 2026-11-17 05:07 | 否 | 1.7 | 自动/手动/模组角色/空集合/旧版验收步骤 | 是 |

## 0.0.0

| 文件名 | 创建时间 | 是否清理 | 文件大小（KB） | 用途 | 引用和复用 |
|---|---|---|---:|---|---|
| 无 | - | 是 | - | - | - |

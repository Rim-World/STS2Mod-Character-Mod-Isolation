# 055-E 真实 Steam 双端尝试

- 时间：2026-12-14 16:45
- 类型：E（关键证据）
- 状态：真实 Steam 大厅创建已验证；双玩家会话失败；CMI 多人策略未验证
- 发布边界：用户 2026-12-14 16:49 决定不再要求第二个 Steam 账号；真实 Steam 传输保持未验证，不列为 0.5.2 发布门槛
- 对象：CharacterModIsolation 0.5.2 候选 DLL `95896595...`；MPTestProbe 0.1.0；Slay the Spire 2 0.115.0（commit `5b7e59a8`）
- 提交：`33f4537e18`（测试探针、驱动、证据与文档）
- Steam：public-beta；Steam 客户端已运行

## 一、目的

验证 0.5.2 的多人策略在真实 Steam 传输上能否完成主机建房、客户端加入和 CMI 握手。

此前的多人结果只使用本地 ENet 和 `--force-steam=off`。本次不跳过 Steam。

## 二、环境与步骤

- 主机和客户端分别启动一个 `SlayTheSpire2.exe`。
- 启动参数只有 `--headless` 和 `--log-file=...`；没有传 `--force-steam=off`。
- 两个进程都设置 `SteamAppId=2868840`，并各自使用一份测试 APPDATA 副本。
- 测试模组 `MPTestProbe` 使用游戏的 `NMultiplayerTest` 测试场景。
- 主机通过 `NMultiplayerTest.StartHost(steam: true)` 创建 Steam 大厅。
- 客户端通过 `SteamClientConnectionInitializer.FromLobby(lobbyId)` 加入同一大厅。
- 主机期待 2 个玩家；客户端设置角色后准备。
- 两个进程都加载 CMI 0.5.2 与 RitsuLib 0.6.21。

Steam 配置中只有一个已保存账号。主机和客户端因此使用同一个 Steam 账号；日志中的 SteamID 已脱敏。

## 三、结果

| 检查 | 结果 | 证据 |
|---|---|---|
| 主机 Steamworks 初始化 | 通过 | `Steamworks initialization succeeded!` |
| 主机创建 Steam 大厅 | 通过 | `Successful host`；`steam-lobby=109775243161872623` |
| 客户端 Steamworks 初始化 | 通过 | `Steamworks initialization succeeded!` |
| 客户端发起大厅加入 | 已执行 | `JoinFlow`、`Attempting to enter lobby`、`Connecting to user <SteamID 已脱敏>` |
| 主机看到第二个玩家 | 失败 | `host lobby players=1 expected=2` |
| 客户端完成连接 | 失败 | 没有 `Successfully connected`、`Successfully joined lobby` 或 CMI 策略消息 |
| CMI 多人策略握手 | 未验证 | 双玩家会话未形成 |
| 启动多人局 | 未验证 | 主机在 120 秒后退出 |

主机日志末尾：

```text
[SteamHost] Initializing Steam host. Our player id: <SteamID 已脱敏>
Successful host
[MPTestProbe] steam-lobby=109775243161872623
[MPTestProbe] host lobby players=1 expected=2
[DEBUG] [SteamHost] Stopping host
[INFO] [StartRunLobby ...] Disconnected from host, reason: Quit
```

客户端日志末尾：

```text
[INFO] [JoinFlow] Beginning join with initializer SteamClientConnectionInitializer player:  lobby: 109775243161872623
[DEBUG] [SteamClient] Attempting to enter lobby 109775243161872623
[DEBUG] [SteamClient] Connecting to user <SteamID 已脱敏>
```

## 四、原因与边界

已确认：主机和客户端使用同一个 Steam 账号。Steam 大厅的成员由 SteamID 标识，不是由进程标识。两个进程不能在同一大厅中形成两个不同的 Steam 成员。

未确认：Steam 返回给客户端的具体错误码。客户端日志停在 `Connecting to user`，主机日志只显示玩家数为 1；没有捕获到明确的 Steam 错误结果。

这次失败不证明 CMI 的 Steam 同步代码有错误。失败发生在形成双玩家会话之前，CMI 策略消息没有发出。

本次也没有验证以下内容：

- 真实 Steam 的主机/客户端 CMI 策略下发与确认。
- 真实 Steam 的读档、断线重连。
- 多人局内角色模组内容移除。
- 不同 Steam 账号之间的 P2P 连接。

## 五、后续

真实 Steam 双端需要两个同时在线、SteamID 不同的账号。可选条件：

1. 第二台电脑和第二个 Steam 账号（推荐）。两台机器分别登录不同账号，主机创建大厅，客户端通过邀请或大厅 ID 加入。
2. 同一台电脑上的两个 Windows 用户会话，各登录一个 Steam 账号；需要两个 Steam 客户端和两个账号同时在线。

测试驱动已保留：[run_steam_mp.py](../8.TEST/0.5.2/review-20261214/run_steam_mp.py)。第二账号具备后，只需替换客户端 APPDATA/Steam 登录环境并重新运行。

## 六、证据

- [steam-mp-host.stdout](../8.TEST/0.5.2/review-20261214/steam-mp-host.stdout)：主机完整 stdout；约 456 KB。
- [steam-mp-client.stdout](../8.TEST/0.5.2/review-20261214/steam-mp-client.stdout)：客户端完整 stdout；约 456 KB。
- steam-mp-host.stderr：`8.TEST/0.5.2/review-20261214/steam-mp-host.stderr`（主机 stderr，约 94 KB；已于 2026-12-17 按用户授权移入回收站，不再提供文件链接）。
- steam-mp-client.stderr：`8.TEST/0.5.2/review-20261214/steam-mp-client.stderr`（客户端 stderr，约 91 KB；已于 2026-12-17 按用户授权移入回收站，不再提供文件链接）。
- [steam-mp-driver.out](../8.TEST/0.5.2/review-20261214/steam-mp-driver.out)：驱动摘要；约 97 KB。
- [run_steam_mp.py](../8.TEST/0.5.2/review-20261214/run_steam_mp.py)：可重复的真实 Steam 双端驱动；约 3.6 KB。
- [MPTestProbe](../8.TEST/0.5.2/MPTestProbe/Probe.cs)：Steam/ENet 测试探针源码；约 16.5 KB。

测试 APPDATA 副本已移入回收站；上述 stdout、驱动摘要与脚本保留，两份 stderr 已于 2026-12-17 按用户授权移入回收站。测试探针已移出游戏 `mods`；游戏当前只有生产模组 `CharacterModIsolation`。

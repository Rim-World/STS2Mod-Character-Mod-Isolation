# 027-E 单 DLL 跨版本验证

- 建立时间：2026-12-02 23:12
- 测试游戏：Slay the Spire 2 `v0.114.0`，commit `a7b9a9c0`，beta 分支
- 历史对照：Slay the Spire 2 `v0.111.1`，commit `cc1f9462`
- 测试对象：CharacterModIsolation `0.3.1`
- 被测 DLL：`CharacterModIsolation.dll`，SHA-256 `2e473c5bb42fd6d36394069ee7c240450b6f97d30c7dec72cf11dab6e1943136`
- 构建来源：0.111.1 游戏程序集，RitsuLib `0.6.16`，编译入口 `0.111.0`
- 测试工具：`8.TEST/0.3.0/P0Probe`；只用于强制角色、注入飞溅和读取运行状态
- 结论：同一个 0.111.1 编译 DLL 已在 0.114.0 完成主菜单加载、原版摄政 49 层 victory、P4 特殊路径和 MGR 短局。单 DLL 跨 0.111.1/0.114.0 的兼容性成立。

## 一、目的

此前 0.111.1 和 0.114.0 分别使用不同编译产物：

| 版本 | 测试 DLL SHA-256 |
|---|---|
| 0.111.1 | `2e473c5bb42fd6d36394069ee7c240450b6f97d30c7dec72cf11dab6e1943136` |
| 0.114.0 旧测试 | `529264f73dca21acd83f04c84b15df69ab51256cc4204d8811eb863d849820e7` |

两个文件不同，不能证明发布包中的单个 DLL 同时支持两个版本。本轮把 0.111.1 编译的 DLL 原样部署到 0.114.0 运行。

## 二、0.114.0 原版完整局

### 2.1 启动与补丁

| 项目 | 结果 |
|---|---|
| 游戏版本 | `v0.114.0`，commit `a7b9a9c0` |
| CMI 加载 | `CharacterModIsolation 0.3.1.0` |
| 补丁 | `installed=52 failed=0` |
| 设置页 | `page registered` |
| 自动识别 | `mods=46 character=1`；`MGRMod` |
| 运行上下文 | `active=True reason=vanilla-run characterOwner=vanilla isolated=[MGRMod]` |
| 卡牌源 | `category=cards-source removed=3 kept=39` |

### 2.2 结果

| 项目 | 结果 |
|---|---|
| 角色 | 摄政 |
| 种子与模式 | `seed=1`，standard |
| 结局 | `outcome=victory`，3 幕，floor 49 |
| 游戏内耗时 | 约 7 分 13 秒 |
| 包装脚本 | `timedOut=False`；退出码字段为空 |
| 飞溅 | `attackCandidates=165 isolated=0`；50 次候选记录，46 次实际出牌，均无 MGR 内容 |
| 万花筒 | `pools=6 all=7 removed=1` |
| Orobas | `options=6`；六个原版角色，不含 MGR |
| 色彩哲学家 | `options=3`；DEFECT、IRONCLAD、SILENT |
| CMI 错误 | 无 `MissingMethodException`、`MissingFieldException`、`TypeLoadException` |

日志：

- `8.TEST/0.3.1/20261202-2255-114-cross111-vanilla-full.stdout`
- `8.TEST/0.3.1/20261202-2255-114-cross111-vanilla-full.game.log`

## 三、0.114.0 MGR 短局

| 项目 | 结果 |
|---|---|
| 强制角色 | `MGR_MOD_CHARACTER_MGR_CHARACTER` |
| 运行上下文 | `active=False reason=no-other-character-mods characterOwner=MGRMod protected=[MGRMod] isolated=[]` |
| 飞溅候选 | `attackCandidates=197 isolated=0` |
| 万花筒 | `pools=7 all=7 removed=0` |
| Orobas | `options=7`，包含 MGR |
| MGR 开局牌 | 保留 MGR_STRIKE、MGR_DEFEND、LITTLE_PARADE、LULLABY |
| 结束方式 | 150 秒主动结束；`timedOut=True`；无 CMI 异常 |

本项只验证 MGR 自身内容不被误删，不验证 MGR 与 Watcher 双角色隔离。Watcher 在本轮保持禁用；双角色隔离本轮未在 0.111.1 补测，原因是 Watcher 版本门，不代表该能力不再需要。

日志：

- `8.TEST/0.3.1/20261202-2302-114-cross111-mgr-short.stdout`
- `8.TEST/0.3.1/20261202-2302-114-cross111-mgr-short.game.log`

## 四、与 0.111.1 证据对照

| 项目 | 0.111.1 | 0.114.0 |
|---|---|---|
| 同一 DLL SHA-256 | `2e473c5b...` | `2e473c5b...` |
| CMI 版本 | `0.3.1.0` | `0.3.1.0` |
| 补丁 | 50 | 52 |
| 原版完整局 | 49 层上限主动结束，退出码 0 | floor 49 victory |
| MGR 短局 | 保护 MGR，飞溅 161 候选、0 模组 | 保护 MGR，飞溅 197 候选、0 模组 |
| 飞溅/万花筒/Orobas | 通过 | 通过 |

0.111.1 的旧证据见 [026-E](026-E-1111运行验证.md)；0.114.0 旧编译产物证据见 [025-E](025-E-114运行验证.md)。

## 五、限制

- 0.114.0 是当前实测版本；后续 0.114.x 补丁仍需按实际程序集复测。
- 0.114.0 的同一 DLL 三连局缓存未重跑；0.3.0 与 0.114 编译产物已有缓存证据。
- 设置页视觉、选人界面、旧存档、多人、随机角色仍需人工验收。
- 测试期间只启用 MGR，未启用 Watcher；因此本轮不产生双角色隔离证据。
- 日志中存在其他模组的既有错误：`OstyAnime` 休眠补丁失败；与本 DLL 无关，CMI 自身无加载异常。

## 六、清理

- CMI 测试后仍安装 0.111.1 编译 DLL；设置恢复为禁用。
- 测试设置、CMI 设置与 `modded/profile1` 备份：`TMP/0.3.1/backup-20261202-2248/`。
- 测试探针已从游戏 `mods` 移出：`TMP/0.3.1/P0Probe-cross-20261202-2304/P0Probe`。
- 游戏进程已关闭。
- P0Probe 源码仍在 `8.TEST/0.3.0/P0Probe`。

## 七、变更记录

| 时间 | 变更 |
|---|---|
| 2026-12-02 23:12 | 建立报告；记录 0.111.1 编译 DLL 在 0.114.0 的完整局、MGR 短局与单 DLL 结论 |
| 2026-12-02 23:35 | 修正表述：0.111.1 双角色隔离本轮未补测，不表示该能力取消 |

# 最终产物登记

- 建立时间：2026-11-17 02:16
- 当前版本：0.5.7（已打 `v0.5.7` tag，已于 2026-12-17 打包并发布 GitHub Release `v0.5.7`）。本目录现有 0.5.7、0.5.3、0.5.2、0.5.0 四个包；0.5.0 最旧，按三版保留规则待用户许可移入回收站，本轮未删除。本机默认 `mods/CharacterModIsolation` 已安装 0.5.7（2026-12-17 04:40，见 [078-R](../3.DOCS/078-R-安装副本停留在0.5.3的调查与0.5.7升级.md)）。
- GitHub Release：`v0.5.7`，附件 `CharacterModIsolation-0.5.7.zip`，发布地址 https://github.com/Rim-World/STS2Mod-Character-Mod-Isolation/releases/tag/v0.5.7
- 最近发布：0.5.7（2026-12-17）。历史 Release：`v0.5.0`、`v0.3.5`、`v0.3.4`；0.3.6、0.3.7、0.4.0 未单独发布，功能随 0.5.0 发布；0.5.1 至 0.5.6 未发布；Steam 工坊上传由用户本人负责
- 说明：只登记可分发产物；测试日志、探针与临时文件不放入本目录。
- 大小口径：文件字节数除以 1024 后四舍五入到整数 KB。
- 保留现状：当前保留 0.5.7、0.5.3、0.5.2、0.5.0 四个包。最旧的 0.5.0 待用户明确许可后移入回收站，本轮没有删除或移动旧成品。用户于 2026-12-15 同意清理，0.4.0 旧包（1,290,814 字节，SHA-256 `86904f67...`）于 21:57 移入回收站；0.3.7 于 2026-12-15 移入回收站；0.3.1 至 0.3.6 已移入回收站；0.3.4、0.3.5、0.3.6 于 2026-12-13 清理。
- 0.5.5 仅打源码标签；未做打包发布，未新增 ZIP，也未改变 0.5.3 成品与安装副本。当时的候选曾存于 `TMP/0.5.5/final-20261216/build/`；用户于 2026-12-17 批准回收，现不作为可复跑副本。
- 0.5.6 同样仅打源码标签；没有可分发的 0.5.6 ZIP，原 `TMP/0.5.6/build/` 已按用户批准回收。用户已确认真实 Steam 双端不做；不改变 0.5.3 成品与安装副本。
- 0.5.7：2026-12-17 从当前 main 源码隔离构建并打包；DLL 197,632 字节、SHA-256 `cc04d4b0...`，ZIP 1,331,224 字节、SHA-256 `3dc4a974...`。GitHub Release 已发布，下载附件哈希与本地一致。原 `TMP/0.5.7` 旧测试副本此前已按用户批准回收；本次发布构建暂存保留在 `TMP/0.5.7/release-20261217/`。运行证据来自同源码候选，未为新哈希重跑游戏；核对见 [077-R](../3.DOCS/077-R-0.5.7发布与安装版本核对.md)。发布时本机 `mods/CharacterModIsolation` 仍为 0.5.3；随后于 2026-12-17 04:40 备份旧文件并升级到 0.5.7，见 [078-R](../3.DOCS/078-R-安装副本停留在0.5.3的调查与0.5.7升级.md)。

| 放入时间 | 名称 | 版本号 | 大小 | 说明 |
|---|---|---|---:|---|
| 2026-12-17 04:15 | CharacterModIsolation-0.5.7.zip | 0.5.7 | 1300 KB | DLL + `mod_manifest.json` + `mod_image.png` + 封面 `CharacterModIsolation.pck`；DLL SHA-256 `cc04d4b0...`；包 SHA-256 `3dc4a974...`；DLL 197,632 字节、PCK 530,884 字节；RitsuLib 0.6.23；当前 main 源码隔离构建 0 错误、0 警告；同源候选已有运行验证，本二进制未重跑游戏；GitHub Release `v0.5.7` 于 2026-12-17 发布，见 077-R |
| 2026-12-15 21:34 | CharacterModIsolation-0.5.3.zip | 0.5.3 | 1278 KB | DLL + `mod_manifest.json` + `mod_image.png` + 封面 `CharacterModIsolation.pck`；DLL SHA-256 `82e3dfd0...`；包 SHA-256 `5570d4b3...`；RitsuLib 0.6.23；0.115.0 故障注入 13 项通过；0.111.1 仅编译；未发布 Release |
| 2026-12-14 17:05 | CharacterModIsolation-0.5.2.zip | 0.5.2 | 1278 KB | DLL + `mod_manifest.json` + `mod_image.png` + 封面 `CharacterModIsolation.pck`；DLL SHA-256 `f2d516e3...`；包 SHA-256 `874d14ab...`；RitsuLib 0.6.22；0.111.1 编译、0.115.0 自动 MGR 探针通过；已打 tag，未发布 Release |
| 2026-12-12 05:49 | CharacterModIsolation-0.5.0.zip | 0.5.0 | 1281 KB | DLL + `mod_manifest.json` + `mod_image.png` + 封面 `CharacterModIsolation.pck`；DLL SHA-256 `fb3d52b3...`；包 SHA-256 `b0615177...`；0.111.1 无头 56 补丁、0 失败、本地 ENet 握手；0.115.0 编译；真实 Steam 双端/读档/重连未验收；已于 2026-12-13 发布 |

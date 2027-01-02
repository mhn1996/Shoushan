# 守山 · 开发接续

中文简洁汇报。用户负责策划、审美、试玩与决策。Codex 负责核心代码、集成、调参和运行验证。按需读文件，暂不引入 CI、后台或第二引擎。完整索引见 README.md。

## 当前进度

Unity 6000.0.23f1 + URP 17.0.3，唯一工程 Shoushan/，场景 Assets/Gate.unity。Windows x64。五分钟与十六分钟模式均可玩。M6.5 已接入水墨 UI、统一楷体和 34° 透视。保留原标题、左上头像、白衣青剑、现有战斗数值和全部回归，暂停 M7。

第四阶段已确认 art/hero-v2/c/ 的 C 版白衣剑修，约 2.7 头身，可见高 35 像素。保留萌系眉眼、紫黑高马尾、金冠、白袍和左手青剑。三向立姿与右向待机已通过。现采用四向动画、八向移动。普通启动使用 Resources/HeroC.bytes 的 80 帧，tools/play-hero-c.cmd 试玩，-reviewHeroC 自动验收，-legacyHero 回退 SwordImmortal。动画见 art/hero-v2/c/cardinal.gif，正背面步态已收窄。Actors.cs 中 0..19 为旧主角，20..382 为怪物。不要把试镜合成图当成实机。

第五阶段首版已接入。CombatEffects.cs 使用独立的命中余光记录，InterfaceMotion.cs 使用界面时钟。普通启动默认启用，-classicFx 对照旧战斗特效，-reviewFX -fxClip 跑特效验收。特效实机记录和未测项见 docs/特效与试玩.md，素材许可见 references/ArtInbox/README.md。下一步先由用户试玩复核，不自动进入第六阶段。

Game.cs、BattleProjection.cs、Actors.cs 共用主相机投影。俯角 34°、垂直 FOV 22°、距离 38。Lens.shader 读取主相机深度，F2 看景退出后恢复战斗机位。详见 docs/镜头规范.md。旧横跨全屏条带由 CourtBuilder.Rail 坐标错误引起，已修复。未经确认不重烘地图，不单独还原烘焙场景或网格。

## 已定方向

东方修仙、HD-2D 像素角色与立体山水、俯视半自动割草，无选英雄，局内随机成长。references/concept/sect.png 是用户已确认的美术基准图，非实机。保留银杏山门、南侧单路来敌、暖金阵眼、白衣青剑、紫色妖群和开阔战场。参考《疾星斩月》2.79 的练功房、经济和回防节奏。references/地图/ 有静态分析与技能素材，按需读。原图有选英雄，升级三选一是本项目新增。完整系统选 C+D，随机 1–4 条有品质的战斗词条，灵石锁定、洗练。旧参悟 HTML 仅为早期试抽。

空格长局，数字 5 快速守阵。T 洞府，Q/E 换档，G 试炼，B 淬锋，Tab 守山图，F2 看景，长局 I 炼器阁、J 绝学、H 支线、7/8/9 灵晶档。Esc 暂停，R 重开需确认，F1 帮助。历史里程碑见 docs/ROADMAP.md，玩法资料见 docs/玩法/。

## 协作与资料

- 私有仓库 mhn1996/Shoushan。main 为验收基线，Codex 直接在 feature/hero-animation 制作，验收后再合并。停止使用 Pacific Code。
- 原地图和 SE 演讲 PDF 通过 Git LFS 保存于 references/地图/ 和 references/HD2D/，仅供研究，禁止打进客户端。实机对照看 references/实机基线/。素材记录看 references/ArtInbox/README.md。
- .local/ 仅在本机。旧 Godot 源码、BeforeHarness、CodexBefore、HarnessStudy、DSH34 源码备份在 .local/history/，保留回滚用。不要重跑旧制图脚本。Forge 环境在 .tools/forge-env/Scripts/python.exe。本机 Pacific AI 文档在 .local/Pacific-AI.md。不要输出或提交凭据。已有场景素材无需重复生成，付费调用遵循用户授权。

## Windows 构建与验收

工程根目录使用 PowerShell。先确认 Unity 与 Shoushan 未占用工程，不强关用户进程。确认 Shoushan/Assets/Court/Retreat.asset 存在，否则 Build.Windows 会触发重烘。tools/build-unity.cmd 构建成功后会启动游戏。以下命令用于分步验收，每步确认成功后继续。

```powershell
New-Item -ItemType Directory -Force -Path builds | Out-Null
& .\.tools\Unity6\Editor\Unity.exe -batchmode -quit -projectPath "$PWD\Shoushan" -executeMethod Build.Windows -logFile "$PWD\builds\unity.log" | Out-Null
Select-String -Path builds/unity.log -Pattern 'error CS|Shader error|Exception:|M0 PASS|M1 PASS|M3 .*PASS|M4 .*PASS|M5 M6 PASS|Build Successful'
& .\builds\Unity\Shoushan.exe -verify -captureAll -screen-width 1280 -screen-height 720 -logFile "$PWD\builds\player-ui.log" | Out-Null
Select-String -Path builds/player-ui.log -Pattern 'Exception|Error|UI menu regression PASS|Player PASS'
```

再用 1920×1080 验证。-review 单独运行，检查洞府四角、南路、首领预警与脚点。反投影可用 -executeMethod BattleChecks.Run。CameraStudy 试镜写 builds/CameraStudy/，不覆盖已确认参考图。新实机截图自动写 builds/Preview/，检查时间和内容。上次已通过 M0/M1/M3–M6、两档分辨率和 140 个投影点，未做完整人工试玩或性能压测。12 局目标为三种构筑各 3 局主动获胜、另 3 局贪刷失守。交还时说明实际改动、验证、未测项和风险，别堆叠旧交接单。

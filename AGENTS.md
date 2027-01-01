# 守山 · 跨设备接续

用中文，简洁汇报。用户独立开发，负责策划、审美、试玩与决策。Codex 负责核心代码、集成、调参和运行验证。用户明确暂缓工程化，能跑优先，不主动引入 Git、CI、策划后台或双引擎维护。节省上下文，按需读文件。

## 最新交接 · Git 协作及第四阶段返工

用户已启用 Git。本节优先。私有仓库 mhn1996/Shoushan，Game 为仓库根目录。main 为本机验收基线，Pacific Code 在 feature/hero-animation 上提交，Codex 在本机独立检查后再合并。不将账号、令牌、受限素材、Unity 缓存及打包产物提交到 Git。

Pacific Code 首版 160 帧仅在远端试作，造型未通过，未接入 Unity。返工先看 builds/ForgeStudy/long.png 和 Masters.png 的最左侧白衣剑修。详见 analysis/PCode-04.md。第一轮只交三向立姿对比，等待用户确认后再扩动画。保留现有角色作为回退，暂停 M7。

## 上次交接 · Codex 复核 DSH 后修复第三阶段

本节优先。不要按旧 DSH-START.md 重做或覆盖工作区。DSH 原始交还停在 03-01，实际已改镜头但 player34.log 在 F2 恢复时报错，原现场保存在 builds/DSH34/dsh-last。Codex 已统一 Game、Menus、MenuChecks、BattleProjection、Actors 的 34° 透视和脚点，Lens.shader、ChestDepth 改用场景渲染目标的深度，BattleReview、Editor/BattleChecks 校验实机与反投影。保留标题、水墨 UI、楷体、原战斗逻辑，未重烘。

复核用常规构建、-verify -captureAll、单独 -review 和编辑器 -executeMethod BattleChecks.Run。日志看 builds/DSH34/codex-*.log，截图看 builds/Preview/ 的 review-gate、gate-depth、sword、south、corner-*、flat-rings、bossWarning。后续先手玩看跟随和遮挡，核对场景比例，再按 analysis/DSH-04-主角完整动画.md 做单方向修长剑修样稿。当前 SwordImmortal 仍是原版四姿势。暂停 M7，不擅自调用外部模型。

## 历史交接 · 用户手动交给 DSH 的第三、四阶段

本轮优先遵循本节。交接材料已准备，尚未执行。用户自行启动 DSH，由 DSH 在本机完成实现与验证，之后 Codex 独立复核。不要调用外部模型接口或再次委托，忽略旧 DeepSeek-task.txt 和下方历史任务安排。

1. 先读根目录 DSH-START.md，再完整读 analysis/DSH-34-总任务书.md。若已有 builds/DSH34/交还.md，核对现场后从未完成步骤接续。
2. 按 analysis/DSH-03-透视与景深.md 从 01 开始，先保护基线，再做统一投影、34° 透视、场景比例与远景柔化。通过验收后再接入第四阶段。
3. 按 analysis/DSH-04-主角完整动画.md 先验证修长白衣青剑单方向样稿，再扩八向。每步记录到 builds/DSH34/交还.md，保留真实截图与日志。结束时更新本节，写清未通过和未测试项，交还 Codex。
4. 第四阶段结束即停。analysis/DSH-56-后续验收.md 仅为后续预案，M7 继续暂停。

## M6.5 全局 UI 第二期已接入，暂停 M7

保留原画，Menus、InkUI、Game、Workshop、Journal、MenuChecks 已更新。主菜单墨刷选中、卷轴暂停/确认/操作指南、宣纸炼器阁/行囊/地图/破境/胜败结算已接入。行囊立绘暂用第一套白衣，战斗帧和镜头未改。炼器阁可点击选择部位、套装、品质及操作，行囊可点绝学与合成，右上可返回。地图沿 Ridge.Edge 绘制，敌人与玩家用同一投影。720p、1080p 独立版和 M0/M1/M3/M4/M5 M6 回归通过，已检查 builds/Preview/ 的 pause、confirm、guide、workshop、journal、ridge、retreat-map、relics、results、defeat 等。自动回归含模拟点击购买、穿戴和余额不足，不代表完整键鼠人工试玩。下一步第三阶段为 34° 透视、统一投影和景深，禁止直接改相机角度或重烘地图。

## M6.5 第一期记录

InkUI.cs、Status.cs、Game.cs、Menus.cs、MenuChecks.cs 已接入宣纸参悟、菱形头像与技能、墨迹底栏、回防红色提示。修长版第一套白衣头像暂用。图源见 analysis/ArtInbox/README.md。键盘不变，鼠标走 CardInput 和共用矩形。Windows 构建与 M0/M1/M3/M4/M5 M6 自动回归通过，720p 和 1080p 独立版菜单与 Player PASS。看 builds/Preview/sword.png、cards.png、wash.png、raid.png。cards-full.png 是单独高余额模拟验图，未改正式数值。未人工跑完整键鼠。


用户确认全界面统一用试镜左上角楷体，含数字、按键、标题和正文，避免混用现代字体。只学习参考作品参数，素材自行创作或使用已获许可的资源。ForgeStudy/index.html 和 Unity Game、Menus、Status、Workshop 已统一 KaiTi，缺失时按楷体家族、宋体回退。720p Windows 构建和自动回归通过，已复核菜单、暂停、洞府、炼器阁并修正换行。镜头与人物仍为试镜阶段。

用户认为现有实机人物和 UI 仍不够精致。先看 analysis/银杏峰试镜.md 和 builds/ForgeStudy/index.html。CameraStudy.cs 是仅编辑器试镜工具，已有四种真实机位输出。新人物动作、镜头、PVFX 仍为独立样稿。新版 HUD 与参悟已经接入可玩版。用户已选定 34° 透视、远景柔化、修长版剑修，保留白衣青剑。具体服装尚未指定。见 analysis/银杏峰试镜.md 最新实测，原作场景相机水平 FOV 40° 与俯角不同。勿直接修改 View 角度，需先解决世界与屏幕投影。Forge 已安装，脚本用 .tools/forge-env/Scripts/python.exe。保留原版标题。不要复制原作资源。

## 可玩版基线 · Codex 已复核并接入新版 UI、角色、特效，暂停 M7

本节优先于下方 DS 历史记录。用户认可原背景，继续保留。可直接通过 Pacific AI 让 DeepSeek 写部分重复代码，Qwen 生成原创候选图，Codex 审核接入。下方旧任务请勿重复执行。

- Menus.cs 与 TitleQwen.jpg.meta 保留原构图，修退出取消、鼠标、失焦和重开确认。MenuChecks.cs 由 DS 协助起草，已纠正状态字段和选牌断言。通过真实 AdvanceBattle 检查暂停冻结 60 步、选牌再恢复、选择后走时。失焦直接调用 LoseFocus 逻辑，未模拟系统 Alt+Tab。
- Game.cs、Status.cs、Workshop.cs、Journal.cs 使用 SkillsQwen 与 GearQwen 两张新图集，自绘固定像素边饰。点击长局右下绝学可施放，切招用 J 面板。旧 UiPack、原脚本备份在 builds/HarnessStudy/pre-ui-repair。不要重跑旧制图脚本。来源见 analysis/ArtInbox/README.md。
- SwordImmortal.cs 为参考 Hero-Qwen 三视图后独立制作的 48×40 像素帧，5 视向加镜像组成 8 向，每向站立、两步、施法。Actors.cs 沿用 0..19 主角索引，怪物不变。Actors.shader 加闪避残影。程序绘制落雷、冰印，新增真实触发 effects、arts、dash 验图，飞剑原拖尾保留。
- Windows 构建成功，M0/M1/M3/M4/M5 M6 自动回归通过。1280×720 和 1920×1080 的 -verify -captureAll 均有 UI menu regression PASS 和 Player PASS。builds/Preview 是最近 1080p 实机输出，已看主界面、参悟、装备、战斗和技能等。未做性能压测、全键鼠人工操作或手玩十二局。下一步优先实玩检查步态、施法连贯和技能反馈，暂不扩玩法。

用户已明确内容暂时够了。沿用 Unity 6 URP、五分钟和十六分钟两种模式。优先主菜单、暂停、HUD、白衣剑修、技能反馈。先看 builds/Preview/ 的 modes、pause、sword、check、directions 五张图，再打开 analysis/ArtInbox/Title-Qwen.png。旧文档中“暂停精修”“下一步 M7”“Esc 退出”“R 直接重开”和截图放在 builds/Unity 的描述已过时。不要改战斗数值、扩玩法或重烘地图。

### DS 历史交接（2026-12-31，已复核，下方旧记录供追溯）

用户要求先暂停；交付了标题与 UI 首轮，主角为未接入的小样，特效未开工。

- 第 1 步已接入原标题候选为 `Resources/TitleQwen.jpg`，云海 `_Sky` 不改且资源缺失时有兜底。新 `modes.png` 已看图，左侧标题避开右侧剑仙/山门；初版标题平铺和飞鸟挡剑已修。新增 `MenuChecks.cs` 回归已通过：长/快模式、确认框取消、暂停逻辑时钟、恢复选牌、切窗焦点。自动验图结束退出后，回主菜单请按 R。切窗时帮助只在主菜单/暂停所属层关闭。鼠标与方向键输入目前用 GetKeyDown/GetMouseButtonDown 真值接口，未实测完整键鼠组合；完整六档**尚未**集成。
- 第 2 步首轮已接入，未最终验收。[UI 图集](<C:/Users/a/Desktop/Game/Shoushan/Assets/Resources/UiPack.png>) 采用 Craftpix 面板小格重色与 Glionox 图标；Status/Game/Journal/Workshop 已接四角 Plate/Frame、参悟、装备、行囊、结算和血条。`Game.Notice()` 集中处理警告与提示，保留回防、试炼、淬锋、缺石和换档信息。最新 [HUD](<C:/Users/a/Desktop/Game/builds/Preview/sword.png>)、[暂歇](<C:/Users/a/Desktop/Game/builds/Preview/pause.png>)、[参悟](<C:/Users/a/Desktop/Game/builds/Preview/cards.png>)、[洞府](<C:/Users/a/Desktop/Game/builds/Preview/check.png>) 已看图；装备/行囊在 21:38 看过，22:54 再缩小图标、调整行囊提示行距，尚未重新抓其全图，最终需复查。左上角文字贴瓶、行囊图标与文本的留白、右下技能间距可继续精调。保留旧 `emblems` 字段未删，无用途，日后清理。无马匹图标，洞府用龙/兽图标替代 Q/E 提示。
- **第 3 步是小样，未替换游戏帧。** [小样总表](<C:/Users/a/Desktop/Game/builds/HarnessStudy/hero-study.png>)、[四张候选图集](<C:/Users/a/Desktop/Game/builds/HarnessStudy/hero-candidate>) 留在工作目录，未打进包。依据 Sscary 的 Idle 六向、Walk 八帧/向和 Dash 单图重着色成白袍墨发、少量青飘带，Cast 暂借 Idle。看过但高马尾、纯侧面和施法连贯性还不够，不能视作一套可替换成品。四张各 384×512、每格 48×64；Actor 仍是旧 23×24 帧、旧怪物索引 0..382 未动。后续在独立小包里验证脚底锚点、投影和移动/静止施法才替换。
- **第 4 步特效暂未开工。** 仅在 `builds/HarnessStudy/fx-assets` 查看 CodeManu 候选，落雷/冰印、飞剑拖尾、闪避残影和真实命中 Capture 未写。`Game.cs` 的 arts/effects 仍只有白名单，没有对应实际 Capture。
- **最终验证（22:54）**：[构建日志](<C:/Users/a/Desktop/Game/builds/unity.log>) 均无错误，成功后独立版 M0、M1 及 M3/M4/M5 M6 联动回归通过；[试玩日志](<C:/Users/a/Desktop/Game/builds/player-ui.log>) 的 `UI menu regression PASS` 与 `Player PASS`。构建后检查新截图，暂停逻辑/焦点组合有代码回归但未人工完整按完；未测 1080p 压力、未重新人工试玩全部 12 局，更未重烘地图、浓缩数值或扩玩法。现包可作继续开发的基线，不标成最终 UI 或主角下线版。
- 实际使用的候选图集同名成品与制作脚本留在 HarnessStudy；游戏内只有资源 [标题](<C:/Users/a/Desktop/Game/Shoushan/Assets/Resources/TitleQwen.jpg>) 和 [UI 图集](<C:/Users/a/Desktop/Game/Shoushan/Assets/Resources/UiPack.png>)。原作者、许可、改动和许可原文见 `analysis/ArtInbox/README.md`。已关闭本次自动试玩进程，编辑器空闲。

### 历史任务顺序（已被上方更新替代）

1. **先交付标题画面与菜单流程。** 在 Menus.cs 接入已生成的 Title-Qwen.png，放在独立 Resources 路径，保留现有云海兜底。不要覆盖 Court/Clouds.png。标题和按钮留左侧，右侧剑仙、山门和银杏要露出。优化选中、悬停、取消反馈。验证鼠标、方向键、空格、5、Esc、R、F1、失焦暂停、继续、重开与返回确认。检查确认框下层不会误触。暂停期间计时、攻击、倒计时都应停止。切出窗口时若已开面板，恢复后不能越过暂停或让角色误动。先完成一轮构建和看图再往下。
2. **整理 HUD 和面板。** 以 Craftpix 的面板、按钮、血条或槽位为底子，做墨青、旧金、玉白的像素风。先统一 Frame、Plate、选中态与字号，再覆盖参悟、装备、行囊、结算。保留战场净空、当前波次和回防预警。看 Game.cs、Status.cs、Journal.cs、Workshop.cs。当前提示逻辑分散，新旧 notice 分支有重复，合并时保留换档、淬锋、试炼、灵石不足等信息。优先用 Glionox 图标替换临时图形，图标样式统一。
3. **主角小样再整套。** 用 Sscary 男版免费包做白衣青剑、墨发高马尾、玉色飘带。先验证正面、侧面、背面同一人的辨识度，再补八方向。原包 Idle/Walk/Dash 总图 384×384，六行，每行八帧，实际单格 48×64。先核对方向，左右纯侧面和施法需补。保留脚底锚点、移动优先、静止施法朝向、世界空间投影。检查 Actors.cs 的图集索引、Draw 缩放和 ExportDirections 尺寸，别直接替换旧 23×24 帧。不得破坏现有怪物动画。小样不稳就保留现有游戏帧并交还小样。
4. **特效先做落雷和冰印。** 从 CodeManu 选命中和冰霜序列，检查帧距、透明边和播放速度，再补飞剑拖尾、闪避残影。只改表现，不改命中判定、时长或试验断言。危险圈优先可见。Game.cs 的 arts/effects 目前只有截图白名单，尚无对应 Capture 调用，请增加真实命中帧抓图。工作时间有限时按上述顺序交还，不必硬塞低质量成品。

### 当前状态与素材（下方为接手时记录）

菜单、Esc 暂停、手动确认、失焦暂停、四角 HUD 及部分鼠标操作已有首版。Menus.cs、Status.cs、Game.cs、Journal.cs、Actors.cs 已改。Codex 已构建，M0–M6 相关回归与 Player PASS，检查了五张首版图。未真人验证完整输入与焦点组合、未测 1080p 压力。主角与特效仍旧版。新图和四包尚未导入 Unity，见 analysis/ArtInbox/README.md。用户希望参考成熟资源，再由 Pacific AI 小步迭代，参考生成不等于训练。不要重复生成现有标题图。原包仅本地工作用，不放进游戏包或对外分发，不向外部服务发送受限原包或任何凭证。

已清理旧散图与过程日志，保留 BeforeHarness、HarnessStudy、CodexBefore。新截图固定覆盖 builds/Preview/。不要在根目录另堆临时文件。交还时在此记录改动、截图、验收与未解决问题，Codex 会复核。旧 DeepSeek-task.txt 是早期词条任务，忽略。

### 已有玩法索引

空格长局，数字 5 快速守阵。T 洞府，Q/E 换档，G 试炼，B 淬锋，Tab 守山图，F2 看景，长局 I 炼器阁、J 绝学、H 支线、7/8/9 灵晶档。详情按需看 ROADMAP.md、analysis/M3练功房.md、M4长局.md、M5-M6.md。保留所有回归。

### M2 记录

美术复查时可看 builds/BeforeHarness/sword.png、pass.png、check.png（本次接手前实机，请保留），再读 analysis/HD2D场景对照.md。按需查看 concept/sect.png 和根目录 98 页 SE 演讲 PDF 的 17、29–37、46、52–63 页。不要把参考原作素材搬入游戏。节约上下文，不遍历 .tools、Library 或整个仓库。

### 已完成和未验证（M2 历史留档）

- Unity 6000.0.23f1 + URP 17.0.3。主场景 Shoushan/Assets/Gate.unity。南北跟随镜头，北守阵、南单路五列来袭、东侧六洞府仅开松隐洞。三维山门、石路、阵台、洞府，树是切色平面立片。F1 帮助、F2 看景与左右旋转、Tab 地图、T 往返、Q 换档。
- 最新改动覆盖 ROADMAP.md 和对照笔记中较早的描述。Game.cs 驱动渲染及输入，Actors.cs + Resources/Actors.shader 把 InkSprites.cs 像素帧批量画到世界空间，有脚下接触影和斜投影，主角最后绘制。UI、血条、技能特效仍由 OnGUI 绘制。F2 看景隐藏角色。
- Codex 复核 DS 后重烘。横跨全屏的条带来自 Editor/CourtBuilder.cs 的 Rail 把相邻柱子坐标差当作绝对位置。现仅连接相邻柱一次，并检查跨度。Court.shader 改用生成器写入的顶点色 Alpha 区分地面、岩面、瓦片、瀑布、云海。两地石坪均为 h=0。旧的相机归因不成立。不要只还原单个场景文件，网格和着色器要配套。
- 南路西松东崖，西松投影是地面材质采样树图，非实时阴影。Foliage.shader 收紧树叶像素，Lens.shader 保护主角清晰区。Actors.cs 沿固定视线前移单位立片，阴影仍贴地，若更改战斗视角需同步调整。Game.cs 的 -verify 新增 altar、pine、edge 三个机位。
- Windows 1280×720 重烘构建成功，M1 12/12、独立版 M0 和 Player PASS。已看阵眼、洞府边缘、南路、山门战斗、洞府和斜视截图。日志有 Direct3D 垂直同步计时回退提示。未做性能压测、完整手玩和首领红圈画面复核。当前场景沿用。
- DS 原交接、修改前 Assets 压缩包及问题截图保存在 builds/CodexBefore/。保留 builds/BeforeHarness/ 和 builds/HarnessStudy/。场景相机应独立于银杏峰，重烘前确认无未保存改动。

### Windows 验证与交还

- 工程根目录用 PowerShell。确认 Unity 编辑器和试玩程序未占用工程，不强关用户进程。日常可运行 tools/build-unity.cmd（成功自动启动）。改 Editor/CourtBuilder.cs 必须重新烘焙，菜单 Shoushan/Rebuild courtyard 会重建银杏峰节点，不要只手改生成物。以下为不自动开试玩窗口的完整构建与截图方式。只改着色器或运行时代码时可省略 -bakeCourt。
```powershell
& .\.tools\Unity6\Editor\Unity.exe -batchmode -quit -projectPath "$PWD\Shoushan" -executeMethod Build.Windows -logFile "$PWD\builds\unity.log" | Out-Null
Select-String -Path builds/unity.log -Pattern 'error CS|Shader error|Exception:|M0 PASS|M1 PASS|M3 .*PASS|M4 .*PASS|M5 M6 PASS|Build Successful'
# 确认本次构建成功后再跑
& .\builds\Unity\Shoushan.exe -verify -screen-width 1280 -screen-height 720 -logFile "$PWD\builds\player-ui.log" | Out-Null
Select-String -Path builds/player-ui.log -Pattern 'Exception|Error|Missing sword|Player PASS'
```
- 检查 builds/Preview/ 最新截图，只有需要全量抓图时才加 -captureAll。确认新图时间和内容。12 局验收为三种构筑各 3 局主动迎击获胜、3 局贪刷失守。不要把旧包截图当作新结果。交还时在本节下简记改动文件、实际验证结果、未解决问题，方便 Codex 复核。不要附密钥、账户信息或完整日志。

## 引擎已定

用户已确认 Unity 6 URP，唯一开发工程为 Shoushan/。Windows x64、RTX 4070 Ti、i5-13600KF。Godot M0 已在 Windows 通过构建与模拟输入验收，mvp/、tools/check-windows.cmd、builds/Shoushan.exe 仅为历史留档，不再维护。Unity 进度见 ROADMAP.md。用户确认 HD-2D 方向，以《八方旅人》《逸剑风云决》的像素角色与立体环境质感作风格参考，保留原创设计。现已补入疾星斩月.w3x，仅读取作参考，不打入客户端。

## 已定方向

东方修仙、HD-2D 像素角色与立体山水、俯视半自动割草，无选英雄，局内随机成长。concept/sect.png 是用户已确认的美术基准图，非实机。保留银杏山门、南侧单路来敌、暖金阵眼、白衣青剑、紫色妖群和开阔战场。参考《疾星斩月》2.79 的练功房、经济和回防节奏。analysis/ 有静态分析与技能素材，按需读。原图有选英雄，升级三选一是本项目新增。完整系统选 C+D，随机 1–4 条有品质的战斗词条，灵石锁定、洗练。旧参悟 HTML 仅为早期试抽。

## M1 默认方案（可调，不必再做长策划）

五分钟单人守阵。出生有飞剑，按 T 往返修炼洞府。两档怪共用一间，每 2.1 秒检查，余怪不超过 5 则补 15，换档清场。大怪经验为小怪 5 倍，以 10.5 秒清一批为换档分界。先试普通怪生命的 8 倍。第 75、155、235 秒从南侧单一出兵区进攻，提前 12 秒预警。第 260 秒首领登场，300 秒前击杀且阵眼存活获胜。选牌时全局暂停。升级从飞剑、落雷、冰印三招选一，附带单条随机效果，六种候选为溅射、回春、破甲、连击、暴击、聚灵。衍生攻击不再触发额外攻击。先验证两种构筑可赢、贪刷会输，再扩词条。当前推进 M2 美术，联机暂缓。

Pacific AI 的 Qwen Image 2.1 已离线生成 Slate、Ginkgo、Pine、Clouds 四张游戏素材，提示词在 tools/court_art.py。工程内已有成图，无需重复调用。简单重复任务可交给其他模型，基础命名、短文案优先交给 DeepSeek，Codex 复核集成。先参考 Pacific-AI.md，Windows 已验证同进程加载方式，无需再向用户索要密钥。六个洞府名已复核并接入地图。通过 Pacific AI 的 DeepSeek Flash V4.1 生成六条词条用 python tools/traits.py，需 Python 3 和本机 PACIFIC_AI_KEY 或交互输入。洞府命名可运行 python tools/gate_names.py，支持单次隐藏输入。仅提交独立任务文本，人工复核结果。密钥不得写入项目、客户端或接续包。

已用 Pacific AI 试跑成功，traits-draft.json 六条规则已核，可直接用于 M1，游戏无需在线请求。




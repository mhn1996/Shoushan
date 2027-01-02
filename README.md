# 守山

Unity 6 URP 东方修仙守阵游戏。用 Unity 6000.0.23f1 打开 `Shoushan/`，主场景为 `Assets/Gate.unity`。运行时不需要在线模型。接手先看 [AGENTS.md](AGENTS.md)，再按任务选择下面的资料。

## 目录导航

| 目录 | 内容 |
| --- | --- |
| [Shoushan](Shoushan/) | 唯一 Unity 工程，入口为 Assets/Gate.unity |
| [references](references/) | 地图、技术演讲、原画、造型试镜、实机对照、素材许可 |
| [docs](docs/) | 路线图、玩法、[镜头规范](docs/镜头规范.md)、主角动画和后续验收 |
| [tools](tools/) | 构建与内容辅助脚本 |
| `builds/Unity/` | 本机构建，启动 Shoushan.exe。重建用 `tools/build-unity.cmd` |
| `.local/` | 本机服务说明和历史归档，不同步到 Git |

## 第四阶段主角动画

当前使用 **C 版白衣剑修**，四向动画、八向移动。见[四向动作与试玩](art/hero-v2/c/README.md)。下表保留早期造型与实机对照。

| [修长版试镜](references/ForgeStudy/long.png) | [造型母图](references/ForgeStudy/Masters.png) | [早期战斗](references/实机基线/sword.png) |
|---|---|---|
| ![修长](references/ForgeStudy/long.png) | ![母图](references/ForgeStudy/Masters.png) | ![实机](references/实机基线/sword.png) |

[三向造型验收记录](docs/角色样稿验收.md) · [透明参考](references/ForgeStudy/heroes/raw-sheet-clean.png) · [动画与锚点细则](docs/主角动画规范.md) · [美术来源与许可](references/ArtInbox/README.md)

## 项目资料

- [路线图](docs/ROADMAP.md)、[场景概念图](references/concept/sect.png)、[银杏峰试镜](references/HD2D/银杏峰试镜.md)、[HD-2D 场景对照](references/HD2D/HD2D场景对照.md)。[机位对比](references/ForgeStudy/) 有 30°、34°、36°、45° 四档。[实机基线](references/实机基线/) 是本次交接的固定快照，后续测试生成到本机 builds/Preview。
- [地图机制分析](references/地图/疾星斩月2.79.md)、[单位与波次](references/地图/单位与波次.csv)、[练功房](references/地图/练功房.csv)、[转生](references/地图/转生.csv)、[功法数据与早期参悟原型](references/地图/功法/)。原始参考数据与现行游戏数值有差异，以可玩版代码为准。
- [M3](docs/玩法/M3练功房.md)、[M4](docs/玩法/M4长局.md)、[M5–M6](docs/玩法/M5-M6.md)、[第五、六阶段预案](docs/特效与试玩.md)。
- 参考视频 [HD-2D 参考一](https://www.bilibili.com/video/BV1NSSbzKEfj/) 和 [参考二](https://www.bilibili.com/video/BV1CQV1zHEqK/)。受限原素材包和带账户信息的服务文档仅留本机。

## 核心参考原件

两份原件通过 Git LFS 保存在 references/，仅供项目内部研究，不打入客户端。克隆后若只看到文本指针，安装 Git LFS 并在仓库根目录运行 `git lfs pull`。

- [疾星斩月原始地图](references/地图/疾星斩月.w3x) 用于对照地图布局、练功房与回防节奏。
- [SE《八方旅人》开发演讲 PDF](references/HD2D/The%20Fusion%20of%20Nostalgia%20and%20Novelty%20in%20the%20Development%20of%20Octopath%20Traveler.pdf) 用于研究 HD-2D 镜头、像素角色与立体场景。优先看第 17、29–37、46、52–63 页。

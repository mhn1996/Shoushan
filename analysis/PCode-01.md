# 试单 01 · 离线检查八方向精灵帧

请在当前 Game 项目的 sprite-check/ 子目录独立实现一个命令行检查器。只在这个目录工作。无需 Unity、真实游戏源码、原画或账号。不要调用付费服务、其他模型或部署服务。交付实际文件，运行测试并报告结果。无法执行就写明未运行。

1. 使用 Python 3 标准库与 Pillow。提交 check.py、test_check.py、README.md 和示例 JSON。输入为一张透明 PNG 和一个 UTF-8 JSON。执行 python check.py atlas.png frames.json --out report.json。禁止覆盖输入文件。
2. 自行生成最小测试图。JSON 顶层包含 actions（动作名到帧数的映射）、directions（方向列表）和 frames（帧对象数组）。每帧包含 action、direction、index、rect、pivot、duration_ticks。帧号从 0 起，rect 为图集左上原点的 [x,y,w,h]，pivot 为格内左上原点的 [x,y]，单位像素。时长为正整数，逻辑每秒 30 tick。尺寸与帧数可配置。
3. 测试完整规格为 E、SE、S、SW、W、NW、N、NE 八向，idle 4、walk 8、cast 4、dash 4，共 160 个帧位。允许只声明一个方向的样稿。按声明检查缺帧、重复键、未声明动作或方向、越界、非法尺寸或时长、脚点出格、全透明。相邻可见像素完全相同、非透明像素碰边、同组脚点偏移超过 1 像素列为警告。透明像素的 RGB 差异不算动作变化。
4. JSON 报告列出预期数、有效唯一帧位数、错误和警告，每一项给出可定位的帧键和原因。退出码 0 代表无错误，1 代表校验失败，2 代表调用或输入读取失败。禁止自动修图或补帧。
5. 用 unittest 和临时文件覆盖完整规格、单方向、打乱帧序、多个错误同时出现、纯警告、不合法 JSON 和输入保持不变。给出测试命令、实际通过数、失败示例及已知限制。自测不依赖网络。交付后停止。

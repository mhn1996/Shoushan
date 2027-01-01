# 守山 M6.5 · 给 DSH 的本地执行任务

你是这次的本地实施者。用户已经选择美术方向，由用户本人启动 DSH，完成后交 Codex 复核。使用中文简洁汇报。现在直接检查工作区并分步落地，不要仅复述计划。按下面的顺序读，不需要通读整个仓库。

## 执行次序

1. 先看 AGENTS.md 顶部的最新交接。确认工作目录和本机进程。查 builds/DSH34/交还.md 是否已有真实进度。若已有工作，核对文件和日志后从未通过的步骤继续，不覆盖旧基线。
2. 读 [第三阶段任务](DSH-03-透视与景深.md)。先做 01–03，旧镜头验证通过才切 34°。完成 04–06 后跑本页标准验证，保存画面和可恢复的源文件。镜头发生错位时先独立修到可玩。切勿同时换角色图集。
3. 读 [第四阶段任务](DSH-04-主角完整动画.md)。由单方向到八方向，先验证再替换。用户本次交接覆盖这两个阶段。若时间用完，优先交一个真实可玩、无回归的版本，写清停在哪一小步。
4. [第五、六阶段预案](DSH-56-后续验收.md) 仅供留接口与检查依赖。等用户安排和 Codex 复核后启动。不要顺手扩内容、M7、联网、改战斗数值或重写第二阶段 UI。
5. 本轮仅在用户本机工作。不要另起代理或从本任务自动调用 Pacific AI、DeepSeek、付费生图服务。不要上传资源、项目或凭证。不要求用户提供密钥。旧 DeepSeek-task.txt 为早期词条任务，忽略。不要安装新的引擎或引入 Git/CI。

## 每个小步的工作节奏

- 做之前写一句具体目标，列出本步要动的文件和判断正确的证据。先在旧文件里找到调用者再改，易混逻辑先做最小验证。
- 做完先看编译和日志，再核实截图时间，打开图目检。失败时记录现象、复现条件、原因和修复，能自行修就修完重跑。不要靠删除断言、屏蔽异常、减少样本、改数值或换回旧图取得通过。
- 源码归 Shoushan/，用户资料、参考包和分析留在原位。不要在根目录放临时文件。新证据放 builds/DSH34/03 或 04 下，按 720、1080 分开。保留原有 builds/Preview/ 作为最新截图入口。
- 可增加只在 -verify 或专用检查参数下工作的验图逻辑，不给正常开局塞调试菜单，不在正式客户端留下自动作弊、联网、任意外部文件加载。新增验图要有真实 Capture 调用和状态断言。统计验证应有失败条件和可定位的信息。
- 优先保证可恢复性。改前备份当前涉及文件，记录新增文件及 meta；恢复时只恢复本轮自己修改、且中途未被用户更改的内容。原项目无版本控制假设。不要用全目录覆盖、递归删除或强杀进程。

## Windows 构建与验证

在项目根目录 PowerShell 执行。先确认项目空闲。不要用会自动拉起试玩的快捷命令。下面的命令是操作说明，执行者需读日志、检查超时与真实退出。如果进程一直不退出，先看本次日志有无异常，仅处理自己启动的验图进程。若 Unity 正被用户占用，记录等待条件，先做其他工作。

~~~powershell
Set-Location -LiteralPath 'C:\Users\a\Desktop\Game'
$stage = '03' # 第四阶段改成 04
$root = Join-Path $PWD "builds\DSH34\$stage"
New-Item -ItemType Directory -Path $root -Force | Out-Null
if (Get-Process Unity,Shoushan -ErrorAction SilentlyContinue) { throw '先核实占用，不强关进程' }
if (!(Test-Path .\Shoushan\Assets\Court\Retreat.asset)) { throw '缺少既有烘焙资产，停止构建' }
$log = Join-Path $root 'unity.log'
$start = Get-Date
& .\.tools\Unity6\Editor\Unity.exe -batchmode -quit -projectPath "$PWD\Shoushan" -executeMethod Build.Windows -logFile $log | Out-Null
if ($LASTEXITCODE -ne 0 -or !(Test-Path $log) -or (Get-Item $log).LastWriteTime -lt $start) { throw '本次构建没有正常结束' }
Select-String -Path $log -Pattern 'error CS|Shader error|Exception:|PASS|Build Successful'
foreach ($tag in 'Unity M0 PASS','Unity M1 PASS','M3 economy and traits PASS','M3 mixed PASS','M3 trials PASS','M4 PASS','M4 secrets PASS','M5 M6 PASS','Build Successful') {
    if (!(Select-String -Path $log -SimpleMatch $tag -Quiet)) { throw "缺少 $tag" }
}
if (Select-String -Path $log -Pattern 'error CS|Shader error|Exception:' -Quiet) { throw '构建有错误，先查日志' }
foreach ($h in 720,1080) {
    $w = if ($h -eq 720) {1280} else {1920}
    $out = Join-Path $root "$h"
    New-Item -ItemType Directory -Path $out -Force | Out-Null
    $player = Join-Path $out 'player.log'
    $start = Get-Date
    & .\builds\Unity\Shoushan.exe -verify -captureAll -screen-width $w -screen-height $h -logFile $player | Out-Null
    if ($LASTEXITCODE -ne 0 -or !(Test-Path $player) -or (Get-Item $player).LastWriteTime -lt $start) { throw "验图进程异常 $h" }
    Select-String -Path $player -Pattern 'Exception|Error|Missing|failed|PASS'
    foreach ($tag in 'UI menu regression PASS','Player PASS') {
        if (!(Select-String -Path $player -SimpleMatch $tag -Quiet)) { throw "缺少 $tag" }
    }
    if (Select-String -Path $player -Pattern 'Exception|Shader error|Missing sword|capture failed|start failed|resume failed|cancel failed' -Quiet) { throw '检查播放器错误' }
    $fresh = Get-ChildItem -LiteralPath .\builds\Preview -Filter '*.png' | Where-Object { $_.LastWriteTime -ge $start }
    foreach ($name in 'modes','pause','directions','sword','check','altar','pine','edge','pass','effects','arts','dash','slam','secret','rage','side','cards','journal','workshop','ridge','results') {
        if ($fresh.BaseName -notcontains $name) { throw "没有本次 $name 截图" }
    }
    $fresh | Copy-Item -Destination $out -Force
}
~~~

注意复测同一分辨率时旧证据目录里可能留有其他截图，按本次时间和清单认定。directions 是帧表，不能用屏幕分辨率要求它。核对实际场景截图宽高，打开源图看细节。检查无致命异常、无 Missing、无粉色材质和屏幕条带。自动回归通过不等于完整键鼠试玩，也不等于性能通过。

## 交给 Codex 的格式

复制下列结构到 builds/DSH34/交还.md，每结束一步更新一次。AGENTS.md 顶部仅追加最新进展、关键截图路径和未解决问题；保留原用户选择与历史。不要贴全部日志或任何凭证。

~~~text
最后更新 / 执行者 / 工作目录
当前状态：03-01 到 03-06、04-01 到 04-06 逐项填 已通过 / 部分完成 / 阻塞 / 未做
运行包路径、构建时间、当前默认镜头、当前实际启用的角色资源、是否有回退
本次改动：文件 → 作用 → 如何关闭或恢复；新增资源来源、许可、是否进入包
投影测量：分辨率、场景、点、脚底误差、地面往返误差、最差样本路径
镜头：俯角、垂直 FOV、距离、跟随范围、洞府策略、景深来源、已知遮挡
人物：方向顺序、各动作帧数与时长、锚点、镜像处理、明确缺帧、旧怪物验证
本次验证：命令、退出结果、实际 PASS 行摘要、失败与修复、日志相对路径
已目检：每张关键图的相对路径、所见结论；列明未看的图
手玩 / 性能：哪些是真实操作，哪些是自动模拟，未做哪些
未解决：复现步骤、预期、实际、影响、下一个应改的位置
下一步：具体到任务书编号和涉及文件
~~~

## Codex 回来后独立复核

先读交还记录，再核对源文件、备份和最新构建时间。检查是否改变判定或弱化测试，重点复查 Game.Update/LateUpdate、DrawDefense、Journal、Actors、Lens 与素材来源。独立重建、复跑两档分辨率，把复核图放单独目录，对照同地点同 tick。实测洞府四角、主动回防、F2、失焦、暂停、换图、红圈、切换动作和回退。按“阻断试玩 / 明显视觉问题 / 可优化”给出证据和结论。未跑的项目不得写成通过。

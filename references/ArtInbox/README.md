# 守山美术资源使用记录

## 当前版本

- 标题沿用原 Pacific AI Qwen 的 Title-Qwen.png 对应 TitleQwen.jpg。保留原图比例。
- Skills-Qwen.png 与 Gear-Qwen.png 由 Pacific AI Qwen 按原创文字描述生成。游戏使用 Resources/SkillsQwen.png 与 GearQwen.png，分别按一行三列和三行四列采样。未上传第三方资源包。
- Hero-Qwen.png 是本轮文字生成的三视图，仅作内部设计参考。实机使用 C 版 HeroC.bytes，SwordImmortal.cs 保留作回退。
- DS 旧 UiPack.png 及其 meta 已移出 Resources，留在 .local/history/builds/HarnessStudy/pre-ui-repair。以下候选包本轮均未接入。

## 第五阶段 · 像素特效

[PVFX Foundry](https://nerijs.itch.io/pvfx-foundry) 由 nerijs / Studio Deimos 发布，作者标注 CC0 1.0。使用本机 references/ForgeStudy/PVFX/ 中 lightning-strike.lit.webp 与 ice-shard-impact.lit.webp 的透明帧。使用 tools/import-vfx.py 解码为原始 RGBA，按帧、自上而下排列，分别保存在 Resources/StormStrike.bytes（96×128，18 帧）和 FrostBurst.bytes（70×66，14 帧）。Unity 端由 CombatEffects.cs 调整时序和显示尺寸。项目不分发第三方编辑器、导入器或配方脚本。源预览仅本机留存，仓库中已含运行所需数据，构建无需再次导入。

## 早期候选包与许可

- Title-Qwen.png 是本轮由 Pacific AI Qwen 参考项目既有云海图生成的原创标题候选。保留左侧留白。不是 itch.io 图包中的图片。
- Sscary-Male-Free.zip 来自 [The Adventurer Male](https://sscary.itch.io/the-adventurer-male)。免费版可商用和修改，不得转售或分发源素材。女版仅参考 https://sscary.itch.io/the-adventurer-female 。
- Craftpix-UI.zip 来自 [Free Basic Pixel UI](https://free-game-assets.itch.io/free-basic-pixel-art-ui-for-rpg)。按 [免费资源许可第 2 节](https://craftpix.net/file-licenses/) 可随游戏使用、修改，不能让人单独获取源素材。只选 PNG，别导入整个压缩包。
- Glionox-Items16.zip 来自 [Items16](https://glionox.itch.io/items16)，可商用和修改，禁止转售、再分发素材包。
- CodeManu-Effects.zip 来自 [Free Pixel Effects Pack](https://codemanu.itch.io/pixelart-effect-pack)，正文写公有领域但页面许可字段为 CC BY 4.0。实际使用时按 CC BY 4.0 标注 CodeManu、Davit Masia、链接、许可及改动。
- 其他仅参考，未购买。Zerie 第一包免费 Soldier 与 Orc，https://zerie.itch.io/tiny-rpg-character-asset-pack 。Raven https://clockworkraven.itch.io/raven-fantasy-icons 需区分个人和商用。https://bdragon1727.itch.io/750-effect-and-fx-pixel-all 免费版商用要求捐赠。

集成后单列实际用到的文件、作者、来源、许可、改动和署名。不要把候选清单当作已接入清单。
## M6.5 首期
Resources/InkPaper.png、ArtCards.png、SwordsmanStudy.png 分别来自 references/ForgeStudy 的 Ink.png、Triptych.png、heroes/raw-sheet-clean.png。原图由 Pacific AI Qwen 生成，人物经 Sprite Forge 去底。运行时截取白衣头像及三张菱形技能图标。没有使用参考游戏贴图。

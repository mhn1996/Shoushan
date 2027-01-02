# 守山 · 白衣剑修三向立姿

第四阶段已选定 [C 版](c/README.md)。以下为早期 A 版存档。由 Codex 直接制作，未使用 Pacific Code 旧帧。尚未接入 Unity。

![母图与三向立姿及场景合成](review.png)

## 来源与显示

- 造型参照 [Masters 左一](../../references/ForgeStudy/Masters.png)，比例参照 [long 左一](../../references/ForgeStudy/long.png)。[source.png](source.png) 是内置 image_gen 生成的三向源图，art_source 为 host_image。
- [正面](front.png)、[朝右](right.png)、[背面](back.png) 共用 112×112 RGBA 画布。源图每列 512 像素，从 y=106 起分别取 766、766、762 像素高，水平中心在各列 x=267、252、258。等比降采样、收透明边并增强局部对比。左手持剑，正面观察时剑在画面右侧。阴影不入帧。
- 以左上为原点，三向可见行均为 8 至 103，脚底线在 y=104，锚点为 (56,104)。Unity 左下原点归一化 pivot 为 (0.5, 0.071429)。透明度仅 0 和 255。建议 Point 采样、关闭 mipmap。
- 上排为原案和三个 3 倍放大立姿。下排以 [34° 试镜](../../references/ForgeStudy/court34.jpg) 为底，按 1600×900 场景截取局部，人物显示约 102 像素高，脚点落在原画面高度约 58.3% 处。接触影仅供合成示意。

## 当时的检查范围

重点看面部、长袍垂感、持剑侧和脚尖露出量。三向已核对边距、脚线及缩小读形。未做斜向、动作帧、实机投影和步态测试。通过后再按[主角动画规范](../../docs/主角动画规范.md)扩展。

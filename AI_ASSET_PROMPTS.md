# AI 图片资源说明

本原型中的兵种、将领头像、地图地表质感和钢铁 UI 底纹使用内置 GPT Image / imagegen 生成。兵种图片经过洋红色抠图处理。

所有图片共用以下限制：

- 适合 Unity 2D 战棋地图。
- 中性历史题材，不包含旗帜、文字、政治标志、极端主义符号或水印。
- 需要透明背景的兵种图片使用纯色 `#ff00ff` 背景生成，再转换为透明 PNG。

## 德军兵种提示词

- 步兵：1939 年代步兵小队，顶视角，手绘 2D 钢铁战棋图标，中性冷灰色军装。
- 坦克：1939 年代中型坦克，顶视角，炮塔和履带清晰，冷灰钢铁色。
- 炮兵：1939 年代野战炮，顶视角，炮轮和长炮管清晰，冷灰钢铁色。
- 摩托化步兵：1939 年代帆布篷军用运输卡车，顶视角，冷灰钢铁色。
- 侦察车：1939 年代轻型装甲侦察车，顶视角，冷灰钢铁色。
- 反坦克炮：1939 年代紧凑型反坦克炮，顶视角，冷灰钢铁色。
- 骑兵：1939 年代骑兵小队，顶视角，中性冷灰军装。

## 波兰军兵种提示词

以下 7 张图片分别对应步兵、坦克、炮兵、摩托化步兵、侦察车、反坦克炮和骑兵：

```text
1939 年波兰军队单位，顶视角，精致手绘 2D 二战钢铁战棋棋子，橄榄绿、卡其色与棕色配色，加入克制的白色和暗红色识别线，但不要绘制旗帜或标志。主体完整、轮廓清晰，适合 Unity 六边形地图。纯色 #ff00ff 抠图背景，无阴影、无文字、无水印、无政治标志、无极端主义符号。
```

## V7 连续历史地图提示词

```text
Create a detailed continuous top-down illustrated strategy game battlefield map of Poland in 1939 for a neutral historical war game prototype. Show the outline of interwar Poland, Baltic coast, Danzig/Gdansk area, western corridor, East Prussia direction, Silesia and Carpathian south, Vistula river, Bug river, Narew river, Bzura river, major roads and rail-like routes, forests, hills, plains, and city markers. No flags, no swastikas, no political symbols, no portraits, no propaganda, no readable text required, no watermark. Style: painterly 2D steel strategy map, muted greens, browns, grey-blue rivers, parchment texture with dark metal tactical overlay, clean readable geography, single seamless image, 2048 by 1068 composition.
```

六边形地形规则保持独立，不再使用地形图片拼接。逻辑格仍由 `GridManager` 控制。

## V7 历史将领头像提示词

```text
Neutral historical 2D game commander portrait inspired by the named 1939 campaign commander, waist-up military officer portrait, plain period uniform without political insignia, no swastika, no SS symbols, no flags, no political emblems, no text, no watermark. Style: painterly 2D strategy game portrait, World War II steel command UI style, realistic but not photographic, dark metal command map background, square composition, suitable for a Unity commander card.
```

本版本生成海因茨·古德里安、格尔德·冯·伦德施泰特、费多尔·冯·博克和塔德乌什·库特热巴四张中性历史将领头像。

## 钢铁 UI 底纹提示词

```text
正面平视的方形枪灰色钢铁面板纹理，用于克制的二战时代策略游戏界面。精致手绘游戏 UI 资产，真实拉丝钢材、轻微磨损、角落少量铆钉、细小暗黄铜边线。冷灰工业质感，适合承载中文 UI 文字。不要文字、旗帜、标志、徽章、政治符号、极端主义符号、武器、地图、水印、透视畸变、强烈高光或科幻霓虹。
```

# 美术资源替换指南

Unity 2022.3.62f3 的 Project 窗口打开 **Assets → Art**。第一章鼠王的文件为 [Cellar.png](../Assets/Art/Bosses/Cellar.png)，紫晶蛛后为 [Grotto.png](../Assets/Art/Bosses/Grotto.png)。展开图集即可查看按动作命名的子精灵。

## 替换一张图

1. 保留原文件名、画布、透明通道和分格，直接覆盖 PNG。保留旁边的 .meta 文件，Unity 通过其中的 GUID 保持引用。
2. 等待 Unity 重新导入，选择 **Ember Hollow → Check Art Library**。检查覆盖 128 张图、切片数、可读性、角色步频与一次可逆的 Boss 替换测试。
3. 选择 **Ember Hollow → Export Storybook**。打开 Logs/Room-PaintBoss.png 检查鼠王，Logs/Room-Party.png 检查头像。中文文字和菜单控件在实际运行时叠加。
4. 若需保留旧图，在 [ArtLibrary.asset](../Assets/Resources/ArtLibrary.asset) 对应槽位拖入新贴图。必须保持 Read/Write、RGBA32、无压缩、无 Mip Maps 与原图集布局。改动后退出再进入 Play 以刷新已缓存的背景和界面。

## 目录与图集

| Assets/Art 下的目录 | PNG 数 | 约定 |
| --- | ---: | --- |
| Characters | 6 | 每张 2640×660，20 列 5 行。每帧 132×132。每 4 列一组，依次为待机、行走、施放、行走施放、受击。行从上到下为下、右下、右、右上、上，左侧由镜像生成 |
| Characters/Portraits | 6 | 每张 270×270，选人和结算共用 |
| Enemies | 9 | 每张 4 列 2 行，正常与受击 |
| Bosses | 15 | 每张 816×816，4 列 4 行。每帧 204×204。按行依次为常态、半血、常态受击、半血受击 |
| Items/Relics、Items/Charms | 50 + 15 | 每件独立 120×120。物品名称、数值和出现权重仍由 GameContent 控制 |
| Environment/Regions | 9 | 每张 768×576，4 列 3 行。首行 4 种地砖，次行墙砖、石块、门拱、立柱，末行两种地面与两种悬挂装饰。请保留原始边距 |
| Environment | 6 | 罐、箱、灯与三种宝箱 |
| UI | 9 | 月夜背景、两种九宫格面板、灯、星、两种生命图标、钱币、震爆 |
| VFX | 3 | 敌弹、友弹和星光。友弹的纯白区域继承本次攻击颜色 |

[FrameTimings.asset](../Assets/Art/Animations/FrameTimings.asset) 控制待机、普通敌人、Boss 和六个角色的行走帧率。四帧按游戏时钟循环，帧率不改变攻击冷却。修改图集时按左上角为起点排列各帧。运行时按固定网格采样，单独修改 Sprite Editor 中的矩形或 Pivot 不会改变游戏里的落点。

地牢布局、受击判定、门锁状态、装备叠加、地面预警和光晕由代码控制。更换尾巴、腿和翅膀的长度不会扩大伤害范围。玩法说明见[守卫图鉴](bosses.md)。

# 技术架构

- `src/DesktopRogue/Program.cs`：WinForms 桌面入口、地图生成、绘制与回合逻辑。
- `src/DesktopRogue/DesktopRogue.csproj`：Windows 桌面项目配置。
- 地图以布尔网格表达地板，房间用走廊连通；敌人和道具以格子坐标存储。
- 游戏完全本地运行，没有后端和联网依赖；重开会重置本局，当前不保存进度。

当前采用 WinForms 是为了快速得到可运行的 Windows PC 原型。若后续目标包括跨平台桌面发行、手柄、复杂动画/音频，可迁移到 Godot；玩法和数据模型可沿用。

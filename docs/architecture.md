# 技术架构

- `src/DesktopRogue/Program.cs`：WinForms 桌面入口、地图生成、绘制与回合逻辑。
- `src/DesktopRogue/DesktopRogue.csproj`：Windows 桌面项目配置。
- DungeonRun.cs 维护七层配置、房间连通、敌人回合和 Boss 状态。
- 每层由双向门道组成的树连接。房间使用固定大小的网格，敌人、药水和预警格以格子坐标存储。
- 美术图集位于 assets/art/，构建和发布会将运行时需要的图集复制到游戏旁。
- 游戏完全本地运行，没有后端和联网依赖；重开会重置本局，当前不保存进度。

当前采用 WinForms 是为了快速得到可运行的 Windows PC 原型。若后续目标包括跨平台桌面发行、手柄、复杂动画/音频，可迁移到 Godot；玩法和数据模型可沿用。

# 深窟回声（PC 单机 Roguelike 原型）

这是 Windows 桌面游戏原型，不是网页游戏。使用 C# WinForms 绘制网格地牢，所有地图和战斗都在本地运行，无需网络、账号或服务器。

## 玩法

用方向键或 WASD 移动，朝敌人移动会攻击，空格原地等待。每一局共七层，从入口经过随机相连的房间，补充蓝药，寻找本层 Boss。进入 Boss 房会封门，观察地砖预警并躲避。击败守关者后，金色楼梯才会开启。走过第七层的出口即告通关。按 R 重新开始。

七层区域、守关者和攻击预警见[七层探索与守关设计](docs/narrative/04-seven-floor-campaign.md)。

## 启动

需要 Windows 和 .NET 8 SDK。可以在 Visual Studio 中打开 `DesktopRogue.sln`，或在项目根目录运行：

```powershell
dotnet run --project src/DesktopRogue/DesktopRogue.csproj
```

发布独立 Windows 程序：

```powershell
dotnet publish src/DesktopRogue/DesktopRogue.csproj -c Release -r win-x64 --self-contained true
```

发布目录位于 `src/DesktopRogue/bin/Release/net8.0-windows/win-x64/publish/`。

Windows 单机游戏代码位于 `src/DesktopRogue/`。玩法、技术架构和开发路线见 [文档索引](docs/README.md)。

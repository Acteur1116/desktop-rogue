# 深窟回声（PC 单机 Roguelike 原型）

这是 Windows 桌面游戏原型，不是网页游戏。使用 C# WinForms 绘制网格地牢，所有地图和战斗都在本地运行，无需网络、账号或服务器。

## 玩法

使用方向键或 WASD 移动；撞上哥布林会将其击败，哥布林在玩家行动后靠近或攻击。拾取蓝色药水恢复生命，找到金色楼梯进入下一层。每层随机生成相连房间和走廊；升级层数会提高生命上限和攻击力。生命耗尽即结束，按 R 重新开始。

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

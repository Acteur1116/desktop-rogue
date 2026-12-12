# 《以撒的结合》开发文档与原创原型《烬灯秘窟》

[开发文档总览](docs/README.md) · [原作机制与路线](docs/isaac.md) · [原型玩法](docs/game-flow.md) · [代码结构](docs/architecture.md) · [验收清单](docs/testing.md)

这个仓库有两部分。文档以《以撒的结合：重生》及其扩展为研究对象，说明角色、房间、战斗、道具组合与跨局解锁如何共同影响决策。可执行项目《烬灯秘窟》（Ember Hollow）用原创角色、画面和规则验证其中的房间探索与射击循环。文档由本项目独立编写，未使用原作内部设计稿、代码或资源。

![烬灯秘窟起始房间，顶部显示生命和地图，底部显示操作](docs/images/start.png)

## 立即运行

Windows 单机，键盘操作，无需联网。任选一种构建方式。

**Windows 自带 .NET Framework 4.x 编译器**

在项目根目录打开 PowerShell，执行以下命令。也可双击 `build.cmd`，成功后打开 `bin\DesktopRogue.exe`。

```powershell
.\build.cmd
.\bin\DesktopRogue.exe
```

**.NET 8 SDK 或 Visual Studio**

打开 [DesktopRogue.sln](DesktopRogue.sln)，或在项目根目录运行以下命令。

```powershell
dotnet run --project src/DesktopRogue/DesktopRogue.csproj
```

## 玩完第一局

沿任一发光箭头出门，按住方向键射击，用 WASD 横向闪避。战斗室清空后门会打开。金门内可选一件免费遗物，绿门内靠近商品会自动扣款，红门通向首领。前两层击败首领后走进中央光环，第三层获胜即通关。路线允许绕过部分房间，提前挑战首领也意味着少拿一些补给。

| 按键 | 行为 |
| --- | --- |
| W A S D | 移动，可斜向 |
| ↑ ↓ ← → | 按住连射，两个相邻方向可斜射 |
| 空格 | 消耗一次震爆，清除敌弹、破坏周围岩石并伤害近敌 |
| Esc | 暂停或继续，切换到其他窗口时自动暂停 |
| R / F2 | 立即开始新地图 / 用当前种子从第一层重开 |

当前版本有三层、五种房间、三种常规敌人、逐层变化的守关战、六种遗物和本局小地图。关闭窗口会结束本局。存档、跨局解锁、音频和联机尚未实现。

## 开发验证

运行 `.\build.cmd test`。检查程序覆盖地图、战斗、交易、过层与结算，并把五种房间的预览图写入 `bin`。更多构建、测试与发布步骤见[测试与交付](docs/testing.md)。

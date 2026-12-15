# 05　工程架构与数据

[总览](README.md) · [下一章　表现规范](presentation.md) · [测试与交付](testing.md)

## 已实现的工程边界

运行环境固定为 **Unity 2022.3.62f3**，项目使用内置渲染管线、2D 正交摄像机和传统输入系统与 UGUI。根目录的 [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt) 记录编辑器版本与修订号。保留资源对应的 `.meta`，避免引用丢失。`Library`、`Temp`、`Logs`、`UserSettings` 与 `Builds` 不进入版本库。

| 文件 | 职责 | 优先验证 |
| --- | --- | --- |
| [Title.unity](../Assets/Scenes/Title.unity) | 构建入口，含正交相机、唯一监听器、EventSystem 和 TitleMenu | 鼠标点击、键盘导航、读档保护 |
| [TitleMenu.cs](../Assets/Scripts/TitleMenu.cs) | 运行时创建 UGUI、9 切片边框、档案与设置 | 只读、空档、改键冲突、关闭面板 |
| [SessionBridge.cs](../Assets/Scripts/SessionBridge.cs) | 复用当前档位，启动意图只消费一次 | 直开 Main 默认选人，继续时暂停 |
| [LoadingOverlay.cs](../Assets/Scripts/LoadingOverlay.cs) | 单次异步切场景，阻止重入，激活后淡出并销毁 | 两场景往返不残留监听器或过渡层 |
| [Main.unity](../Assets/Scenes/Main.unity) | 第二个构建场景，含 Main Camera 和 Ember Game | 脚本与相机引用 |
| [EmberGame.cs](../Assets/Scripts/EmberGame.cs) | 生命周期、输入、失焦暂停、纹理上传、相机适配与资源释放 | Play、暂停、切换窗口与重开 |
| [GameContent.cs](../Assets/Scripts/Core/GameContent.cs) | 启动时加载 ScriptableObject | 同一资源参与 Play 和构建检查 |
| [ContentEditor.cs](../Assets/Editor/ContentEditor.cs) | 八页配置、预览、校验及保存 | [配置指南](content-editor.md) |
| [CombatPools.cs](../Assets/Scripts/Core/CombatPools.cs) | 按局回收弹体、敌人和粒子 | 穿透去重、状态清理与池容量 |
| [Catalog.cs](../Assets/Scripts/Core/Catalog.cs) | 人物、法器、遗物、来源池、区域和路线索引 | 枚举与数组顺序、左右出口映射 |
| [Dungeon.cs](../Assets/Scripts/Core/Dungeon.cs) | 二维向量、房间模型、随机拓扑、内容分配 | 固定种子、反向门、特殊房 |
| [Game.cs](../Assets/Scripts/Core/Game.cs) | 固定步模拟、AI、伤害、物品、过层和结算 | 清房、交易、构筑和胜负 |
| [PixelCanvas.cs](../Assets/Scripts/Presentation/PixelCanvas.cs) | 分辨率、透明混合、地形缓存和视野裁剪 | 颜色、裁剪和上下方向 |
| [ArtLibrary.cs](../Assets/Scripts/Presentation/ArtLibrary.cs) | PNG 与播放速度配置 | 场景切换与资源替换 |
| [SpriteCanvas.cs](../Assets/Scripts/Presentation/SpriteCanvas.cs) | RGBA 帧采样、旋转、镜像与透明混合 | 四周裁剪与透明边缘 |
| [BeastPatterns.cs](../Assets/Scripts/Core/BeastPatterns.cs) | 地区守卫追踪、锁定和起手招式 | 攻击节奏与半血转阶段 |
| [EnemyPacks.cs](../Assets/Scripts/Core/EnemyPacks.cs) | 分房型计算人数，在房间独立随机序列中选取成员与空位 | 安全距离、敌群重放和旧续局 |
| [Arena.cs](../Assets/Scripts/Presentation/Arena.cs) | 按房间缓存墙、灯、地面与植被，绘制门 | 换房后不残留旧背景 |
| [Brush.cs](../Assets/Scripts/Presentation/Brush.cs) | 局部坐标、贝塞尔曲线、填充、描边与四向旋转 | 镜像、区域裁剪 |
| [Travellers.cs](../Assets/Scripts/Presentation/Travellers.cs) | 六名提灯人的造型与动作 | 八方向、四步态、受击状态 |
| [Bestiary.cs](../Assets/Scripts/Presentation/Bestiary.cs) | 普通敌人、巡守与守卫的绘制 | 轮廓、阶段切换与提示 |
| [Sprites.cs](../Assets/Scripts/Presentation/Sprites.cs) | 角色、敌人、物件轮廓与冲刺提示 | 朝向和预警 |
| [PixelScene.cs](../Assets/Scripts/Presentation/PixelScene.cs) | 合成场景、粒子、小地图、资源和头目血条 | 遮挡关系与暂停遮罩 |
| [GameLabels.cs](../Assets/Scripts/Presentation/GameLabels.cs) | IMGUI 绘制中文提示，按 Game 视口缩放 | 中文、对齐、可读性 |
| [Checkpoint.cs](../Assets/Scripts/Core/Checkpoint.cs) | 保存安全点，恢复路线与房间状态 | 购买、拾取、后续地图一致 |
| [Progress.cs](../Assets/Scripts/Core/Progress.cs) | 永久统计、解锁、设置、校验与文件替换 | 备份、只读保护和结算 |
| [SoundBank.cs](../Assets/Scripts/Presentation/SoundBank.cs) | 合成与播放音效 | 音量、静音、短时间去重 |
| [ProgressChecks.cs](../Assets/Editor/ProgressChecks.cs) | 隔离测试档与波形测试 | 续局、解锁与音效回归 |
| [ProjectTools.cs](../Assets/Editor/ProjectTools.cs) | 打开场景、检查引用、执行测试与构建 | 编辑器菜单与批处理 |
| [Checks.cs](../Assets/Editor/Checks.cs) | 规则回归和像素帧检查 | Console 返回 PASS |

`DesktopRogue` 为运行时程序集。`DesktopRogue.Editor` 仅在编辑器编译，通过 `InternalsVisibleTo` 访问规则和绘制器。无窗口检查直接驱动 `Game.Tick`，游戏数据不绑定 MonoBehaviour。运行时动态创建一个 SpriteRenderer 展示场景像素缓冲，敌人与房间由规则层管理。

## 状态归属

| 生命周期 | 持有者与数据 | 结束条件 |
| --- | --- | --- |
| 场景 | EmberGame、PixelScene、Texture2D、Sprite、字体 | 退出 Play 或卸载场景时释放运行时资源 |
| 一局 | Game、Seed、人物、属性、背包、法器、充能、资源和累计击败 | 胜负结算或确认开新局 |
| 一层 | Location、Rooms、房间坐标和双向引用、访问状态 | 进入下一层或重开 |
| 房间 | Room、Enemies、Drops、Rocks、Patches、Sealed | 离开后仍随本层保留，回访复用 |
| 当前场景 | Shots、Sparks、震动、震爆、短提示 | 换房清空 |
| 一次模拟 | move、fire、bomb、activate | 本步结束。按住可继续移动射击，震爆与法器按下时各触发一次 |

## 调度与结算顺序

`EmberGame.Update` 读取键盘与 `Time.unscaledDeltaTime`，每次累计至多 0.1 秒，以 `1/60` 秒为一步消费。短暂卡顿后最多补算约六步。选人、查看地图、暂停或结算时不推进逻辑。窗口重绘读取游戏状态，绘制次数不决定射速。

```mermaid
flowchart TD
    Input["采样移动、瞄准、震爆、法器"] --> Move["计时、地形伤害、存活时移动和使用法器"]
    Move --> Door{"清房且向门外移动？"}
    Door -->|是| Enter["切换房间并结束本步"]
    Door -->|否| Fire["生成射击、处理震爆"]
    Fire --> Hit["更新弹体与碰撞"]
    Hit --> Live{"玩家存活？"}
    Live -->|否| Lose["失败并停止"]
    Live -->|是| Enemy["移除死亡敌人，更新存活敌人"]
    Enemy --> Contact{"接触后存活？"}
    Contact -->|否| Lose
    Contact -->|是| Clear{"本步刚清房？"}
    Clear -->|是| Reward["清弹、充能、结算奖励或胜利"]
    Clear -->|否| Collect["安全房处理拾取、交易或换层"]
```

- `Here.Clear` 从敌人列表是否为空派生。只有从有敌人变为无敌人的那一步发放奖励。商店与祭坛初始为空，不触发战利品。
- 射击弹体在创建时保存伤害。穿透弹记录已命中的敌人，反弹仅处理外墙，弹体耗尽时逆序删除。接触伤害在敌人行动阶段结算，玩家死亡即阻止后续奖励。
- 玩家沿 X、Y 分轴移动，中心受房界与岩石半径约束。角色半径 7，岩石半径 10，弹体判定半径 3。冲刺锁定预警开始时的方向。
- 游戏随机源负责生成每层图和房间种子。房间内容、奖励和装饰分别由房间种子初始化，粒子使用另一随机源。相同版本和运行时下，改变绘制帧数不会推进下一层的随机数。
- `System.Random` 的跨运行时结果不作为兼容承诺。报告缺陷时同时提供构建路径、种子与操作。F2 重用当前种子。进入 Play 前可在 Ember Game 组件勾选 Use Fixed Seed 并设置 Initial Seed。暂停页以十六进制显示，Inspector 填写对应的有符号十进制整数。尚不支持输入回放。

## v0.2 配置与复用

运行时在创建角色和读取存档前加载 GameContent。枚举编号与序列化行号对应，名称可变。ContentData 提供初始化值和基准测试数据。加载或构建遇到无效配置会报告错误。

弹体过期、命中耗尽或清屏后回收，清空穿透记录。敌人死亡时从存活弹体的命中列表中移除引用，换层时回收留在旧房间的敌人。复用时重置速度、冷却、减速、受击、冲刺和招式序号。粒子消失和换房时归还。重开后各池随旧局释放。

## 存档与恢复

每个本地档案含一份续局与永久进度。Windows 目录为 `%USERPROFILE%\AppData\LocalLow\DesktopRogue\Ember Hollow`，运行时以 `Application.persistentDataPath` 为准。下级目录 `Editor` 和 `Player` 分别服务编辑器与独立游戏。先退出游戏再手动备份整个对应目录。

| 内容 | 数据与时机 |
| --- | --- |
| 永久进度 | 普通清房、暗室发现、击败守卫、胜负、选定开局遗物、静音与音量。解锁资格由累计记录推导 |
| 安全点 | 初始种子、角色、分支位、所在房间、位置、生命、资源、装备与充能、击败数、增益时间、已访问和清房标记、封印、岩石与剩余掉落 |
| 触发条件 | 开局、进入安全房、清房、拾取、交易、安全房施法与震爆。暂停或退出时，战斗中保留最近安全点 |
| 结算 | 在同一份数据里记录胜负并移除续局。没有续局时不再结算。确认重开只替换续局，不计入死亡 |

按保存的种子与分支重新运行每章生成器，使随机源推进到相同位置，恢复双向邻接并核对房间种子。随后覆盖可变状态，清空已清房间的敌人，保留未战斗房间初始配置。读取后先暂停，不恢复弹体、粒子或半场战斗。v1.8 写入版本 12，兼容版本 1–11。分支字段的掩码 65536 标记扩展地图，131072 标记多格房型，262144 标记泉室、锻坊、容器和守卫印记。524288 标记观星台与新版掩体布局。只有 262144 标志开启时，在每间房的岩石数量前读写容器破损位图。泉水与护盾使用原掉落列表，读档时校验房型、价格和数量。旧局重新保存后仍沿用对应的生成器。新局先排出房间连接，再按大厅、L 形、横廊、纵廊顺序回溯分配空格。若无合法分配，沿用当前随机序列重新生成房间图，成功后再分配敌人。回廊保存在试炼房之后，用房间序号的第 8 位（掩码 256）标记，加载时验证两扇出口。新增的累计试炼次数位于开局遗物编号之后、快照长度之前。旧档没有该统计，升级时从零开始。试炼房固定追加在旧房间序列末尾，不消耗地图随机数。未进入时省略试炼房数据，进入后用当前房间序号的按位取反值标记额外房间。钥匙由普通房清理状态及试炼访问状态推导。保留最初 14 个遗物计数的位置，新增遗物仅在持有时按编号顺序向房间数据后追加编号与数量。观星台位于试炼房之前，和金色回廊可以共存。载入时根据泉室与锻坊访问记录核验星门，检查通关后的出口和候选奖励数量。1048576 标记夜市、月蚀房与精英生成。仅启用该标志的商店在容器位图后写一次换货状态。夜市候选、宝箱及领取后的剩余物品沿用掉落列表。版本 10 在累计试炼次数之后写一个 32 位成就字段，低三位记录精英、夜市、月蚀，旧档迁移时为零。2097152 标记巡守支路与异形机关房。机关和踏板只在战斗中有效，清场时自动关闭。载入安全点后按清场状态绘制，击退和命中动画不写入快照。4194304 标记分房型增加的敌群。第 23–26 位保存[本局成长](mastery.md)，旧程序不能读取版本 12。扩充掉落池后，旧种子新开局的物品可能变化。

一号位沿用 `journey.sav`，二、三号位分别使用 `journey-2.sav` 和 `journey-3.sav`。切换仅更新 PlayerPrefs 中的档位编号，编辑器和独立版各自记录。旧档首次写入时升级，打开档案列表不写入进度。损坏且无法恢复的档位不可选，其他档位仍可使用。

每份档案使用版本号与 SHA-256 校验。写入同目录 `.writing` 文件，刷盘并读回比对，转为 `.tmp` 后再替换主档并更新镜像 `journey.sav.bak`。主档损坏时检查备份和残留的临时文件。版本不兼容或全部损坏时保留原件并提示只读。普通写入失败会提示，当前进度暂留内存。备份用于损坏恢复，不能用于撤销一次正常结算。

**扩展边界**。当同一事件有三个以上可互相触发的效果时，优先引入带来源和深度上限的事件队列。新增第二种移动权限再拆地形查询。扩展 Catalog 时保持枚举与表项一致，变更编号时应做版本迁移。

## v0.3 战斗效果

[Effects.cs](../Assets/Scripts/Core/Effects.cs) 将开火、命中、击败、受伤、清房与计时效果分开处理。每轮只推进一次射击计数，分裂和连锁从主弹命中触发。次级弹可吃到对中毒、减速或冻结目标的伤害加成，随后直接返回。连锁在一次传递中排除已命中目标。切换房间会清空光束、连锁记录与蓄力等临时状态。

## v1.1 会话与配置

Title 通过 SaveStore 读取三份档案，按原有 Ember.Editor.Slot 或 Ember.Player.Slot 选择。音效和静音保存在所选档案中。音乐、震动、低闪烁和键位仍由 Preferences 读写 Ember.Controls.Music、Shake、Calm 和 0 到 10。显示模式由 DisplaySettings 读写 Ember.Controls.Fullscreen，编辑器只记录选项，独立版会切换显示模式。

LoadingOverlay 在切换期间跨场景保留，单次展示至少 0.62 秒，场景激活后约 0.2 秒淡出。加载未结束前禁用游戏输入。新局和过层提示只在表现层计时，不改写种子、固定步模拟或存档。R 与 F2 重开不重复展示。

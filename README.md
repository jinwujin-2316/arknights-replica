# Arknights Replica（明日方舟式塔防复刻 · 学习项目）

一句话：Unity 3D 塔防原型，正交固定俯视机位 + 自主编写的部署/敌人/攻防逻辑。

## 操作
- 鼠标左键点空地格：在格心部署当前选中的干员（扣该干员费用：近卫 3 / 狙击 1）
- `Q`：在近卫与狙击之间切换
- `1` `2` `3` `4`：设置部署朝向（右 / 上 / 左 / 下）
- 空格：生成一个敌人沿路径进攻
- `R`：重开本局（任何时候可用）

## 怎么跑
Unity 6000.0.57f1
打开 Assets/Scenes/Battle.unity 
→ Play（Game 视图 1920×1080）

## 玩法规则

- 初始 **10 费用**、防线 **3 点血**；空格生成的敌人沿预设折线路径走向终点。
- 部署消耗干员各自的 `outCast`；占格、费用不足、越界都有日志拒绝。
- 敌人被打死走「击杀」出口，走到终点走「到达」出口并扣 1 点防线。
- 结算：

| 结果 | 条件 | HUD |
| --- | --- | --- |
| GAME DEFEAT | 防线 ≤ 0（同帧归零优先判负） | `GAME DEFEAT` |
| GAME WIN | 全部敌人结算且无人到达 | `GAME WIN` |
| IMPERFECT WIN | 全部敌人结算但有漏怪、防线仍 > 0（复刻原版“掉星仍过关”，星级表现未做） | `IMPERFECT WIN` |
| 进行中 | 其他 | 无遮罩 |

## 干员与敌人（当前演示值，平衡未调）

| 单位 | 部署费用 | 攻击间隔 | 伤害 | 射程（格，含自身格） | 血量 | 速度 |
| --- | --- | --- | --- | --- | --- | --- |
| 近卫 `Operator_Melee` | 3 | 1.0s | 2 | 正前方 4 格 | — | — |
| 狙击 `Operator_Ranged` | 1 | 0.5s | 1 | 前方 4×3 = 12 格 | — | — |
| 敌人 `Enemy_Basic` | — | — | — | — | 5 | 1 格/秒 |

> 数值是学习/演示用临时值，平衡列入后续迭代（L4 数值验证闭环）。

## 核心系统

| 系统 | 文件 | 说明 |
| --- | --- | --- |
| 网格 | `Assets/Scripts/GridMap.cs`、`GridSystem.cs` | 12×8、世界↔格（Floor / 格心）、`TileState`、格高；场景 `GridSystem` 在 Awake 里 new |
| 配置表 | `Assets/Scripts/Data/OperatorData.cs`、`EnemyData.cs` + `Assets/Data/*.asset` | ScriptableObject；换资产即换数值，不动代码 |
| 部署与规则 | `Assets/Scripts/DeployManager.cs` | 读输入 → 校验（边界/占格/费用）→ 实例化 → 扣费；费用取自当前选中 prefab 的 `OperatorData` |
| 干员 | `Assets/Scripts/OperatorUnit.cs`、`OperatorUnitRules.cs` | 射程格旋转（纯函数）、锁定制敌、按剩余路程选目标、周期攻击 |
| 敌人 | `Assets/Scripts/EnemyMover.cs` | 路径移动、受伤/死亡、到达；`GetRemainingDistance` 供索敌排序 |
| 状态机 | `Assets/Scripts/GameState.cs`、`BattleRules.cs` | `Playing / Victory / ImperfectVictory / Defeat`；唯一转换入口 `ChangeState`；终态门控；`BattleRules.DecideOutcome` 为纯函数 |
| 事件/HUD | `Assets/Scripts/GameEvents.cs`、`BattleHUD.cs` | 静态事件总线 + 快照补发（`RequestRefresh`）；HUD 只订阅事件，不引用规则类 |
| 测试 | `Assets/Tests/EditMode/*.cs` | 4 个测试类、63 条 EditMode 测试：网格坐标/边界、胜负判定分支、事件广播与快照、射程旋转 |

## 运行与测试

- 环境：Unity `6000.0.57f1`（URP，Input System 1.14.2），场景 `Assets/Scenes/Battle.unity`，Game 视图 1920×1080。
- 运行：打开场景 → Play。
- 测试：`Window → General → Test Runner` → `EditMode` → `Run All`。测试不依赖场景与 Play 模式。

## 目录结构

```
Assets/
  Scripts/            运行时脚本（TD.Runtime.asmdef）
    Data/             ScriptableObject 配置定义
  Data/               配置资产（干员 / 敌人）
  Prefabs/            Cube（近卫）/ shoot（狙击）/ EnemyCube
  Scenes/Battle.unity 主场景
  Tests/EditMode/     EditMode 测试（Tests.asmdef）
docs/                 DEVLOG / STATUS / WORKFLOW / SOP / evidence
```

## 进度（11 个任务）

- [x] 任务 1 部署闭环：点地部署、占位、扣费（L1）
- [x] 任务 2 敌人路径、扣防线、失败判定（L1.5）
- [x] 任务 3 HUD、失败提示、R 重开（L2 可玩 Demo）
- [x] 任务 4 网格化：`GridSystem`/`GridMap`，部署吸附格心并占用（`TileState`）
- [x] 任务 5 干员攻击闭环：5a 朝向+射程格 · 5b 索敌锁定 · 5c 周期攻击/受伤/死亡/胜负双出口
- [x] 任务 6 `OperatorData` 配置表：把攻击间隔/伤害/射程抽成 ScriptableObject
- [x] 任务 7 `EnemyData` 配置表：把血量/速度抽成 ScriptableObject
- [x] 任务 8 第二个干员 + 部署时切换：干员数组、Q 切换、费用随干员走
- [x] 任务 9 显式状态机 `GameState`：替换 `gameOver` + `Time.timeScale=0`，终态门控与不完美胜利
- [x] 任务 10 事件解耦：`GameEvents` 事件总线 + 快照补发，`BattleHUD` 独立订阅
- [x] 任务 11 EditMode 测试：抽取纯函数（`BattleRules` / `OperatorUnitRules`），搭建测试程序集与 4 个测试类

## 开发方式
AI 用于答疑与代码 review，代码与设计由本人完成。过程见 docs/DEVLOG.md。

## 声明
非商业学习项目；明日方舟相关名称与素材版权归鹰角网络所有，本项目与其无关。

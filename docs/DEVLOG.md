# 开发日志（DEVLOG）

> 用途：留下真实的过程证据——时间、目标、卡点、修复、验证。
> 原则：**只写真实发生过的事**；早期没来得及记的标「补记」，不编时间线。
> 每条聚焦「为什么这么做」「踩了什么坑怎么修的」「怎么验证的」，而不是罗列功能。
> 配套文件：`docs/STATUS.md`（当前看板）、`docs/SOP.md`（开工/收尾检查清单）、`docs/WORKFLOW.md`（协作与 git 规则）。

## 项目一句话

明日方舟式塔防复刻：Unity 3D 表现（正交俯视固定机位）+ 自主编写的战斗逻辑。
目标：稳 L3、冲 L4；面向游戏客户端实习岗位。

## 开发方式声明

- 代码、场景搭建、设计决策：本人完成。
- AI 参与方式：答疑、提问式 review、概念讲解（不直接产出项目代码）、函数名查询。
- 外部资料：官方文档、中文社区文章、AI 搜索函数名（参考文献见文末）。

## 当前进度（对 L1–L5 尺子）

- [x] L1 练手玩具：部署闭环（点击 → 射线 → 命中 Ground 层 → 扣费 → 生成占位体）
- [x] L1.5：敌人沿路径移动、到达扣防线、归零失败（12-26）
- [x] L2 可玩 Demo：HUD（防线/费用/敌人数）、GAME OVER、按 R 重开（12-26）
- [x] L2.5（12-27 ~ 12-28）：网格化、朝向与射程、索敌/攻击/双出口、配置表驱动（近卫 / 狙击两种干员）
- [x] L3 作品级（12-29 ~ 12-30）：显式状态机 · 事件解耦 · 纯函数抽取 · EditMode 测试 63 条 · README / GitHub 公开仓库
- [ ] L4 候选：① 数值验证闭环（伤害 / 过路时间 / 射程公式）② 卡片拖拽部署 UI（吸附 + 菱形方向选择）
- [ ] 已知未做：数值平衡（演示值）、防线剩余血量 → 星级表现、PlayMode / 场景级 E2E 测试

## 证据索引

| 证据 | 位置 | 说明 |
|---|---|---|
| 编辑器日志 12-26 | `docs/evidence/editor-log-2026-12-26-session1~4.txt` | L1 / L1.5 / L2 会话（仅本地，已 gitignore） |
| 编辑器日志 12-27 | `docs/evidence/editor-log-2026-12-27-session1~3.txt` | 网格化 / 朝向射程 / 敌人 HP 会话 |
| 编辑器日志 12-28 | `docs/evidence/editor-log-2026-12-28-session1~2.txt` | 索敌攻击 / 配置表 / 多干员会话 |
| 编辑器日志 12-29 | `docs/evidence/editor-log-2026-12-29-session1~3.txt` | 状态机 / 事件解耦会话 |
| 编辑器日志 12-30 | `docs/evidence/editor-log-2026-12-30-session1.txt` | 测试 / 收口会话 |
| 截图 | `docs/evidence/screenshots/` | `2026.12.26基础ui运行*.png`、`2026.12.27网格化创建成功验收.png`、`2026.12.28配置表1/2.png`、`2026.12.29事件耦合1/2/3.png`、`2026.12.29不完美胜利.png`、`2026.12.29失败结算.png`、`2026.12.29胜利结算.png`、`2026.12.30测试全绿63.png` |

> Console 证据用编辑器日志（本地留证、不入库）；里程碑时刻另截一张图进 `screenshots/`。

## 里程碑索引

| 日期 | 阶段 | 一句话成果 | commit | 证据 | 卡点关键词 |
|---|---|---|---|---|---|
| 12-25 | L1 前 | 场景搭建：正交相机 + 12×8 地面 | — | editor-log-12-26 | 相机原地转向 Cube 出画 |
| 12-26 | L1 → L2 | 部署闭环、敌人路径、HUD/失败/重开 | `19bd950` | 12-26 session1~4、基础ui截图 | 射线/Ground 层、halfHeight、字段改名断引用 |
| 12-27 | 网格化 | GridMap / GridSystem、按格吸附、占用与拒绝分支 | `39b1fe5`、`afc40c1` | 12-27 session1~3、网格化验收图 | 坐标原点、"序列化旧值覆盖脚本初始值" |
| 12-27 | 朝向与射程 | OperatorUnit 朝向/射程格，敌人 HP/受击/击杀出口 | `348ea92` | 12-27 session3 | 偏移旋转、越界过滤 |
| 12-28 | 索敌与攻击 | 自动索敌（离终点最近）、周期攻击、双出口结算 | `9874587` | 12-28 session1 | 索敌目标搞错、忘记接线、列表不移除 |
| 12-28 | 任务 6/7 配置表 | OperatorData / EnemyData ScriptableObject + 资产 | `066d6e2` | 12-28 session1~2、配置表截图 | 菜单名抄错建错资产类型、只读属性暴露 |
| 12-29 | 任务 8 多干员 | Operator_Ranged + Cube_Ranged、数组切换（Q）、费用来自选中 prefab | `4e7f48a` | 12-28 session2、12-29 session1 | 空槽 NRE、域重载 Map 丢失、测试残值 |
| 12-29 | 任务 9 状态机 | GameState 枚举替 gameOver + timeScale，终态门控 | `0c08935` | 12-29 session1~2、三张结算截图（见证据索引） | 同帧归零、完美胜利判据、门控与 Remove 顺序 |
| 12-29 | 任务 10 事件解耦 | GameEvents 事件总线 + 快照，BattleHUD 订阅，DeployManager 去 UI | `469bbc0` | 12-29 session2~3、事件耦合截图 | 静态事件 Clear 时机、订阅/退订日志、快照补发 |
| 12-30 | 任务 11 测试 | 抽纯函数、拆 asmdef、EditMode 测试 63 条 | `9bfd346` | 12-30 session1、`2026.12.30测试全绿63.png` | asmdef 引用、往返测试的盲区、测试要能红 |
| 12-30 | 任务 12 收口 | README 重写、仓库清理、首次 push、`v0.3-l3` 标签 | `a95a530` | GitHub：https://github.com/jinwujin-2316/arknights-replica | remote 用户名拼写、GCM 授权 |

## 正式开发记录

### 2026-12-25 ~ 12-26 L1 → L2 闭环（补记，目标等级：L2）
**目标**：跑通最小可玩闭环——部署、敌人沿路径走、到达扣血、失败、HUD、R 重开。
**做了什么**：固定正交相机 + 12×8 地面；`DeployManager`（射线命中 Ground 层 → 扣费 → 生成占位体 → 拒绝日志）；`EnemyMover`（path 折线 → 到达扣防线）；TMP HUD（防线/费用/敌人数）；GAME OVER 与 R 重开。
**卡在哪 & 怎么修**：
- 相机转动导致区域跑到画面外 → 先固定机位再反推世界尺寸，不追着画面调物体。
- Cube 只露半截 → `halfHeight = 0.4` 抬到格心上方；prefab 根节点位置会被 `Instantiate(pos)` 覆盖，别指望在 prefab 里改 y。
- 字段改名/改类型后场景引用变 None；`GetComponent` 只能查同物体；`Instantiate` 的返回值没接住、`SetManager` 打到了模板上。
**验证证据**：`19bd950`；截图 `2026.12.26基础ui运行*.png`。
**讲得清**：① 世界→格的换算是 `floor(local / cellSize)`，所以格坐标原点在地图角上；② 贴地高度是表现参数，不该写进格子数据里；③ 先做先把“部署→敌人走→扣血→失败→重开”闭环跑通再叠系统，否则每个 bug 都不知道是谁的。
**下次要注意**：改序列化字段名/类型后必须回 Inspector 重拖 + Ctrl+S 场景/prefab。

### 2026-12-27 网格化（目标等级：L2.5）
**目标**：把部署从"鼠标落点"变成"格心吸附"，给射程、路径、索敌建立统一坐标。
**做了什么**：`GridMap`（一维数组 `y * Width + x`、`WorldToCell / CellToWorld`、`TileState`、`cellHeights` 预留高台）、`GridSystem`（Awake new Map、Gizmos 着色）、`Deploy()` 吸附格心 + 拒绝分支（越界 / 占用 / 费用不足日志）。
**卡在哪 & 怎么修**：
- 现象：格子从 (0,0,0) 起、地图却是居中摆的，敌人和干员坐标对不上。原因：原点没统一约定。修法：Grid 固定挂原点，格子 (x,y) 中心是 (x+0.5, y+0.5)。
- 现象：改了敌人 path 初始值不生效。原因：`EnemyCube.prefab` 上序列化的旧 path 覆盖脚本初始值。修法：改序列化数据要改场景/prefab 上那份并保存。
**验证证据**：`39b1fe5`、`afc40c1`；`docs/evidence/editor-log-2026-12-27-session*.txt`；截图 `2026.12.27网格化创建成功验收.png`。
**讲得清**：① 一维数组省内存、Gizmos 只读数组不改状态；② 格坐标 → 世界坐标再由 transform 做一次本地换算，所以地图整体平移/旋转都跟得上；③ 不能部署时按原因打日志，拒绝分支按 `TileState` 分原因打日志，排查比一个"不能放"强。
**下次要注意**：先写清坐标约定（原点、尺寸、朝向），再写功能。

### 2026-12-27 朝向、射程与敌人受击（目标等级：L2.5）
**目标**：干员可以朝 4 个方向、按偏移表算射程格；敌人有 HP、受击、被击杀走独立出口。
**做了什么**：`OperatorUnit`（`OperatorDirection` 四向、`RotateCCW` 旋转偏移表、`GetRangeCells` 越界过滤、Gizmo 黄块、`Init(grid, dir, manager)`）；`EnemyMover`（`currentHp / TakeDamage / isDead`，死亡通知 `OnEnemyKilled`，与到达出口分开）。
**卡在哪 & 怎么修**：
- 射程偏移对负数/越界没想清 → 先旋转再 `anchor + rotated`，最后统一 `InBounds` 过滤。
- 两个脚本各挂一个 `OperatorUnit`（prefab 里重复挂）→ 删除多余组件。
- `using` 自动补全多出重复行 → 编译错误排查。
**验证证据**：`348ea92`、`5f0e1cb`；12-27 session3。
**讲得清**：① 射程 = 一张 `Vector2Int[]` 偏移表 + 旋转，不硬编码四套格子；② 朝向同时决定模型朝向（`90 - dir*90`）和射程旋转步数；③ 击杀出口只加击杀数、不扣防线，到达出口只扣防线、不销毁，两个出口互斥分开处理。
**下次要注意**：Gizmo 既是可视化也是验证工具，射程/网格类逻辑先让它画出来。

### 2026-12-28 索敌与周期攻击（目标等级：L2.5）
**目标**：攻防闭环——干员按射程/攻速自动索敌造成伤害，敌人有生命值、归零死亡，与"漏怪"两个结算出口。
**做了什么**：`OperatorUnit.FindTarget()` 射程格 `HashSet` + 锁定目标优先 + 否则遍历 `EnemyObject` 选 `GetRemainingDistance()` 最小（离终点最近）；`cooldown -= dt` 到期 `Attack()`；`EnemyMover.GetRemainingDistance()`（当前路径点到终点剩余折线长度，死亡 +∞、终点 0）；`GameOutCome()` 结算。
**卡在哪 & 怎么修**：
- 现象：索敌打的是"离自己最近"而不是"离终点最近"。原因：把搜索条件写反。修法：按剩余路程排序；`GetRemainingDistance` 写完忘了接进索敌，表现为"改了没生效"。
- 现象：敌人死亡后列表里还在。原因：只想到加入列表，没想好移除。修法：`OnEnemyKilled` 里 `EnemyObject.Remove` + 判重返回值。
- 现象：胜负判定先于 UI 刷新、被旧血量抢跑。原因：`RefreshUI` 里塞了胜负判断。修法：判定归 `GameOutCome`。
**验证证据**：`9874587`；12-28 session1；12-28 session1 日志（击杀 / 到达 / 获胜逐条可查）。
**讲得清**：① 目标用"离终点最近"复刻游戏规则；② 不在每帧遍历全场——只在冷却到期的那一次 `Attack` 里选目标，并锁定目标减少重复搜索；③ 击杀漏怪两个出口分别负责"计数/扣血"与"销毁"，谁销毁谁通知写得清楚，避免重复结算。
**下次要注意**：函数写完 → 接线 → 打日志验证，三步缺一不可。

### 2026-12-28 任务 6/7：配置表数据驱动（目标等级：L2.5 → L3 起步）
**目标**：把干员、敌人的数值从代码里抽到 ScriptableObject 资产，换数值不碰代码。
**做了什么**：`OperatorData`（displayName / attackInterval / damage / rangeOffsets，后加 outCast）、`EnemyData`（displayName / maxHp / speed），只读属性暴露；资产 `Operator_Melee.asset`（近卫）、`Enemy_Basic.asset`（敌人）；prefab 上的 `data` 指向资产。
**卡在哪 & 怎么修**：
- 现象：`EnemyData` 怎么都塞不进 `EnemyCube`。原因：`CreateAssetMenu` 的菜单名从 `OperatorData` 复制过来忘改（`TD/OperatorData`），新建的是旧类型资产。修法：改菜单名重建成 `TD/EnemyData`。
- 现象：`[SerializeField] private float speed` 外部读不到。原因：只写了私有字段。修法：加只读属性 `public float Speed => speed;`（和 `DisplayName` 一样的套路）。
**验证证据**：`066d6e2`；截图 `2026.12.28配置表1/2.png`。
**讲得清**：① 资产是"数值与表现的分离"：prefab 管外观和绑定，asset 管参数，，改数值不用改代码；② ScriptableObject 在 Inspector 里改会直接保存到资产文件。③ 代码里的默认值只是兜底，不会自动同步旧资产。
**下次要注意**：复制菜单/文件名后逐字检查；加字段后旧资产不会自动"重新默认"，要么重存要么手动填。

### 2026-12-29 任务 8：第二个干员类型 + 部署时切换（目标等级：L2.5 → L3）
**目标**：验证"配置表真的在驱动不同玩法"——同一套代码，靠资产 + prefab 出两种干员。
**做了什么**：`Operator_Ranged.asset`（狙击：displayName 狙击、attackInterval 0.5、damage 1、outCast 1、12 格 4×3 射程偏移——复刻原游戏远程模板，含自身格）；`Cube_Ranged.prefab`（复制 Cube，scale 0.5×0.8×0.5 变瘦、data 指向 Ranged）；`DeployManager`：单 `Operator` 字段 → `GameObject[] operatorPrefabs` + `currentIndex`，Q 键取模循环切换（跳过空槽），部署时实例化 `operatorPrefabs[currentIndex]`；费用改为从选中 prefab 的 `OperatorUnit.Data.OutCast` 读取（`OperatorUnit` 暴露只读 `Data`），删掉 DeployManager 上独立 `data` 字段。
**卡在哪 & 怎么修**：
- 现象：删了 `DeployManager.data` 字段但 `data.OutCast` 引用还在 → CS0103 编译错误。原因：中间态。修法：同一次改完引用。
- 现象：清空 `operatorPrefabs[1]` 再按 Q 报 NRE。原因：`currentIndex` 先被改成 1，再在 `.name` 处炸；`Length == 0` 的守卫拦不住"槽位为 null"。修法：先校验后提交——最多绕数组一圈找非空槽，找不到只 `LogWarning` 且不动索引。
- 现象：Play 中改脚本后点地面报 NRE（`DeployManager.cs:137` `map.WorldToCell`）。原因：域重载后 `Awake` 不重跑，`GridSystem.Map`（Awake 里 new 的非序列化属性）变 null。修法：不是游戏 bug，按 R 重建场景即恢复；知道成因后 30 秒定位。
- 现象：收尾提交里近卫 `damage` 成了 5。原因：数据隔离实验把 `Melee.damage` 改成 5 测"一刀"，忘了改回 2；直到下一次提交 `0c08935` 才修正。教训：改数前先写"做完恢复成 X"，结束看 `git status` 里哪些资产是 M。
**验证证据**：`4e7f48a`；12-28 session2、12-29 session1~2；12-28 session2、12-29 session1 日志（切换干员 + 部署成功 + 受击逐条可查）。
**数据隔离实验（对照）**：`Ranged.attackInterval` 0.5→1.0：只出 4 刀（间隔 1s、剩 1 血），第 5 刀打不到——敌人从格心出生、1 格/秒，只在自己射程 3.5 秒内（4 刀 > 3.5 秒），按原规则走「到达」出口；改回 0.5 → 5 刀 2.0 秒击杀；只改 `Melee.damage` 5 → 近卫一刀 5 伤，狙击仍 0.5s×5 刀 2 秒击杀——互不影响。
**讲得清**：① 新增干员只加资产和 prefab，不改代码；用 if (类型 == 狙击) 会把数值、行为、外观都写死。② 两种干员的差异由攻击间隔、伤害、射程、费用和外观决定。③ 证明“代码没变、行为变了”：看 git diff，实验时没改 .cs，只改资产，行为按预测变化
**下次要注意**：数值账要对平（10 − 3 − 1×3 = 4 那次）；`(0,0)` 自己格保留是复刻模板所致，要能一句话说明。

### 2026-12-29 任务 9：显式状态机 GameState（目标等级：L3）
**目标**：用枚举状态机替掉 `gameOver` 布尔 + `Time.timeScale = 0` 的全局冻结。
**做了什么**：`GameState { Playing, Victory, ImperfectVictory, Defeat }`；删 `gameOver` 与全部 `Time.timeScale`；`ChangeState(next)` 唯一入口（只允许 Playing → 终态、同态不重复、进入打日志）；`levelBlood` 作关卡初始血量、`blood = levelBlood` 在 Start；`Deploy / CreateEnemy / CutOperator / HandleDirectionInput / OnEnemyReached / OnEnemyKilled / GameOutCome / EnemyMover.Update / OperatorUnit.Update` 全部门控 `State == Playing`；`GameOutCome` 顺序 `blood <= 0` 优先（同帧归零判负）；"不完美胜利"= 漏怪但血未归零（复刻原版"掉星仍过关"，星级表现未做）；完美胜利判据从 `blood >= levelBlood` 改为 `ArrivedEnemyNum == 0`；`OnEnemyReached` 先 `Remove` 再做状态门控。
**卡在哪 & 怎么修**：
- 现象：漏 1 个怪但血没归零，按原判据算"游戏获胜"。原因：胜负口径没对齐原版。修法：三终态并立，漏怪=ImperfectVictory。
- 现象：`blood >= levelBlood` 判"完美"隐含"血只降不升"，将来有回血就误判。修法：改为"没人到达"（`ArrivedEnemyNum == 0`）。
- 边界：同帧两个敌人到达时，第二个会被"状态门控"挡掉但对象仍被 Destroy → 列表残留悬空引用。修法：`Remove` 移到门控前。
**验证证据**：`0c08935`；12-29 session1~2；`2026.12.29胜利结算.png`、`2026.12.29失败结算.png`、`2026.12.29不完美胜利.png`。
**讲得清**：① 为什么枚举不是双 bool：取值互斥、可穷举；双 bool 有 `isWin && isLose` 这种非法组合，每加一个状态判断组合翻倍；② `timeScale = 0` 是全局开关，会停掉一切依赖 `deltaTime` 的东西（以后的动画/特效/暂停），状态存在全局里谁都能改；③ 终态门控统一读 `State` 属性，不再散落 `if (gameOver) return;`。
**下次要注意**：状态门控放在"副作用"之前还是之后要用"终态下这个回调还会不会被调用"来推。

### 2026-12-29 任务 10：事件解耦（目标等级：L3）
**目标**：`DeployManager` 不再持有 `TMP_Text`；规则只广播"数据变了"，HUD 自己订阅。
**做了什么**：`GameEvents` 静态事件总线（`OnBloodChanged / OnCostChanged / OnEnemyNumberChanged / OnGameStateChanged`，四个广播方法统一"写快照 → Invoke"）+ `BattleSnapshot` + `HasSnapshot` + `RequestRefresh()`（快照补发）+ `ClearAllEvents()`；`BattleHUD`：`OnEnable` 订阅 + `RequestRefresh` + 日志，`OnDisable` 退订 + 日志；`DeployManager` 删 4 个 `TMP_Text`、`RefreshUI()`、`using TMPro`，改在各数值修改点 `GameEvents.XxxChanged(...)`；`ClearAllEvents()` 放 `DeployManager.OnDestroy()`（旧一局销毁时清空 + 复位快照）。
**卡在哪 & 怎么修**：
- 现象：最初 `ClearAllEvents()` 写在 `ReNew()` 的 `LoadScene()` 之后。原因：以为"先加载再清"，实际取决于加载时序，可能把新 HUD 刚订阅的委托清掉。修法：移到 `OnDestroy()`；顺序固定为 旧 `OnDisable`(退订) → 旧 `OnDestroy`(清空+复位快照) → 新 `Awake` → 新 HUD `OnEnable`(订阅，无快照跳过) → 新 `Start`(4 条广播)。
- 现象：R 重开后 HUD 看起来正常，但 Console 里没有 `HUD 订阅` 日志。原因：测试用例里第二局结算数值（防线 3 / 1/1 / 费用 4）与第一局恰好相同，肉眼看不出 HUD 是否真在刷新。修法：证据重拍——R 后切狙击部署，费用 9（与上一局 7 不同），并拉到 `订阅者=1` 可见。
- 调试手法：临时在广播里打 `OnXxx?.GetInvocationList().Length`（正常 1、>1 重复订阅、0 没人听）；`HUD 订阅/退订` 日志带 `this`。
**验证证据**：`469bbc0`；12-29 session2~3；截图 `2026.12.29事件耦合1/2/3.png`。
**讲得清**：① 规则不直接改 UI，而是广播“数据变了”，UI 自己监听；加音效、成就也不用改规则。② 快照让晚来的 UI 也能拿到最新值，刷新可重复、不出错。③ 静态事件要成对订阅/退订，并在合适时机清空，否则会留下无效监听。
**下次要注意**：`clear` 这类全局动作的调用时机由"谁的生命周期结束"决定，不由代码顺序决定。

### 2026-12-30 任务 11：EditMode 测试与纯函数抽取（目标等级：L3）
**目标**：给核心逻辑写可重复、可失败的断言；把逻辑从 MonoBehaviour 里拔出来才能测。
**做了什么**：拆 `TD.Runtime.asmdef`（引用 `Unity.InputSystem / Unity.TextMeshPro / UnityEngine.UI`）+ `TD.Tests.EditMode`（`UnityEngine.TestRunner / UnityEditor.TestRunner / nunit.framework.dll`，Editor 平台，引用 `TD.Runtime`）；抽 `BattleRules.DecideOutcome(blood, arrived, killed, total)`（纯函数，替代 `GameOutCome` 里的 if-else）、`OperatorUnitRules.NormalizeSteps / RotateCCW / CalculateRangeCells`（`OperatorUnit.GetRangeCells` 改调它）；测试 4 类：`GridMapTests 38`、`BattleRulesTests 8`、`GameEventsTests 7`、`OperatorUnitRulesTests 11`，共 63 条全绿。
**卡在哪 & 怎么修**：
- 现象：测试程序集编译不过/找不到测试。原因：默认 `Assembly-CSharp` 不能被 asmdef 引用。修法：先给运行时代码建 asmdef 并加三个引用，再让测试 asmdef 引用 `TD.Runtime`。
- 盲区 1：`CellSize` 全是 1，忘了乘/除 `CellSize` 测不出来 → 补 `CellSize = 2` 用例。
- 盲区 2："往返测试"（Set 后再 Get）正反同一把错尺子也能过——索引公式 `y * Width + x` 若误写成 `y * Height + x`，在 5×4 图上 `(0,1)` 与 `(4,0)` 会串。修法：补"写入隔离/别名"测试（`Set((4,0))` 后 `(0,1)` 仍 Empty）。
- 静态状态污染：`GameEvents` 是静态的，用例互相影响 → `[SetUp]/[TearDown]` 都调 `ClearAllEvents()`，订阅用 `try/finally` 退订。
**验证证据**：`9bfd346`；12-30 session1；`2026.12.30测试全绿63.png` + 改坏验证记录（见下）。
**改坏验证**：把 `blood <= 0` 分支后移 / `arrived == 0` 改 `>= 0` / 删 `HasSnapshot = false` → 对应测试变红；恢复后重新全绿。
**讲得清**：① 测试要能证明“改坏了会红”，不只是“现在是绿”。② 把判断逻辑从 MonoBehaviour 里拿出来写成普通函数，才能快速测试。③ 静态状态要在每个测试前后清空，不能靠测试顺序。
**下次要注意**：提交前删掉注释掉的旧实现（`GameOutCome`、`GetRangeCells`、`RotateCCW` 里那几段）和临时 `Debug.Log`。


## 面试问答池

> 规则：只放"我能不看稿讲出来"的；没答的先留空，答完再补。

### 已作答
- **Q：为什么选正交相机、俯角 55°？**
  A：选择正交因为做的项目是固定机位，可以先固定相机再反推世界大小，不需要和正常 3D 游戏一样移动；倾斜 55° 是因为更符合俯视自然视角，遮挡比 45° 少，看的立体性比 65° 高。
- **Q：HUD 的"敌人数 x/y"是什么含义？为什么这样定义？**
  A："敌人数" + DeadEnemyNum + "/" + AllenemyNum（已结算=到达+击杀 / 当前已生成总数）。`<建议补充：这样定义让玩家知道已生成敌人里还有多少没结算；以及它暴露的是"已结算/总数"，不是"存活数"。>`
- **Q：为什么是枚举，不是 `bool isWin / bool isLose`？**
  A：加一个状态只改一处、取值天然互斥；布尔方案每加一个状态，各处的判断组合数就翻倍，`isWin && isLose` 这种非法组合你根本拦不住。（接：所以 `ChangeState` 只需要校验"只能从 Playing 进终态"。）
- **Q：为什么很多人不推荐在 Unity 里大量使用静态事件？**
  A：1）生命周期不匹配：静态委托跨场景存活，脚本销毁时没严格 `-=` 退订就是僵尸委托，下次广播抛 `MissingReferenceException`。2）结合实际：做"不重载场景直接重开"或热重载脚本时，静态委托链要么残留旧引用导致逻辑执行两遍，要么被重置导致界面静默失效。3）方案：必须用就守两条规范——`OnEnable` 订阅 / `OnDisable` 退订成对；静态类提供显式 `Clear()` 在切场景/重开时兜底强制清空（本项目：`GameEvents.ClearAllEvents()` 在 `DeployManager.OnDestroy()` 调用）。更彻底的做法是依赖注入或实例级事件，把事件生命周期交给具体 Manager 实例。
- **Q：同帧"血归零"且"全部敌人结算"同时成立，判什么？为什么？**
  A：判 Defeat。`GameOutCome` 先查 `blood <= 0`，再查结算数——防线破了就没有"过关"。
- **Q：数值平衡为什么现在不调？**
  A：优先保证配置驱动与系统可扩展，数值平衡列入后续游戏性迭代（L4 数值验证闭环），并记录当前基线（近卫 3 费 / 狙击 1 费 / 敌人 5 血 1 速）。
- **Q：为什么用阈值（`< 0.05`）而不是 `==` 判到达？`sqrMagnitude` 用在哪？
  A：浮点累加会有误差，位置很难刚好等于终点，用 == 可能永远不触发。所以判“离路径点足够近”用 < 0.05。sqrMagnitude 用在到达判断里比较距离平方，省一次开方；索敌没用平方距离，而是用 GetRemainingDistance() 比较实际剩余路程，因为要选“离终点最近”的敌人，不是“离自己最近”的。
- **Q：两个脚本之间怎么通信？prefab 为什么不能引用场景对象？**
  A：规则脚本不直接拿 HUD，而是通过 GameEvents 静态事件广播数据变化，HUD 自己订阅。prefab 是资产，场景对象是实例；prefab 里拖场景对象，换场景或重开后会指向模板/丢失，所以 prefab 只绑资产（如 data），运行时对象由代码找或事件通知。
- **Q：`Time.timeScale = 0` 的代价？换成状态门控怎么做？**
  A:timeScale = 0 是全局开关，会停掉所有依赖 deltaTime 的东西，以后动画、特效、暂停都会被一起停，而且谁都能改。换成 GameState 枚举后，各 Update 和回调先检查 State == Playing，不是 Playing 就直接返回；状态只能通过 ChangeState 改，结束态统一门控。
- **Q：为什么新增干员用"配置表 + prefab"，而不是 `OperatorUnit` 里写 `if (type == 狙击)`？配置表解决不了什么？**
  A:配置表把攻击间隔、伤害、射程、费用、外观放到资产和 prefab，新增干员只加数据不改代码；写 if 会把数值、行为、表现全塞进一个类。配置表解决不了新行为，比如溅射、减速、治疗，这些仍然要写新代码。
- **Q：为什么把胜负判定抽成 `BattleRules.DecideOutcome` 纯函数？抽出来之后多了什么能力？**
  A:因为原来判定塞在 GameOutCome 里，依赖 MonoBehaviour 和场景，没法单独测。抽成纯函数后，输入血量、到达数、击杀数、总数就能直接算结果，可以写单元测试、穷举边界（同帧归零、漏怪但血未归零），也能在别处复用。
- **Q：EditMode 和 PlayMode 测试的区别？你的 63 条测了什么、没测什么？**
EditMode 不运行游戏，测纯逻辑和编辑器代码；PlayMode 会跑帧循环，测运行时行为。63 条测了 GridMap、BattleRules、GameEvents、OperatorUnitRules 这些纯逻辑；没测 MonoBehaviour 生命周期、场景加载、真实战斗闭环和 UI 表现。
- **Q：怎么证明测试不是摆设？**改坏验证
  A:做改坏验证：故意把 blood <= 0 分支后移、把 arrived == 0 改成 >= 0、删掉 HasSnapshot = false，看对应测试变红；改回去再变绿。能红才能证明测试真的在检查逻辑。
- **Q：HUD 订阅一个静态事件，场景重开/对象被禁用后重启，数据从哪补？**
  A:事件总线保存一份 BattleSnapshot。HUD 在 OnEnable 时先订阅，再调 RequestRefresh()；如果 HasSnapshot 为真，就把全量数据补发给它。这样晚订阅或被禁用后重启也能拿到当前值；旧一局销毁时 ClearAllEvents() 清空并复位快照。


## 参考文献（正文只留链接 + 一句取用）

1. Unity 塔防 RTS 网格建造系统：从坐标转换到放置判定的完整实现（CSDN，见原 DEVLOG 记录）—— 取用：一维数组 `index = y * width + x`、放置合法性"四条件"、幽灵预览。
2. Unity 网格放置系统：2D3D 通用的高性能空间抽象层设计（CSDN，见原 DEVLOG 记录）—— 取用：放置流程分步（预检测 → 空间映射 → 格子定位 → 合法性 → 预览 → 提交 → 同步），后续做拖拽部署 UI 时参考。

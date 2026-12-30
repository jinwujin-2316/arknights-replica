# STATUS.md —— 项目单页看板

> 每次「收尾」由 git 管家更新：当前定级 / 当前任务 / 仓库状态 / 最近备份 / 下一步。
> 带教窗口（A）与管家窗口（B）都以本文件为准。

- 最后更新：2026-12-30 21:19
- 更新人：git 管家 + 带教（L3 收口）

## 一句话状态

**L3 作品级已达成**：配置表驱动 ✔ · 显式状态机 ✔ · 事件解耦 ✔ · EditMode 测试 63 条 ✔ · README / GitHub 公开仓库 ✔（`v0.3-l3`）。
下一步进入 L4 准备：在「数值验证闭环」与「卡片拖拽部署 UI」里二选一。

## 当前定级

- **L3**（2026-12-30 收口）。
- 依据：L3 四件套 + 可展示性全部落地——
  1. 配置表：`OperatorData` / `EnemyData`（ScriptableObject），近卫 / 狙击两份资产 + 两个 prefab，Q 切换，费用取自选中 prefab 的 `OperatorData`；数据隔离实验已做（改 `attackInterval` 行为变、改近卫 `damage` 狙击不受影响）。
  2. 状态机：`GameState { Playing, Victory, ImperfectVictory, Defeat }`，单一入口 `ChangeState` + 终态保护 + 全链路门控；已无 `gameOver` 布尔与 `Time.timeScale`。
  3. 事件解耦：`GameEvents` 静态事件总线 + `BattleSnapshot` 快照补发 + `BattleHUD` 独立订阅；`DeployManager` 无 `TMPro` / `RefreshUI`。
  4. 测试：`Assets/Tests/EditMode/` 4 个测试类 63 条全绿（`GridMapTests 38 / BattleRulesTests 8 / GameEventsTests 6 / OperatorUnitRulesTests 11`）；抽了 `BattleRules`、`OperatorUnitRules` 纯函数；拆了 `TD.Runtime.asmdef` / `Tests.asmdef`。
  5. 展示：README 重写、DEVLOG 标准化、证据截图归档、仓库忽略本机日志、GitHub 已 push、tag `v0.3-l3`。
- 往 L4（亮眼级）还差：一项技术亮点（见「下一步候选」）。

## 当前任务

**无（L3 收口完成）**。下一任务待带教窗口在新对话里布置（先二选一 L4 方向）。

## 仓库状态（管家收尾时更新）

- 分支：`main`
- 最近提交：`a95a530 docs: L3 收口——README 重写、DEVLOG 标准化与证据归档，.gitignore 忽略本机编辑器日志，SOP 入库`
- 功能提交：`9bfd346 refactor: 抽取 BattleRules / OperatorUnitRules 纯逻辑并拆分运行时程序集，补 EditMode 测试套件`
- tag：`v0.3-l3`（annotated，指向最新提交）
- 远端：`origin = https://github.com/jinwujin-2316/arknights-replica.git`（已 push main + tags；注意用户名是 `jinwujin-2316`，不是 `jimwujin-2316`）
- 未跟踪 / 未提交：无（`docs/evidence/*.txt` 与 `.workbuddy/` 已被 `.gitignore` 忽略）

## 最近备份

- 2026-12-30 21:19：`E:/backup/arkinght-replica-20261230.bundle`（10.4M，verify 通过，含 main @ a95a530）

## 下一步候选（L4 二选一）

- **A. 数值验证闭环**：把「演示值」变成可算、可验证的数——伤害 / 攻速 / 射程 / 过路时间公式化，用测试锁住（例：敌人以速度 v 穿过射程 S 格，停留 T = S/v，狙击在 T 内能出几刀、总伤害够不够击杀），后续调平衡有基线。
- **B. 卡片拖拽部署 UI**：从底侧卡片拖出生成预览体 → 吸附地图格 → 松手弹菱形方向选择（内圈拖动定方向、外圈限幅、可拖回中间取消、左上角取消按钮）；属于 UI 交互状态机，可复用任务 9 的状态机经验。

## 待办（非阻塞，按优先级）

- [ ] **选 L4 方向**（见上）
- [ ] 数值平衡：当前为演示值（近卫 3 费 / 狙击 1 费 / 敌人 5 血 1 速），狙击性价比偏高；星级表现（剩余血量 → 1~3 星）未做
- [ ] UI 细节：`gameOver` 物体名与 `stateText` 字段不一致，可顺手改名；`OnEnemyKilled` 门控/Remove 顺序与到达路径对齐
- [ ] PlayMode / 场景级 E2E 测试未做（目前只测纯逻辑）
- [ ] `docs/DEVLOG.md` 可再补：改坏验证的截图/记录；`shoot.prefab` 可择机改名 `Cube_Ranged`（改名不改 GUID，但 scene/prefab 引用需一并确认）

## 下一步（开工时先看这里）

1. 新对话 → 带教窗口 A 先读 `.workbuddy/memory/MENTOR_BRIEF.md` 与 `docs/STATUS.md`。
2. 从「下一步候选」里二选一，由带教布置任务 13。

# STATUS.md —— 项目单页看板

> 每次「收尾」由 git 管家更新：仓库状态 / 最近提交 / 最近备份 / 下一步。
> 带教窗口（A）与管家窗口（B）都以本文件为准。手动改也行。

- 最后更新：2026-12-26 18:10
- 更新人：带教（初版骨架）

## 一句话状态

L2 可玩 Demo 已达成（部署 / 敌人路径 / 防线 / HUD / 失败 / R 重开）；
**当前任务 4 = 干员攻击闭环，尚未开工**。

## 当前定级

- **L2**（2026-12-26 结项）。依据：HUD + 失败 + 重开闭环、Console 证据可复现。
- 下一步目标：L2.5（干员能打人）→ L3（配置表 / 状态机 / 事件解耦 / README / 测试）。

## 当前任务：任务 4 —— 干员攻击闭环

**简历句**：实现攻防闭环——干员按射程/攻速自动索敌造成伤害，敌人有生命值、归零死亡，
与「漏怪」形成两个独立结算出口。

### 步骤（做完一个打勾，一个勾 ≈ 一个 commit）

- [ ] 0. 给 `.gitignore` 追加 `docs/evidence/*.txt`（见「待办」）
- [ ] 1. `EnemyMover`：加 `maxHp = 3` / `currentHp` / 公开的「受伤」方法
- [ ] 2. 死亡出口：HP ≤ 0 → 通知 manager 的 `OnEnemyKilled()` 后销毁（不扣防线、不走 `OnEnemyReached`）
- [ ] 3. 新脚本 `OperatorAttack.cs` 挂到 `Assets/Prefabs/Cube.prefab`：
      `attackInterval = 1s` / `range = 2.5` / `damage = 1`，打射程内**最近的**敌人
- [ ] 4. `OnDrawGizmosSelected` 画射程线框球；攻击命中时打日志（含目标剩余 HP）
- [ ] 5. HUD：`DeadEnemyNum` 改名 `ArrivedCount`，新增 `KilledCount`；文案把「击杀 / 漏过」拆开
- [ ] 6. 跑验收、贴证据（截图 + Console）、写 DEVLOG 条目、收尾提交

### 验收清单（任务 4）

- [ ] 1. 敌人进射程被周期性打到掉血（日志有目标 HP），3 秒左右被打死；死亡时击杀 +1、漏过不变、防线不减
- [ ] 2. 射程外敌人不掉血，走到终点照常扣防线；3→0 → GAME OVER 流程不变；失败后输入拦截、R 重开正常
- [ ] 3. HUD 同时看得到击杀与漏过；部署 / 费用不足 / 未命中 / 按住不连发 回归通过
- [ ] 4. 攻击节奏帧率无关（日志时间戳相邻伤害 ≈ 1 秒）
- [ ] 5. 三句话讲清：目标怎么选 / 为什么不在每帧遍历全场敌人 / 死亡由谁负责销毁、两个出口为何分开

### 待我讲清的三句话（自己写）

1. （目标怎么选）
2. （为什么不每帧遍历）
3. （谁销毁、两个出口为什么分开）

## 仓库状态（管家收尾时更新）

- 分支：`main`
- 最近提交：`e9fc71c docs: 收尾 L2 基础文档（README / WORKFLOW / STATUS）`
- tag：无（本轮无里程碑）
- 远端：`origin` = https://github.com/jimwujin-2316/arknights-replica.git（**未推送**，网络恢复后手动 push）
- 未跟踪 / 未提交：
  - `Assets/Fonts/仿宋_GB2312 SDF.asset`、`Assets/Scenes/Battle.unity`（M：字体补「：」字形 + HUD 文字加粗，未提交）
  - `Markdown.md`（?? SOP 笔记，待决定去留）
  - `docs/evidence/`（3 个 editor log 的 txt，**还没被忽略**，status 里显示 ??）

## 最近备份

- 2026-12-26 18:33：`E:/backup/arkinght-replica-20261226.bundle`（4.8M，verify 通过，含 main @ e9fc71c）

## 待办（卫生 / 非阻塞）

- [ ] `.gitignore` 追加 `docs/evidence/*.txt`（否则 `git add .` 会重新吃进 4 万行本机日志）
- [ ] 决定 `Markdown.md` 去留：改名 `docs/SOP.md` 或合并进 `docs/WORKFLOW.md` 后删除
- [ ] 提交 `README.md` + `docs/WORKFLOW.md` + `docs/STATUS.md`
- [ ] 打 tag `v0.2-l2`（L2 里程碑）
- [ ] 第一次 `git bundle` 备份到 `E:/backup/`
- [ ] 截图归档：`docs/evidence/screenshots/` 目前是空的，补 L1/L1.5/L2 的关键截图
- [ ] `docs/DEVLOG.md` 里程碑表的 `commit` 列填 `19bd950`，问答池补 2 条
- [ ] `push`（等网络恢复；执行前确认仓库不含 `docs/evidence/*.txt`）

## 下一步（开工时先看这里）

任务 4 步骤 1：给 `EnemyMover` 增加 `maxHp / currentHp` 与公开的受伤方法。

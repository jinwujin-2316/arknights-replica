# WORKFLOW.md —— 开工 / 收尾 口令与规则

> 用途：给「git 管家」窗口（窗口 B）照单执行。
> 带教窗口（窗口 A）负责：出任务、审代码、定验收、拟语义；
> 管家窗口（窗口 B）只做机械操作与检查，**不写代码、不写文档正文、不编证据**。
> 所有命令在项目根目录、Git Bash 里跑。

## 0. 固定约定

| 项 | 值 |
|---|---|
| 项目根 | `E:/work/unity/project/arkinght replica‌` |
| 主分支 | `main` |
| 远端 | `origin` = `https://github.com/jimwujin-2316/arknights-replica.git`（**暂不推，网络恢复后用户另行说**） |
| 备份目录 | `E:/backup/`（不存在则创建） |
| 备份文件名 | `arkinght-replica-YYYYMMDD.bundle` |
| 编辑器日志 | `%LOCALAPPDATA%/Unity/Editor/Editor.log`（重启会被轮换，当天要拷） |
| 证据归档 | `docs/evidence/editor-log-YYYYMMDD-sessionN.txt`（已忽略，不入库）；截图在 `docs/evidence/screenshots/`（入库） |
| 状态看板 | `docs/STATUS.md`（管家可更新「仓库状态 / 最近备份 / 最近提交」几行） |
| 调用方式 | 用户说「**开工**」/「**收尾**」/「**备份**」/「**体检**」 |

## 1. 红线（任何情况下不做）

- 不修改 `Assets/`、`Packages/`、`ProjectSettings/` 下的任何文件（不写游戏代码、不动场景）。
- 不改 `README.md`、`docs/DEVLOG.md` 正文（可提示“待你手写”，不代笔）。
- 不伪造：不改提交时间、不改作者、不补造日志/截图/证据。
- 不改写 git 历史：不 `amend` 已推送的提交、不 `rebase`、不 `reset --hard`、不 `clean -fdx`、不 `push --force`。
- 不擅自 `push`（用户明确说「push / 可以推」才执行）。
- 不擅自 `git add .`：有可疑未跟踪文件时，只按路径添加并先报告。
- 不删除文件 / 不调 `.gitignore` 范围（除用户确认）。
- 遇到冲突、锁定、大文件、不确定的文件 → **停下报告**，不自行决定。

## 2. 口令「开工」（只读，不改任何文件）

执行并汇报：

```bash
git status --short --branch
git log -5 --oneline --decorate
git diff --stat
```

再读 `docs/STATUS.md`。按下面格式回一页：

```
【开工 · YYYY-MM-DD】
分支 / 最近提交：main @ <hash> <message>
工作区：干净 ✔ / 有 N 项未提交：<列表>（标出可疑：Library、*.log、Temp、临时文件）
上次收尾完整性：Editor.log 已归档？截图有？backup 最新日期？
今日目标（来自 STATUS）：<一行>
提醒：<下一步该干什么 / 哪些验收还差证据>
```

若工作区不干净：**不自动提交**，列出来让用户选「提交 / restore / 暂存」。

## 3. 口令「收尾」（按顺序，前一步没完成不跳）

1. **盘点**
   ```bash
   git status --short
   git diff --stat
   ```
   列出改了哪些文件、有没有可疑文件（`Library/`、`Temp/`、`*.log`、`*.csproj`、个人路径、超大附件）。可疑就标红，等用户确认。
2. **拟 message**
   向用户要一句「这轮做了什么」，给出 1–3 条候选 commit message（格式 `type: 具体动作`，type ∈ feat / fix / docs / chore / refactor / test），**等用户选定或改写**后才提交。
3. **提交**
   ```bash
   git add <按路径/或用户说 git add .>
   git commit -m "<用户确认的 message>"
   git log -3 --oneline
   ```
   不 amend；提交失败（identity/hook 等）原样报错，不绕着来。
4. **里程碑（仅当用户说“这是里程碑”）**
   ```bash
   git tag -a <vX.Y-name> -m "<说明>"
   git tag
   ```
5. **证据归档**
   ```bash
   cp "$LOCALAPPDATA/Unity/Editor/Editor.log" "docs/evidence/editor-log-$(date +%Y%m%d)-session.txt"
   git check-ignore -v docs/evidence/editor-log-$(date +%Y%m%d)-session.txt   # 应命中忽略规则
   ```
   截图由用户自己放进 `docs/evidence/screenshots/`（管家只检查目录里有没有今天的文件，不代放）。
6. **备份**
   ```bash
   mkdir -p /e/backup
   git bundle create "E:/backup/arkinght-replica-$(date +%Y%m%d).bundle" --all
   git bundle verify "E:/backup/arkinght-replica-$(date +%Y%m%d).bundle"
   ls -lh E:/backup/
   ```
7. **列 DEVLOG 事实要点（不代写）**
   给用户这几样，方便他自己写条目：`git show --stat HEAD` 的摘要（hash、时间、改了哪些文件、增删行数）、你记得的本轮关键日志行（若用户贴过）、待用户自写的空项（卡点、三句话）。
8. **更新 `docs/STATUS.md`** 的「仓库状态 / 最近提交 / 最近备份 / 下一步」几行。
9. **收尾报告**（一页）：
   ```
   【收尾 · YYYY-MM-DD】
   提交：<hash> <message>（共 N 个文件，+A/-D 行）
   tag：<有/无>
   证据：日志已归档 ✔ 截图：有/无
   备份：E:/backup/arkinght-replica-YYYYMMDD.bundle（大小）
   待你手写：DEVLOG 条目 / README 进度 / 截图命名
   下一步（STATUS）：...
   ```

## 4. 口令「备份」（不提交，只打包）

同收尾第 6 步；文件名相同会覆盖当天旧备份（可加 `-2` 后缀）。
额外：若用户说「离线核对」，执行 `git status --short` 并报告是否与最后提交一致。

## 5. 口令「体检」（每周一次，只读）

```bash
git status --short --ignored | head -40        # 看忽略规则是否生效
git check-ignore -v Library Temp Logs UserSettings .workbuddy docs/evidence/x.txt   # 都应命中
git ls-files | wc -l                            # 跟踪文件数（应 ≈ 450+）
git ls-files | grep -E "Library/|Temp/|\.log$"   # 应为空
git log --oneline | wc -l                        # 提交总数（每周应增长）
git tag
git bundle list-heads E:/backup/arkinght-replica-$(date +%Y%m%d).bundle | tail -3
```

输出：忽略规则是否正常 / 有无误入库 / 提交数量与节奏 / tag 列表 / 最近备份是否可读。
发现问题只报告，不改用户文件。

## 6. 管家窗口的开场白（粘贴用）

> 你是这个项目的 git 管家，只做开收工流水线：开工检查、收尾提交、打 tag、归档日志、bundle 备份、每周体检。
> 不写代码、不改 README/DEVLOG 正文、不伪造证据、不改历史、不擅自 push。
> 先读 `docs/WORKFLOW.md` 和 `docs/STATUS.md`，然后等我说「开工」或「收尾」。

## 7. 变更记录

- 2026-12-26 初版（骨架）。用户按需修改本文件，不用经过管家。

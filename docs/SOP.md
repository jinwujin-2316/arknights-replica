# 开发 SOP 检查清单（每次开工照做）

> 命令全部在**项目根目录打开 Git Bash** 运行（不要用 CMD）。
> 原则：一小步一提交；不攒着；不留未提交改动开始下一件事。

---

## 一、每次写功能

### 1. 开工前
- [ ] 确认工作区干净（没有上一步没提交完的改动）
```bash
git status
```
- 看到 `nothing to commit, working tree clean` 才开工。
- 如果不是干净的：先提交，或 `git restore .` 丢弃未提交改动。

### 2. 开发与自测
- [ ] 改代码
- [ ] Unity 运行测试，看 Console / 截图
- [ ] 确认没报错、功能符合预期

### 3. 提交前检查
- [ ] 看一眼改了哪些文件，确认没有误改场景/配置
```bash
git diff --stat
```

### 4. 提交（1 分钟）
- [ ] 暂存 + 提交
```bash
git add .
git commit -m "feat: 敌人增加 maxHp/currentHp 和 TakeDamage 接口"
```
- [ ] 确认提交成功
```bash
git log --oneline -3
```

### 提交信息规矩
- 格式：`类型: 具体做了什么/为什么`
- 常用类型：
  - `feat:` 新功能
  - `fix:` 修 bug
  - `docs:` 文档/日志/截图
  - `chore:` 杂项配置
- ❌ 禁止写：`更新`、`111`、`改好了`

### 改坏了怎么办（还没 commit）
- [ ] 一键回到上次提交的干净状态：
```bash
git restore .
```

---

## 二、每天收尾（约 2 分钟）

### 1. 写开发日志
- [ ] 在 `docs/DEVLOG.md` 追加当天一条：
  - 目标：今天要做什么
  - 卡住：报错/现象/原因
  - 修复：怎么改的
  - 验证：Console 时间 / 截图文件名

### 2. 归档当天 Editor 日志（只存本地，已被 ignore）
- [ ] 复制日志到 evidence：
```bash
cp "$LOCALAPPDATA/Unity/Editor/Editor.log" "docs/evidence/editor-log-$(date +%Y%m%d)-session.txt"
```

### 3. 保存截图
- [ ] 截图放进 `docs/evidence/screenshots/`
- [ ] 文件名带日期和场景，例如：`1226-1629-gameover.png`
- [ ] 检查画面里没有露出隐私路径/用户名

### 4. 提交文档与截图
- [ ] 提交：
```bash
git add docs
git commit -m "docs: 12-26 开发日志与截图"
```

### 5. 里程碑打 tag（完成 L2/L3 等节点时）
- [ ] 打标签：
```bash
git tag -a v0.2-l2 -m "L2 可玩 Demo：HUD + 失败/重开"
git log --oneline --decorate
```
- 以后 L3 用 `v0.3-l3`，以此类推。

### 6. 防丢备份（建议每天一次）
- [ ] 打包全部 Git 历史到备份盘/网盘：
```bash
git bundle create "E:/backup/arknights-replica-$(date +%Y%m%d).bundle" --all
```
- 没有 E 盘就换成自己的 U 盘/网盘目录。
- 或者：把 `Assets/`、`Packages/`、`ProjectSettings/`、`docs/`、`.gitignore`、`.git` 压缩一份放网盘（**不要带 `Library/`**）。

---

## 三、一句话流程

> 开工 `git status` → 改代码自测 → `git diff --stat` → `git add . && git commit -m "feat/fix/docs: 具体内容"` → 每天收尾写 DEVLOG、拷日志、存截图、提交 docs、必要时打 tag、打包备份。
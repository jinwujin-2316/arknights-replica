# 开发日志（DEVLOG）

> 用途：留下真实的过程证据——时间、卡点、修复、验证。
> 原则：**只写真实发生过的事**；前期没记录的就注明“补记”，不要编造时间线。
> 每条控制在 10 行内，重点写“为什么”和“怎么验证”，而不是“写了什么功能”。

## 项目一句话

明日方舟式塔防复刻：Unity 3D 表现（正交俯视固定机位）+ 自主编写的战斗逻辑。
目标：稳 L3、冲 L4；面向游戏客户端实习岗位。

## 开发方式声明

- 代码、场景搭建、设计决策：本人完成。
- AI 参与方式：答疑、提问式 review、概念讲解（不直接产出项目代码），函数查询。
- 外部资料：官方文档，中文社区文章与ai搜索函数名。

## 证据索引

| 证据 | 位置 | 说明 |
|---|---|---|
| Unity 编辑器日志 | `docs/evidence/editor-log-2026-12-26-session1.txt` | 2026-12-26 11:22 起的会话（含报错与逐次修复） |
| Unity 编辑器日志 | `docs/evidence/editor-log-2026-12-26-session2.txt` | 2026-12-26 14:31 起的会话 |
| 关键截图 / Console 导出 | `docs/evidence/screenshots/` | 命名：`MMDD-HHMM-场景.png`，例：`1226-1629-gameover.png` |

> 以后每次里程碑：Console 右上角菜单 Export（或 Copy）存一份，截图存一份。

## 当前进度（对 L1–L5 尺子）

- [x] L1 练手玩具：部署闭环（点击 → 射线 → 命中 Ground 层 → 扣费 → 生成占位体）
- [x] L1.5：敌人沿路径移动、到达扣防线、归零失败（12-26）
- [x] L2 可玩 Demo：HUD（防线/费用/敌人数）、GAME OVER、按 R 重开（12-26）
- [ ] 任务 4：干员攻击闭环（敌人 HP、索敌、击杀出口）
- [ ] 平衡未调、射程复刻原游戏 4×3 模板
- [ ] L3：配置表驱动 + 状态机 + 事件解耦 + README + 测试
- [ ] L4：一项技术亮点

## 里程碑索引（自己填）

| 日期 | 阶段 | 一句话成果 | commit | 证据文件 | 卡点关键词 |
|---|---|---|---|---|---|
| 12-25 | L1 前 | 场景搭建：正交相机 (0,10,-7) rot(55,0,0) size 6；12×8 地面 | | session? | 相机原地转向，Cube 在画面外 |
| 12-25 | L1 | 部署闭环 + 费用/拒绝/未命中 | | | 编译错误、out 参数、GetComponent |
| 12-26 | L1.5 | 敌人路径 + 到达扣防线 + 失败 | | | Instantiate 返回值、模板 vs 克隆体 |
| 12-26 | L2 | HUD / GAME OVER / R 重开 | | | UI 刷新被早退、字段改名断引用 |
| 12-26 | 任务 4 | 干员攻击（待补） | | | |

## 条目模板（每完成一个任务复制一份）
```
### 2026-12-26 任务名（目标等级：L?）
**目标**：（一句话）
**做了什么**：
**卡在哪 & 怎么修**：
- 现象：
- 原因：
- 修法：
**验证证据**：
- Console：`…`（截图/导出文件名）
- 画面：
**讲得清的三句话**：
1. 
2. 
3. 
**下次要注意**：
- 
```
## 示例条目
```
### 2026-12-25 场景搭建：正交相机 (0,10,-7) rot(55,0,0) size 6；12×8 地面

**卡在哪**：不知道有正交相机
**原因**：h不知道有正交相机
**修法**：再网络上搜索，知道有正交相机这个模式
**下次要注意**：多搜，多找，多背
```

```
### 2026-12-25 部署贴地与半埋修正

**卡在哪**：生成出来的 Cube 只露上半截。
**原因**：hit.point 在地面 y=0，Cube 的 pivot 在几何中心，直接 Instantiate 中心就落在 y=0。
**修法**：先试了改 prefab 根节点 y=0.4 —— 无效：带 position 的 Instantiate 会覆盖根位置。
         最终走“根在脚底”思路 + 代码加 halfHeight=0.4。
**验证**：部署日志 y 变成 0.40，Cube 完整露出地面。
```

```
### 2026-12-26 敌人路径（目标等级：L1.5）
**目标**：设置敌人走动路径
**做了什么**：创建了EnemyMover.cs，设置敌人走动的坐标集合path[]，
**卡在哪 & 怎么修**：卡在了EnemyMover向DeployManager传输信号
- 现象：点击生成按键space，无法生成敌人
- 原因：直接使用函数，未赋予函数。
- 修法：赋予函数
**下次要注意**：原有代码需要尝试赋值使用。
- 
```

## 正式开发记录（以上条例为回忆填写）

### 2026-12-26 任务4：干员会打人了——敌人有生命值，攻防闭环（目标等级：L2）
**目标**：1.1实现攻防闭环——干员按射程/攻速自动索敌并造成伤害，敌人具备生命值、归零死亡，与“漏怪”形成两个独立结算出口。
**思路**：按照明日方舟的攻击方式，需要：
1、先生成制作一个网格层，把地图变成一个个的正方形格子，
2.然后标准化干员的摆放位置。
3、标准化之后，再设置干员的朝向，然后是攻击范围，
4、再然后是敌人的生成模版，
5、再然后是敌人和干员交互（相互攻击）
**卡在哪（问题）**：思路是按照明日方舟的现有模式去直接复现的，但先前制作的干员和敌人生成没有网格化，需要后退(?)进度制作。所以任务目标暂时变更为：标准网格化
#### 参考搜索：
1、鹰角网络黄一峰、海猫：《明日方舟》如何实现3D和2D结合？http://www.gamelook.com.cn/2020/11/404461/
2、鹰角网络的曲折开发前行之路-《明日方舟》中3D和2D结合方案https://www.gameres.com/877091.html#1
3、Unity塔防RTS网格建造系统：从坐标转换到放置判定的完整实现
https://blog.csdn.net/weixin_33976326/article/details/169722524?ops_request_misc=elastic_search_misc&request_id=a42dd8cf2aa191462e2780da41849972&biz_id=0&utm_medium=distribute.pc_search_result.none-task-blog-2~all~ElasticSearch~search_v2-28-169722524-null-null.142%5ev102%5epc_search_result_base2&utm_term=unity%E7%BD%91%E6%A0%BC%E6%94%BE%E7%BD%AE%E6%96%B9%E5%9D%97%E4%BD%93
4、Unity网格放置系统：2D3D通用的高性能空间抽象层设计
原文链接：https://blog.csdn.net/weixin_30405507/article/details/161280646
5、https://discussions.unity.com/t/3d-tilemap/121545?filter=activity#1

#### 参考摘要1：(参考搜索的12)
**问题一**：“我们场景和摄像机，摄像机并不是垂直于场景，它实际上和场景的X、Y平面呈一个60度夹角的关系，而角色，因为我们要展现角色，肯定是对着场景，对着摄像机，它是垂直于场景的方向的，通过简单的几何关系可以得出场景的X、Y平面和角色的夹角实际上是30度，也就是说我们的角色并不是站在场景上，而是斜躺在场景上，或者说是躺在场景上。”
**确定点**：确定的地图倾角（与相机成60度）和干员倾角（干员需要垂直于摄像头，与场景倾角30度），且在演示图中不是正切视角，需要再次确认。
**参考内的解决思路**：让角色需要看起来垂直于摄像机，但实际上垂直于场景的。把深度进行一个调整，在Unity当中摆位或者是在场景当中的位置和着色，它的角色都是垂直于摄像机的，也就是躺在场景上的。而在Vertex Shader最后我们会把深度从刚刚那个空间变换到垂直于场景的空间，这样以来对于深度测试和深度写入来说就好像角色是垂直于场景上。
**问题二**：Lightmap不一致的问题
**问题三**：我们如何融合3D场景2D角色的渲染表现
**参考内的解决思路**：首先第一个是我们会对每个主题的场景定义一套作用于所有单位、所有角色的tint color，使其着色和场景氛围更接近。也就是说我们每个场景里面角色的渲染其实略微有些区别，而这个区别的tint color是由我们美术工作人员做配置。第二点，通过美术处理能够调整3D场景、2D角色，包括整个特效的整体氛围和色调，使它更加融洽。
我们也会除了刚才的tint color之外提供一些后处理的选项，包括color grading和Bloom等等，让美术工作人员能通过他们的努力使我们整个场景3D和2D更加协调。未来我们也会探索更多的方式融合这一特殊的画面表现。
《明日方舟》3D和2D结合的方案我们首先使用了PBR的渲染和工作流去处理这个3D模型的场景。然后对于2D的角色，我们使用Spinn的骨骼化软件，使用unlit的shader去处理。
#### 参考摘要2：（参考搜索3）
1.不用 Unity 的 Grid 组件直接开干
2.一般用一维数组加索引换算，地图宽 width 、高 height ，坐标 (x, y) 对应 index = y * width + x 
3.一个格子能不能放，要同时满足：在边界内、地形可建造、没有被占用、不封死路径。前三个是 O(1) 查表，第四个是 O(格子数) 的连通性检查。为了性能，连通性检查不要每次鼠标移动都跑，只在「其他三个条件都通过」之后再跑，而且可以缓存上一次的结果。
4.格子高亮之外，还要有一个建筑本体的幽灵预览，让玩家看到放下去长什么样。做法是把建筑预制体实例化一份，把所有 Renderer 的材质换成半透明版本，禁用所有碰撞体和脚本。旋转时同步旋转这个幽灵。
#### 参考摘要3：（参考搜索4）
**第一部分**：
|步骤	|操作	|耗时	|关键控制点|
|1. 预检测（Pre-Detect）	|检查鼠标是否在UI上、是否按住Ctrl等修饰键	|<0.01ms	|避免后续所有计算|
|2. 空间映射（Space Mapping）	|将鼠标屏幕坐标→视锥体近/远平面点→求交于网格平面	|0.05ms	|用 Camera.ViewportToWorldPoint 替代 ScreenPointToRay ，减少射线计算|
|3. 格子定位（Cell Locating）	|WorldToGrid 计算逻辑坐标，查 Dictionary 获取 GridCell	|0.02ms|	结果缓存到 _lastHoveredCell ，避免Update中重复计算
|4. 合法性校验（Validation）	|检查 cell.state != Blocked 、 !cell.isOccupied 、 prefab.size <= cell.availableSpace	|0.03ms|	availableSpace 是 GridCell 属性，记录剩余可占体积（如2x1格子放1x1沙发后剩1x1）|
|5. 预览渲染（Preview Render）	|实例化预览Prefab（无Collider、无物理），设置半透明材质	|0.1ms|	预览Prefab提前 Resources.Load 并 Instantiate 一次，后续 SetActive(true/false) 复用|
|6. 确认提交（Commit）	|Input.GetMouseButtonUp(0) 时，才执行 Instantiate 真实物体	|0.5ms|	真实物体带完整Collider、脚本、动画，此时才生成|
|7. 状态同步（Sync State）	|更新 GridCell.items 、广播 OnCellChanged 事件、刷新UI计数器	|0.05ms|	用 UnityEvent<GridCell> 而非 SendMessage ，避免反射开销|
**第二部分**:
5.1 必须手写的5个核心类（附关键代码段）
GridSpace.cs ：世界原点与格子尺寸的权威来源，必须挂载到空GameObject上，且场景中唯一。
GridManager.cs ：格子数据的管家， Dictionary 必须用 [SerializeField] private Dictionary<Vector3Int, GridCell> _activeCells; 并配合 OnEnable/OnDisable 做持久化。
PlacementController.cs ：输入中枢，必须监听 InputSystem 的 InputAction ，而非 Input.GetKey ，为后续手柄/VR支持留接口。
ValidationRules.cs ：校验规则集，用ScriptableObject配置，支持热更。
lantGrowthSystem.cs ：生长引擎，必须用 DontDestroyOnLoad ，确保跨场景植物继续生长。
5.2 可以复用的3个资产（强烈推荐）
GridCellPreview.prefab ：预览用空物体，带 GridCellPreviewRenderer 脚本，控制材质透明度和缩放。
PlacementUI.prefab ：UI面板，含物品选择栏、旋转按钮、数量输入框，用 UI Toolkit 开发，响应式布局。
GridDebugDrawer.cs ：编辑器扩展， OnSceneGUI 中绘制格子边框和状态标签，调试时打开，发布时自动剔除。
5.3 新手必踩的7个坑（血泪总结）
坑： GridSpace.worldOrigin 设在(0,0,0)，结果格子全在负坐标区， Dictionary 哈希冲突激增
→ 解决： worldOrigin 设为场景中心，或 gridSize 为奇数时， worldOrigin = new Vector3(-(gridSize.x-1)/2f * cellSize.x, 0, -(gridSize.z-1)/2f * cellSize.z) 。
坑： GridCell 用class而非struct，导致 Dictionary 中值类型复制，修改不生效
→ 解决：严格用 struct ，且所有字段 public ，避免封装带来的间接访问。
坑：种植系统用 InvokeRepeating 更新生长，场景卸载后 Invoke 残留，报NullReference
→ 解决： PlantGrowthSystem 用 Coroutine ， StopAllCoroutines() 在 OnDisable 中调用。
坑：建造系统扫描邻居时，用 GetNeighbors 获取8方向，但3D中漏掉上下层（Y±1）
→ 解决： GetNeighbors 必须传入 includeY: true ，或手写6方向循环（X±1,Y±1,Z±1）。
坑：预览物体用 Instantiate 每帧创建，1000帧后内存暴涨，Profiler显示 MonoBehaviour 实例数破万
→ 解决：预览物体池化， ObjectPool<PreviewInstance> 管理， Get/Release 复用。
坑： GridManager 未做线程安全，多人联机时 Dictionary 并发修改崩溃
→ 解决：单机项目忽略；联机项目改用 ConcurrentDictionary ，或所有格子操作走主线程 MainThreadDispatcher 。
坑： ItemData ScriptableObject中 size 字段设为(0,0,0)， CanPlaceAt 除零异常
→ 解决： ItemData 的 OnValidate 中强制校验：

### 实际任务及完成
```
生成坐标时发现格子默认(0,0,0)启动，地图一块用的方位是零点居中的，进行了调整。
GridMap负责格子和世界坐标的切换，system负责实际生成
DelpoyManager添加了GridMap的坐标系统，固定了部署后的位置，同时修复了部署后会重叠的问题
依旧存在的问题：敌人的坐标修改失败，疑似是缓存在unity的数据影响了。
————2026.12.17  12:20
```
```
上一个的问题是敌人占位符上Inspector中的path忘记改了。经典犯傻。
网格化后，移动地图没有跟随，已优化成可以直接跟随的
拒绝边界写清楚了
在gridMap中新增了高度计算，为未来高台建立留个空间。
————2026.12.27   17:35

```
```
做完了基础的伤害系统，干员能攻击敌人了，敌人也能正常死亡和清除了。
昨天晚上的干的话好像没保存上，做完把敌人的受伤做出来了，但是没有做干员的出伤。导致没法验证做成功了吗。
今天做完了干员的索敌，和出伤部分，敌人的被击杀也完成了。
出现的问题有：1、没注解导致忘了是干啥的
2、要找离蓝门最近的敌人的索敌代码，结果找了个离自己最近的代码。
3、改索敌后，GetRemainingDistance写完之后忘记接到索敌里面了，结果还是离自身最近的。
4、索敌系统只想到了搜索敌人加入列表，没想过敌人死亡后从列表放出俩。
5、死亡条件等转换条件经常有疏漏。
6、干活的时候别想着减肥。
————2026.12.28  19:12
```
```
参数抽出做成配置文件，比较简单。抽出了干员和敌人的参数。做了两个配置文件，可能是是我分别只有一个模版的原因。
出现的问题：public float speed = 1;用[SerializeField]private时会弹出保护限制提示，为什么干员那边就不会？
答：public float Speed => speed;忘记公开这步公开的步骤了。
出现的问题：Enemy_Basic 为什么塞不进 EnemyCube？
答：因为应该建TD/EnemyData，我先建了OperatorData，后写的代码，不匹配。
```
```
制作临时切换功能时，把outcast也放进干员参数里了，DeployManager里不会取用了，一直在null
出现的问题：清空 operatorPrefabs[1] 再按 Q 会怎样？CutOperator 只挡了 Length == 0，operatorPrefabs[currentIndex].name 前面没有判空？
答：会报错，只有要调成舟的部署方式。
被问了数值崩坏的问题
答：优先保证配置驱动与系统可扩展，数值平衡列入后续迭代。
出现的问题：数据隔离实验当成了数值平衡测试
答：别和ai专家爆炸。
```
```
任务九提取状态机完成，任务七是抽模版，任务八是第二个干员类型和部署切换。
任务九提取出了游戏中和三个结束状态。
任务九时出现的问题：提取结束后，之前的RefreshUI和GameOverCome(游戏结束判定)，还沿用了血量判定，RefreshUI应该按照状态切换给出UI而不是自己进行血量判定。
面试的问题：为什么是枚举，不是 bool isWin / bool isLose？
答：加一个状态只改一处、取值天然互斥；布尔方案每加一个状态，各处的判断组合数就翻倍，isWin && isLose 这种非法组合你根本拦不住
2026.2.29  15:18（中午忘了，下午开工补上的）
```
```
面试筛 L3 看的是配置表/状态机/事件/测试四件套与可读文档。(即任务六到十一/12)
下午开始制作事件耦合（广播、订阅）
下午四点，模拟专家用的ds模型突然暴毙了，飞来横祸这一块。虽然一时半会用不到他检查，希望能在我做完之前修好吧。
事件耦合完成，暂时使用了静态事件抽出了state，之后需要学习用事件的生命周期交给具体的 Manager 实例来管理，而不是用静态类。
制作了快照用来保险。
OnDestroy//销毁时
```
``新知识：测试创建
测试是用“可重复、可自动判断的代码”，去锁住被测代码的“契约（行为）”
测试不是“证明代码没错”，而是把“它应该怎样表现”写成可重复执行的断言，让以后每次改动都能立刻知道有没有碰坏东西。​ 
1、在 Assets/Scripts/中，Create → Assembly Definition, Assembly Definition创建为 TD.Runtime。在 References 这一栏，点右下角 +，依次添加这三个：Unity.InputSystem,Unity.TextMeshPro,UnityEngine.UI
2、 Window → General → Test Runner，找EditMode点Create EditMode Test Assembly Folder 按钮。生成.asmdaf。
3、选中这个测试的 .asmdef 文件，看 Inspector，找到 Assembly Definition References，点 +，把 TD.Runtime 勾上。这一步不做，测试就找不到你的游戏代码。
测试的价值不在于“代码跑一遍是绿的”，而在于“如果实现写错了，它会不会变红”

```

## 面试问答池（把每轮“讲得清”的答案攒进来）

- Q：为什么选正交相机、俯角 55°？
  A：选择正交因为做的项目是固定机位，可以先固定相机再反推世界大小，不需要和正常3d游戏一样移动，倾斜55度是因为更符合俯视自然视角，遮挡比45度少，看的立体性比65度高。
- Q：为什么用 `sqrMagnitude` / 阈值而不是 `==` 判到达？
  A：
- Q：两个脚本之间怎么通信？prefab 为什么不能引用场景对象？
  A：
- Q：`Time.timeScale = 0` 的代价？换成状态门控怎么做？
  A：
- Q：HUD 的“敌人数 x/y”指标是什么含义？为什么这样定义？
  A："敌人数" + DeadEnemyNum + "/" + AllenemyNum;

  - Q：为什么很多人不推荐在 Unity 里大量使用静态事件？
    A:1、直击痛点（生命周期不匹配）：
“不推荐的核心原因是静态事件的生命周期与 MonoBehaviour 不匹配。静态委托会跨越场景一直存活，如果 UI 或逻辑脚本在销毁时没有严格执行 -= 退订，就会形成‘僵尸委托’，下次广播时会直接抛出 MissingReferenceException。”
2、结合实际场景（体现经验）：
“特别是在做‘不重载场景直接重开’或者‘热重载脚本’时，静态委托链要么残留旧引用导致逻辑执行两遍，要么被重置导致界面静默失效。”
3、给出解决方案（体现工程能力）：
“所以，如果要用静态事件，必须严格遵守两条规范：第一，必须在 OnEnable 订阅、OnDisable 退订，成对出现；第二，要在静态类中提供一个显式的 Clear() 方法，在切场景或重开游戏时作为兜底强制清空。当然，更彻底的做法是使用依赖注入（DI）或者实例级别的事件，把事件的生命周期交给具体的 Manager 实例来管理，而不是用静态类。”
不仅要知道怎么用，还知道它的底层机制、潜在风险以及工业级的解决方案。
会跨场景残留，必须自己管理生命周期

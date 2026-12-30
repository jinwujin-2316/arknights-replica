using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DeployManager : MonoBehaviour
{
    [Header("Cast")]
    [SerializeField] private int firstCast = 10;
    private int currentCast = 0;


    [Header("Operator")]
    [SerializeField] private GameObject[] operatorPrefabs = new GameObject[2];
    [SerializeField] private int currentIndex;          

    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float halfHeight = 0.4f;
    [SerializeField] private OperatorDirection pendingDirection = OperatorDirection.Right;


    [Header("Blood and Enemy")]
    [SerializeField] private int levelBlood = 3;
    [SerializeField] private int blood = 3;
    [SerializeField] private EnemyMover enemyMover;
    private int totalEnemy = 0;
    private int DeadEnemyNum = 0;
    private int ArrivedEnemyNum = 0;
    private int KilledEnemyNum = 0;
    public List<EnemyMover> EnemyObject = new List<EnemyMover>();   //存放场上敌人实体的


    [Header("UI")]
    [SerializeField] private GridSystem gridSystem;

    [Header("Refs")]
    [SerializeField] private Camera mainCam;   // 放到 [Header("Refs")] 区块


    [Header("State")]
    private GameState state = GameState.Playing;
    public GameState State => state;




    private void OnDestroy()
    {
        //销毁时
        GameEvents.ClearAllEvents();
    }
    void Awake()
    {
        if (mainCam == null) mainCam = Camera.main;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
          blood = levelBlood;
        GameEvents.BloodChanged(blood);
          currentCast = firstCast;
        GameEvents.CostChanged(currentCast);

        GameEvents.EnemyNumberChanged(ArrivedEnemyNum, KilledEnemyNum, totalEnemy);
        GameEvents.GameStateChanged(state);

    }

    // Update is called once per frame
    void Update()
    {

        CreateEnemy();           //按空格创建敌人
        ReNew();                //按R重新开始
        HandleDirectionInput(); //按1234转向

        CutOperator();          //切换角色


        Deploy();               //部署干员
        

        

    }
    //点击
    public void ReNew()
    {
        //点击R重新开始游戏
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            //先获取当前活动场景的构建索引，再重载它
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
            Debug.Log("重新开始成功");

        }
    }

    public void CreateEnemy()
    {
        //点击空格生成敌人
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (state != GameState.Playing) return;

            EnemyMover newEnemy = Instantiate(enemyMover, enemyMover.path[0], Quaternion.identity);
            newEnemy.SetManager(this);
            EnemyObject.Add(newEnemy);
            Debug.Log("生成敌人");
            totalEnemy += 1;
            GameEvents.EnemyNumberChanged(ArrivedEnemyNum, KilledEnemyNum, totalEnemy);

        }
    }



    //鼠标点击部署
    public void Deploy()
    {
        if(state != GameState.Playing) return;
        //点击鼠标左键
        if (Mouse.current == null) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        //UI屏蔽
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(-1)) return;

        //鼠标屏幕坐标 = 从输入系统读
        //射线 = 主相机.从屏幕点生成射线(鼠标屏幕坐标)
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCam.ScreenPointToRay(mousePosition);

        //没点到地面返回
        if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, groundMask))
        {
            Debug.Log("未命中地面");
            return;
        }

        //地面格子制作（世界点→格子）
        GridMap map = gridSystem.Map;
        Vector2Int cell = map.WorldToCell(hit.point);
        Vector3 cellCenter = map.CellToWorld(cell);


        //点击地面后输出的内容
        //Vector3 hitPoint = hit.point;
        //Vector3 spawnPos = new Vector3(cellCenter.x, hitPoint.y, cellCenter.z) + Vector3.up * halfHeight;
        Vector3 spawnPos = cellCenter + Vector3.up * halfHeight;

        if (!map.InBounds(cell))
        {
            Debug.Log($"格子{cell}超出地图");
            return;
        }



        GameObject prefab = operatorPrefabs[currentIndex];
        if (prefab == null) { Debug.Log("未拿到蓝图");return; }

        OperatorUnit template = prefab.GetComponent<OperatorUnit>();
        if (template == null || template.Data == null) { Debug.Log("该 prefab 没挂 OperatorUnit 或没绑 OperatorData"); return; }
        int cost = template.Data.OutCast;


        //该格子被占用了
        var tile = map.GetTile(cell);
        if (tile != TileState.Empty)
        {
            string reason = tile switch
            {
                TileState.Occupied => "已有干员占用",
                TileState.Path => "是怪物路径",   //没人用Path
                TileState.Blocked => "地形障碍",
                _ => "不可建造"

            };
            Debug.Log($"格子{cell}{reason}");
            return;   //  占用，不能放
        }

        if (currentCast < cost)
        {
            Debug.Log("费用不足");
            return;
        }

        if (operatorPrefabs == null || operatorPrefabs.Length == 0 || operatorPrefabs[currentIndex] == null)
        {
            Debug.LogError("当前没有可生成的干员预制体，请检查 Inspector 赋值！", this);
            return;
        }

        GameObject go = Instantiate(operatorPrefabs[currentIndex], spawnPos, Quaternion.identity);
        OperatorUnit unit = go.GetComponent<OperatorUnit>();
        if (unit != null)
        {
            unit.Init(gridSystem, pendingDirection, this);
        }
        map.SetTile(cell, TileState.Occupied);

        currentCast -= cost;
        GameEvents.CostChanged(currentCast);
        Debug.Log($"部署成功: {spawnPos}，当前费用:{currentCast}");

    }

    //按键测试（转向按键测试)
    private void HandleDirectionInput()
    {
        if (state != GameState.Playing) return;
        if (Keyboard.current == null) return;
        if (Keyboard.current.digit1Key.wasPressedThisFrame) pendingDirection = OperatorDirection.Right;
        if (Keyboard.current.digit2Key.wasPressedThisFrame) pendingDirection = OperatorDirection.Up;
        if (Keyboard.current.digit3Key.wasPressedThisFrame) pendingDirection = OperatorDirection.Left;
        if (Keyboard.current.digit4Key.wasPressedThisFrame) pendingDirection = OperatorDirection.Down;
    }

    //按键测试（切换干员）
    public void CutOperator()
    {
        if (state != GameState.Playing) return;
        if (Keyboard.current == null) return;
        if (!Keyboard.current.qKey.wasPressedThisFrame) return;
        if (operatorPrefabs == null || operatorPrefabs.Length == 0) return;

        int len = operatorPrefabs.Length;
        int next = (currentIndex + 1) % len;
        bool found = false;

        for (int step = 0; step < len; step++)
        {
            if (operatorPrefabs[next] != null)
            {
                found = true;
                break;
            }
            next = (next + 1) % len;
        }
        if (!found)
        {
            Debug.LogWarning("没有可用的 Operator");
            return;   // 不改 currentIndex
        }





        currentIndex = next;
        //currentIndex = (currentIndex + 1) % operatorPrefabs.Length;          // 0→1→0
        Debug.Log($"切换干员: {operatorPrefabs[currentIndex].name} (索引 {currentIndex})");

    }




    //状态转换（更新）
 
    public void OnEnemyReached(EnemyMover enemy)
    {
        if (!EnemyObject.Remove(enemy)) return;     //判重
        //扣血然后判定是否结束
        if (state != GameState.Playing) return;
        blood -= 1;
        GameEvents.BloodChanged(blood);
        ArrivedEnemyNum += 1;
        GameEvents.EnemyNumberChanged(ArrivedEnemyNum, KilledEnemyNum, totalEnemy);
        Debug.Log($"敌人到达，剩余生命: {blood}");

        GameOutCome();

    }


    public void OnEnemyKilled(EnemyMover enemy)
    {
        if (state != GameState.Playing) return;
        if (!EnemyObject.Remove(enemy)) return;

        KilledEnemyNum += 1;

        GameEvents.EnemyNumberChanged(ArrivedEnemyNum, KilledEnemyNum, totalEnemy);
        Debug.Log($"敌人被击杀，累计被击杀{KilledEnemyNum}");
        DeadEnemyNum = ArrivedEnemyNum + KilledEnemyNum;

       

        GameOutCome();
        
    }


    public void GameOutCome()
    {
        /*
        if (state != GameState.Playing) return;

        DeadEnemyNum = ArrivedEnemyNum + KilledEnemyNum;
        if (blood <= 0)
        {
            ChangeState(GameState.Defeat);
            Debug.Log("游戏结束");
        }
        else if (ArrivedEnemyNum == 0 && DeadEnemyNum == totalEnemy && totalEnemy != 0)
        {
            ChangeState(GameState.Victory);
            Debug.Log("游戏获胜");
        }
        else if ( DeadEnemyNum == totalEnemy && totalEnemy != 0)
        {
            ChangeState(GameState.ImperfectVictory);
            Debug.Log("不完美胜利");
        }
        */

        if (state != GameState.Playing) return;

        DeadEnemyNum = ArrivedEnemyNum + KilledEnemyNum;

        GameState next = BattleRules.DecideOutcome(
            blood: blood,
            arrived: ArrivedEnemyNum,
            killed: KilledEnemyNum,
            total: totalEnemy,
            levelBlood: levelBlood
        );

        if (next == GameState.Playing) return;

        // 保留原来的日志（可选，但行为等价）
        switch (next)
        {
            case GameState.Defeat:
                Debug.Log("游戏结束");
                break;
            case GameState.Victory:
                Debug.Log("游戏获胜");
                break;
            case GameState.ImperfectVictory:
                Debug.Log("不完美胜利");
                break;
        }

        ChangeState(next);


    }


    public void ChangeState(GameState next)
    {
        if(state != GameState.Playing) return;
        if(next == state) return;
        if(next != GameState.Victory && next !=GameState.ImperfectVictory && next != GameState.Defeat) return;

        GameState prev = state;
        state = next;
        GameEvents.GameStateChanged(state);
        Debug.Log($"状态切换：{prev}->{next}");
    }



}




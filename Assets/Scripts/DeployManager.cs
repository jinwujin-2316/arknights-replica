using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class DeployManager : MonoBehaviour
{
    [Header("Cast")]
    [SerializeField] private int fristCast = 10;
    [SerializeField] private int outCast = 3;
    private int nowCast = 0;


    [Header("zhanwei")]
    [SerializeField] private GameObject zhanweifu;
    [SerializeField] private string layer = "Ground";
    [SerializeField] private float halfHeight = 0.4f;


    [Header("Blood")]
    [SerializeField] private int blood = 3;
    private bool gameOver;
    [SerializeField] private EnemyMover enemyMover;
    private int AllenemyNum = 0;
    private int DeadEnemyNum = 0;
    private int ArrivedEnemyNum = 0;
    private int KilledEnemyNum = 0;



    [Header("xianshi")]
    [SerializeField] private TMP_Text bloodText;
    [SerializeField] private TMP_Text enemyText;
    [SerializeField] private TMP_Text castText;
    [SerializeField] private TMP_Text gameOverText;

   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
          nowCast = fristCast;
          RefreshUI();
    }

    // Update is called once per frame
    void Update()
    {

        CreateEnemy();           //按空格创建敌人
        ReNew();                //按R重新开始

        if(gameOver)return;

        //点击鼠标左键
        if (Mouse.current == null) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
        //鼠标屏幕坐标 = 从输入系统读
        //射线 = 主相机.从屏幕点生成射线(鼠标屏幕坐标)
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);

        //没点到地面返回
        if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask(layer)))
        {
            Debug.Log("未命中地面");
            return;
        }

        //点击地面后输出的内容
        Vector3 hitPoint = hit.point;
        Vector3 spawnPos = hitPoint + Vector3.up * halfHeight;
        if (nowCast < outCast)
        {
            Debug.Log("费用不足");
            return;
        }
        else
        {
            nowCast -= outCast;
            Instantiate(zhanweifu, spawnPos, Quaternion.identity);
            Debug.Log($"部署成功: {spawnPos}，当前费用:{nowCast}");
            RefreshUI();
        }

        

    }
    //点击
    public void ReNew()
    {
        //点击R重新开始游戏
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f; // 先恢复时间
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
            if (gameOver) return;
            EnemyMover newEnemy = Instantiate(enemyMover, enemyMover.path[0], Quaternion.identity);
            newEnemy.SetManager(this);
            Debug.Log("生成敌人");
            AllenemyNum += 1;
            RefreshUI();
        }
    }



    //状态转换（更新）
    private void RefreshUI()
    {
        bloodText.text = "防线：" + blood;
        castText.text = "费用：" + nowCast;
        DeadEnemyNum = ArrivedEnemyNum  + KilledEnemyNum;
        enemyText.text = "敌人数" + DeadEnemyNum + "/" + AllenemyNum;
        if (blood == 0)
        {
            gameOverText.text = "GAME  OVER";
            gameOverText.gameObject.SetActive(true);
        }
        else { gameOverText.gameObject.SetActive(false); }
    }

    public void OnEnemyReached()
    {
        //扣血然后判定是否结束
        if (gameOver) return;
        blood -= 1;
        ArrivedEnemyNum += 1;
        Debug.Log($"敌人到达，剩余生命: {blood}");
        if (blood <= 0) { gameOver = true; Debug.Log("游戏结束"); }
        GameEnd();
        RefreshUI();
    }

    public void GameEnd()
    {
        if (gameOver) { Time.timeScale = 0f; return; }
    }
}

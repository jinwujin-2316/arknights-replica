using UnityEngine;


public class EnemyMover : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private EnemyData data;
    public Vector3[] path = new Vector3[]
   {new Vector3(0.5f, 0.5f, 0.5f),
    new Vector3(5.5f, 0.5f, 0.5f),
    new Vector3(5.5f, 0.5f, 3.5f),
    new Vector3(11.5f, 0.5f, 3.5f),
    new Vector3(11.5f, 0.5f, 7.5f)};                //path是关卡的配置，不是敌人的基础配置
    private int nextIndex = 1;   // path[0] 是出生点，所以从 1 开始走
    private float distance;

    [Header("HP")]
    private int currentHp;
    private bool isDead = false;
    public bool IsDead => isDead;
    //外部链接
    private DeployManager deployManager;


    private void Start()
    {
        if (data == null)
        {
            Debug.LogWarning("未绑定 EnemyData"); return; }
            currentHp = data.MaxHp;
    }

    
    

    void Update()
    {
        if (deployManager == null|| deployManager.State != GameState.Playing) return;
        if (data == null) return;
        if (isDead) return;
        //终点判定
        bool flowControl = OnReachedEnd();
        if (!flowControl)
        {
            return;
        }
        MoveToNext();

    }


    //自己引用部分
    private bool OnReachedEnd()
    {
        if (nextIndex >= path.Length)
        {
            if (deployManager != null)
            {
                deployManager.OnEnemyReached(this);
            }
            Destroy(gameObject);
            return false;
        }
        return true;
    }


    public void TakeDamage(int dmg)
    {

        if (isDead) return;
        currentHp -= dmg;
        Debug.Log($"受到伤害{dmg}，剩余血量{currentHp}");
        if (currentHp <= 0)
        {
            isDead = true;
            if (deployManager != null) 
            { deployManager.OnEnemyKilled(this); }
            Destroy(gameObject);
        }
    }

    private void MoveToNext()
    {
        //逐帧移动
        Vector3 nextWay = path[nextIndex];
        transform.position = Vector3.MoveTowards(transform.position, nextWay, data.Speed * Time.deltaTime);

        //到达判定（下一关路径点
        distance = Vector3.Distance(transform.position, nextWay);
        if (distance < 0.05f)
        {
            nextIndex = nextIndex + 1;
        }
    }

    //外部引用部分
    public void SetManager(DeployManager m)
    {
        deployManager = m;
    }

    public float GetRemainingDistance()
    {
        if(path == null ||path.Length ==0) return 0f;
        if(isDead) return float.PositiveInfinity;
        if(nextIndex >= path.Length) return 0f;

        int start = nextIndex < 0 ? 0 : nextIndex;


        float dist = Vector3.Distance(transform.position, path[start]);
        for (int i = start; i < path.Length - 1; i++) 
            { dist += Vector3.Distance(path[i], path[i + 1]); }
        return dist;
    }

}

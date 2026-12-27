using System;
using UnityEngine;


public class EnemyMover : MonoBehaviour
{
    [Header("Enemy")]
    public Vector3[] path = new Vector3[]
   {new Vector3(0.5f, 0.5f, 0.5f),
    new Vector3(5.5f, 0.5f, 0.5f),
    new Vector3(5.5f, 0.5f, 3.5f),
    new Vector3(11.5f, 0.5f, 3.5f),
    new Vector3(11.5f, 0.5f, 7.5f)};
    [SerializeField] private float speed = 2f;
    private int nextIndex = 1;   // path[0] 是出生点，所以从 1 开始走
    private float distance;

    [Header("HP")]
    [SerializeField] int maxHp = 3;
    private int currentHp;
    private bool isDead = false;
    //外部链接
    private DeployManager deployManager;


    private void Start()
    {
        currentHp = maxHp;
    }

    public void SetManager(DeployManager m)
    {
        deployManager = m;  
    }

    public void TakeDamage(int dmg)
    {

        if (isDead) return;
        currentHp -= dmg;
        Debug.Log($"受到伤害{dmg}，剩余血量{currentHp}");
        if (currentHp <= 0)
        {
            deployManager.OnEnemyKilled();
            isDead = true;
            Destroy(gameObject);
        }
    }
    

    void Update()
    {
        if (nextIndex >= path.Length)
        {
            //通知给manger
            if(deployManager != null)
            {
                deployManager.OnEnemyReached();
            }
            Destroy(gameObject);
            return;
        }
        Vector3 nextWay = path[nextIndex];
        transform.position = Vector3.MoveTowards(transform.position, nextWay, speed * Time.deltaTime);

        distance = Vector3.Distance(transform.position, nextWay);
        if (distance < 0.05f)
        {
            nextIndex = nextIndex + 1;
        }
    
        
    }
}

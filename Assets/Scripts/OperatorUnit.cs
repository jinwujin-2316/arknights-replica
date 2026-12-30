using System.Collections.Generic;
using UnityEngine;


public enum OperatorDirection 
{
    
    Right =0 ,
    Up = 1, 
    Left = 2, 
    Down = 3
}


public class OperatorUnit : MonoBehaviour
{
    [Header("direction")]
    [SerializeField] private OperatorDirection direction = OperatorDirection.Right;
    [SerializeField] private OperatorData data;
    private float cooldown = 1f;

    public OperatorData Data => data;



    //网格系统
    private GridSystem gridSystem;
    private GridMap Map => gridSystem.Map;
    private DeployManager deployManager;
    private EnemyMover lockedTarget;
    public OperatorDirection Direction => direction;
    public void Init(GridSystem grid ,OperatorDirection dir ,DeployManager opr)
    {
        //部署时，给DeployManager调用
        gridSystem = grid;
        direction = dir;
        deployManager = opr;
        //转向
        float yAngle = 90f - (int)direction * 90f;
        transform.rotation = Quaternion.Euler(0f, yAngle, 0f);

    }


    public List<Vector2Int> GetRangeCells()
    {
        //计算是否越界
        var result = new List<Vector2Int>();                //返回格子坐标
        if (gridSystem == null || Map ==null || data == null) return result;            //空引用防御


        /*
        Vector2Int anchor = Map.WorldToCell(transform.position);        //世界坐标转换到当前格子（旋转的支点）
        int steps = ((int)direction % 4 + 4) % 4;                       //非负取整（安全保险）

        foreach (var offset in data.RangeOffsets)
        {
            //射程偏移表
            Vector2Int rotated = RotateCCW(offset, steps);//逆旋
            Vector2Int cell = anchor + rotated;             //平移至
            if(Map.InBounds(cell))                      //越界判定
              result.Add(cell);
        }
        return result;
        */

        Vector2Int anchor = Map.WorldToCell(transform.position);
        return OperatorUnitRules.CalculateRangeCells(
            anchor,
            direction,
            data.RangeOffsets,
            Map);





    }




    /*
    private static Vector2Int RotateCCW(Vector2Int v, int steps)
    {
        //逆时针旋转
        for (int i = 0; i < steps; i++)
            v = new Vector2Int(-v.y, v.x);
        return v;
    }
    */



    private void OnDrawGizmos()
    {
        //scece视图高亮显示
        if(gridSystem == null|| Map == null ||data == null) return;

        var cells = GetRangeCells();
        Gizmos.color = Color.yellow;
        foreach (var cell in cells)
        {
            Vector3 center = Map.CellToWorld(cell);
            Gizmos.DrawCube(center +Vector3.up * 0.02f, new Vector3(Map.CellSize * 0.9f, 0.05f, Map.CellSize * 0.9f));
        }
    }

    public  void Attack()
    {
        if (data == null) return;

        cooldown = data.AttackInterval;
        EnemyMover target = FindTarget();
        if (target == null) return;        // 射程内没敌人

        target.TakeDamage(data.Damage);   // 打
        
    }

    private void Awake()
    {
        if (data == null)
        {
            Debug.LogWarning($"{name}: 未绑定 OperatorData，射程/伤害将不可用", this);
        }
    }
    private void Update()
    {
        if (deployManager == null || deployManager.State != GameState.Playing) return;
        if (data == null) return;

        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;          // 冷却中

        cooldown = data.AttackInterval;
        Attack();
    }


    private EnemyMover FindTarget()
    {
        if(deployManager == null  ||gridSystem ==null) return null;
        // 1. 射程格（List<Vector2Int>）
        var rangeCells = GetRangeCells();
        if (rangeCells.Count == 0)
            {
            lockedTarget = null;
            return null;
            }

            // 用 HashSet 做 O(1) 查询；射程格很少时用 List.Contains 也行
            var rangeSet = new HashSet<Vector2Int>(rangeCells);

        if(IsTargetValid(lockedTarget, rangeSet))
            return lockedTarget;

        EnemyMover best = null;
        float bestRemain = float.PositiveInfinity;      //按剩余路程，选离开终点最近的
        Vector3 selfPos = transform.position;

        // 2. 遍历所有敌人
        foreach (var enemy in deployManager.EnemyObject)
        {
            if (!IsTargetValid(enemy,rangeSet)) continue;                    // 跳过已销毁

            float remain = enemy.GetRemainingDistance();
            // 3. 用距离平方比较，避免每帧 sqrt
            if (remain < bestRemain)
            {
                best = enemy;
                bestRemain = remain;
            }
        }
        lockedTarget = best;
        return best;
    }


    private bool IsTargetValid(EnemyMover enemy ,HashSet<Vector2Int> rangeSet)
    {
        if(enemy == null ||enemy.IsDead) return false;
        Vector2Int cell = Map.WorldToCell(enemy.transform.position);
        return rangeSet.Contains(cell);
    }



}



/*
 FindTarget():
    1. rangeCells = GetRangeCells()
    2. best = null, bestDist = 最大值
    3. foreach 敌人 in deployManager.EnemyObject:
         if 敌人 == null: continue              // 跳过已销毁
         enemyCell = Map.WorldToCell(敌人位置)
         if !rangeCells.Contains(enemyCell): continue   // 不在射程
         dist = 距离(自己, 敌人)
         if dist < bestDist: best = 敌人, bestDist = dist
    4. return best
 
 
 */
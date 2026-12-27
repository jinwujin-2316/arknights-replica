using NUnit.Framework;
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

    //攻击范围
    private static readonly Vector2Int[] baseOffsets =
    {
        new Vector2Int(0 , 0),      // 自身格
        new Vector2Int(1 , 0),      //正前方一格 
    };

    //网格系统
    private GridSystem gridSystem;
    private GridMap Map => gridSystem.Map;

    public void Init(GridSystem grid ,OperatorDirection dir)
    {
        //部署时，给DeployManager调用
        gridSystem = grid;
        direction = dir;

        float yAngle = 90f - (int)direction * 90f;
        transform.rotation = Quaternion.Euler(0f, yAngle, 0f);
    }

    public List<Vector2Int> GetRangeCells()
    {
        var result = new List<Vector2Int>();
        if (gridSystem != null || Map ==null) return result;

        Vector2Int anchor = Map.WorldToCell(transform.position);
        int steps = ((int)direction % 4 + 4) % 4;

        foreach (var offset in baseOffsets)
        {
            Vector2Int rotated = RotateCCW(offset, steps);
            Vector2Int cell = anchor + rotated;
            if(Map.InBounds(cell))
              result.Add(cell);
        }
        return result;

    }
    private static Vector2Int RotateCCW(Vector2Int v, int steps)
    {
        for (int i = 0; i < steps; i++)
            v = new Vector2Int(-v.y, v.x);
        return v;
    }

    private void OnDrawGizmos()
    {
        if(gridSystem == null|| Map == null) return;

        var cells = GetRangeCells();
        Gizmos.color = Color.yellow;
        foreach (var cell in cells)
        {
            Vector3 center = Map.CellToWorld(cell);
            Gizmos.DrawCube(center +Vector3.up * 0.02f, new Vector3(Map.CellSize * 0.9f, 0.05f, Map.CellSize * 0.9f));
        }
    }


}

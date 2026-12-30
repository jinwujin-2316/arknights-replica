using System.Collections.Generic;
using UnityEngine;

public static class OperatorUnitRules
{
    // 归一化方向步数到 0..3
    public static int NormalizeSteps(int steps)
    {
        return ((steps % 4) + 4) % 4;
    }

    // 逆时针旋转 90° * steps
    public static Vector2Int RotateCCW(Vector2Int v, int steps)
    {
        int s = NormalizeSteps(steps);
        for (int i = 0; i < s; i++)
            v = new Vector2Int(-v.y, v.x);
        return v;
    }

    // 纯函数：根据锚点、方向、偏移表、地图，计算合法射程格
    public static List<Vector2Int> CalculateRangeCells(
        Vector2Int anchor,
        OperatorDirection direction,
        IEnumerable<Vector2Int> rangeOffsets,
        GridMap map)
    {
        var result = new List<Vector2Int>();
        if (map == null || rangeOffsets == null) return result;

        int steps = NormalizeSteps((int)direction);

        foreach (var offset in rangeOffsets)
        {
            Vector2Int rotated = RotateCCW(offset, steps);
            Vector2Int cell = anchor + rotated;
            if (map.InBounds(cell))
                result.Add(cell);
        }
        return result;
    }
}
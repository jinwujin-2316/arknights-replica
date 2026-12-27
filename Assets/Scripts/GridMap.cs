using UnityEngine;

public enum TileState : byte
{
    Empty = 0,      // 可建造
    Occupied = 1,   // 已被建筑占用
    Path = 2,       // 怪物路径，禁止封堵
    Blocked = 3     // 地形障碍
}
public class GridMap
{
    public readonly int Width;
    public readonly int Height;
    public readonly float CellSize;
    private readonly TileState[] _tiles;        // 一维连续存储
    private readonly float[] _cellHeights;      //每格高度数组
    private readonly Transform _transform;      //旋转引用

    public GridMap(int width, int height, float cellSize, Transform transform)
    {
        Width = width;
        Height = height;
        CellSize = cellSize;
        _tiles = new TileState[width * height];
        _transform = transform;
        _cellHeights = new float[width * height];           //默认0
    }

    // 世界坐标转格子坐标，注意 y 轴用 z 轴代替
    public Vector2Int WorldToCell(Vector3 worldPos)
    {
        Vector3 local = _transform != null      ? _transform .InverseTransformPoint(worldPos) : worldPos;

        int x = Mathf.FloorToInt(local.x / CellSize);
        int y = Mathf.FloorToInt(local.z / CellSize);
        return new Vector2Int(x, y);
    }

    // 格子坐标转世界坐标，返回格子中心点
    public Vector3 CellToWorld(Vector2Int cell)
    {
        Vector3 local = new Vector3((cell.x +0.5f)*CellSize, GetCellHeight(cell), (cell.y + 0.5f) * CellSize);
        return _transform != null       ?_transform .TransformPoint(local) : local;
    }

    public float GetCellHeight(Vector2Int cell)
    {
        //读格子高度
        if(!InBounds(cell)) return 0f;
        return _cellHeights[cell.y * Width + cell.x];
    }

    public void SetCellHeight(Vector2Int cell,float height)
    {
        if(!InBounds(cell))return;
        _cellHeights[cell.y * Width + cell.x] = height;
    }

    public bool InBounds(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < Width
            && cell.y >= 0 && cell.y < Height;
    }

    public TileState GetTile(Vector2Int cell)
    {
        if (!InBounds(cell)) return TileState.Blocked;
        return _tiles[cell.y * Width + cell.x];
    }

    public void SetTile(Vector2Int cell, TileState state)
    {
        if (!InBounds(cell)) return;
        _tiles[cell.y * Width + cell.x] = state;
    }
}



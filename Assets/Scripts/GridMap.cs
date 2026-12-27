using UnityEngine;
using static GridSystem;

public class GridMap
{
    public readonly int Width;
    public readonly int Height;
    public readonly float CellSize;
    private readonly TileState[] _tiles; // 一维连续存储

    public GridMap(int width, int height, float cellSize)
    {
        Width = width;
        Height = height;
        CellSize = cellSize;
        _tiles = new TileState[width * height];
    }

    // 世界坐标转格子坐标，注意 y 轴用 z 轴代替
    public Vector2Int WorldToCell(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x / CellSize);
        int y = Mathf.FloorToInt(worldPos.z / CellSize);
        return new Vector2Int(x, y);
    }

    // 格子坐标转世界坐标，返回格子中心点
    public Vector3 CellToWorld(Vector2Int cell)
    {
        return new Vector3(
            (cell.x + 0.5f) * CellSize,
            0f,
            (cell.y + 0.5f) * CellSize);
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
public enum TileState : byte
{
    Empty = 0,      // 可建造
    Occupied = 1,   // 已被建筑占用
    Path = 2,       // 怪物路径，禁止封堵
    Blocked = 3     // 地形障碍
}


using UnityEngine;

public class GridSystem : MonoBehaviour
{
    [Header("rule")]
    public int width = 12;
    public int height = 10;
    public float cellSize = 1f;

    public GridMap Map { get; private set; }

    private void Awake()
    {
        Map = new GridMap(width, height, cellSize);
    }

    public Vector2Int? ScreenToCell(Camera cam, Vector3 screenPos, float groundY = 0f)
    {
        if (cam == null || Map == null) return null;

        Ray ray = cam.ScreenPointToRay(screenPos);
        if (Mathf.Abs(ray.direction.y) < 1e-6f) return null;

        float t = (groundY - ray.origin.y) / ray.direction.y;
        if (t < 0f || float.IsInfinity(t)) return null;

        Vector3 worldPoint = ray.origin + ray.direction * t;
        return Map.WorldToCell(worldPoint);
    }

    private void OnDrawGizmos()
    {
        // 编辑模式下Map还没创建，Map为null，用Inspector参数画个空网格
        int w = Map != null ? Map.Width : width;
        int h = Map != null ? Map.Height : height;
        float cs = Map != null ? Map.CellSize : cellSize;

        // 网格线
        Gizmos.color = new Color(1f, 1f, 1f, 0.25f);
        for (int x = 0; x <= w; x++)
            Gizmos.DrawLine(new Vector3(x * cs, 0, 0), new Vector3(x * cs, 0, h * cs));
        for (int y = 0; y <= h; y++)
            Gizmos.DrawLine(new Vector3(0, 0, y * cs), new Vector3(w * cs, 0, y * cs));

        if (Map == null) return;

        // 按状态着色
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var cell = new Vector2Int(x, y);
                var state = Map.GetTile(cell);
                Gizmos.color = StateColor(state);
                var center = Map.CellToWorld(cell);
                Gizmos.DrawCube(center + Vector3.up * 0.01f,
                                new Vector3(cs * 0.85f, 0.02f, cs * 0.85f));
            }
    }

    private static Color StateColor(TileState s) => s switch
    {
        TileState.Empty => new Color(0f, 1f, 0f, 0.35f),
        TileState.Occupied => new Color(1f, 0.5f, 0f, 0.5f),
        TileState.Path => new Color(0f, 0.5f, 1f, 0.5f),
        TileState.Blocked => new Color(0.4f, 0.4f, 0.4f, 0.6f),
        _ => Color.white
    };
    void Update()
    {
        if (Map == null) return;
        for (int x = 0; x <= Map.Width; x++)
            Debug.DrawLine(new Vector3(x * Map.CellSize, 0, 0),
                           new Vector3(x * Map.CellSize, 0, Map.Height * Map.CellSize),
                           Color.white);
        for (int y = 0; y <= Map.Height; y++)
            Debug.DrawLine(new Vector3(0, 0, y * Map.CellSize),
                           new Vector3(Map.Width * Map.CellSize, 0, y * Map.CellSize),
                           Color.white);
    }





    

}

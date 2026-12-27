using UnityEngine;

public class GridSystem : MonoBehaviour
{
    [Header("rule")]
    public int width = 12;
    public int height = 8;
    public float cellSize = 1f;

    public GridMap Map { get; private set; }

    private void Awake()
    {
        Map = new GridMap(width, height, cellSize,transform);
    }




    //仅适用于平地，有高低差时会报错，
    public Vector2Int? ScreenToCell(Camera cam, Vector3 screenPos)
    {
        if (cam == null || Map == null) return null;

        Ray ray = cam.ScreenPointToRay(screenPos);
        if (Mathf.Abs(ray.direction.y) < 1e-6f) return null;

        float groundY = transform.position.y;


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
        {
            Vector3 p1 = transform.TransformPoint(new Vector3(x * cs, 0, 0));
            Vector3 p2 = transform.TransformPoint(new Vector3(x * cs, 0, h * cs));
            Gizmos.DrawLine(p1, p2);
        }
        for (int y = 0; y <= h; y++)
        {
            Vector3 p1 = transform.TransformPoint(new Vector3(0, 0, y * cs));
            Vector3 p2 = transform.TransformPoint(new Vector3(w * cs, 0, y * cs));
            Gizmos.DrawLine(p1, p2);
        }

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


}

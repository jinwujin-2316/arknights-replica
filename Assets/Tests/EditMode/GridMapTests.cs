using NUnit.Framework;
using UnityEngine;

public class GridMapTests
{
   
    private const int Width = 5;
    private const int Height = 4;
    private const float CellSize = 1f;

    private GameObject _go;
    private GridMap _map;

    [SetUp]
    public void SetUp()
    {
        _go = new GameObject("GridMapTest");
        _map = new GridMap(Width, Height, CellSize, _go.transform);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_go);
    }


    // ---------- InBounds ----------

    [TestCase(0, 0, true)]              // 左下角
    [TestCase(Width - 1, 0, true)]      // 右下角
    [TestCase(0, Height - 1, true)]     // 左上角
    [TestCase(Width - 1, Height - 1, true)] // 右上角
    [TestCase(Width, 0, false)]         // 右越界
    [TestCase(-1, 0, false)]            // 左越界
    [TestCase(0, Height, false)]        // 上越界
    [TestCase(0, -1, false)]            // 下越界
    [TestCase(-5, -5, false)]           // 远负坐标
    public void InBounds_Cases_ReturnsExpected(int x, int y, bool expected)
    {
        // Arrange
        var cell = new Vector2Int(x, y);

        // Act
        bool actual = _map.InBounds(cell);

        // Assert
        Assert.AreEqual(expected, actual);
    }



    // ---------- GetTile / SetTile ----------

    [Test]
    public void GetTile_NewMap_DefaultsToEmpty()
    {
        Assert.AreEqual(TileState.Empty, _map.GetTile(new Vector2Int(0, 0)));
        Assert.AreEqual(TileState.Empty, _map.GetTile(new Vector2Int(Width - 1, Height - 1)));
    }

    [TestCase(TileState.Empty)]
    [TestCase(TileState.Occupied)]
    [TestCase(TileState.Path)]
    [TestCase(TileState.Blocked)]
    public void SetTile_ThenGetTile_ReturnsSameState(TileState state)
    {
        // Arrange
        var cell = new Vector2Int(2, 1);

        // Act
        _map.SetTile(cell, state);
        var actual = _map.GetTile(cell);

        // Assert
        Assert.AreEqual(state, actual);
    }

    [Test]
    public void GetTile_OutOfBounds_ReturnsBlocked()
    {
        Assert.AreEqual(TileState.Blocked, _map.GetTile(new Vector2Int(-1, 0)));
        Assert.AreEqual(TileState.Blocked, _map.GetTile(new Vector2Int(Width, 0)));
        Assert.AreEqual(TileState.Blocked, _map.GetTile(new Vector2Int(0, Height)));
    }

    [Test]
    public void SetTile_OutOfBounds_DoesNotThrowAndDoesNotAffectValidCells()
    {
        // Act + Assert：越界写不抛异常
        Assert.DoesNotThrow(() => _map.SetTile(new Vector2Int(-1, -1), TileState.Path));
        Assert.DoesNotThrow(() => _map.SetTile(new Vector2Int(Width, Height), TileState.Path));

        // Assert：合法格仍是默认 Empty（没有被误写）
        Assert.AreEqual(TileState.Empty, _map.GetTile(new Vector2Int(0, 0)));
        Assert.AreEqual(TileState.Empty, _map.GetTile(new Vector2Int(Width - 1, Height - 1)));
    }

    // ---------- Height ----------

    [Test]
    public void GetCellHeight_NewMap_DefaultsToZero()
    {
        Assert.AreEqual(0f, _map.GetCellHeight(new Vector2Int(0, 0)), 1e-5f);
    }

    [Test]
    public void SetCellHeight_ThenGetCellHeight_ReturnsValue()
    {
        // Arrange
        var cell = new Vector2Int(1, 2);

        // Act
        _map.SetCellHeight(cell, 2.5f);

        // Assert
        Assert.AreEqual(2.5f, _map.GetCellHeight(cell), 1e-5f);
    }

    [Test]
    public void GetCellHeight_OutOfBounds_ReturnsZero()
    {
        Assert.AreEqual(0f, _map.GetCellHeight(new Vector2Int(-1, 0)), 1e-5f);
        Assert.AreEqual(0f, _map.GetCellHeight(new Vector2Int(Width, 0)), 1e-5f);
    }

    [Test]
    public void SetCellHeight_OutOfBounds_DoesNotThrowAndDoesNotAffectValidCells()
    {
        Assert.DoesNotThrow(() => _map.SetCellHeight(new Vector2Int(-1, -1), 99f));

        // 合法格不应被影响
        Assert.AreEqual(0f, _map.GetCellHeight(new Vector2Int(0, 0)), 1e-5f);
    }



    // ---------- CellToWorld / WorldToCell ----------

    [TestCase(0, 0)]
    [TestCase(2, 3)]
    [TestCase(Width - 1, Height - 1)]
    public void CellToWorld_ThenWorldToCell_CenterRoundTrip_ReturnsSameCell(int x, int y)
    {
        // Arrange
        var cell = new Vector2Int(x, y);

        // Act
        Vector3 world = _map.CellToWorld(cell);
        Vector2Int roundTrip = _map.WorldToCell(world);

        // Assert
        Assert.AreEqual(cell, roundTrip);
    }

    [Test]
    public void CellToWorld_DefaultHeight_ReturnsCellCenterWithZeroY()
    {
        // Arrange
        var cell = new Vector2Int(2, 1);

        // Act
        Vector3 world = _map.CellToWorld(cell);

        // Assert
        Assert.AreEqual(2.5f, world.x, 1e-5f);
        Assert.AreEqual(0f, world.y, 1e-5f);
        Assert.AreEqual(1.5f, world.z, 1e-5f);
    }

    [Test]
    public void CellToWorld_UsesCellHeightAsY()
    {
        // Arrange
        var cell = new Vector2Int(1, 1);
        _map.SetCellHeight(cell, 3f);

        // Act
        Vector3 world = _map.CellToWorld(cell);

        // Assert
        Assert.AreEqual(3f, world.y, 1e-5f);
    }

    [Test]
    public void WorldToCell_LeftBottomEdge_BelongsToCurrentCell()
    {
        // 左下角格边 (0,0) -> Floor(0/1)=0
        Assert.AreEqual(new Vector2Int(0, 0), _map.WorldToCell(new Vector3(0f, 0f, 0f)));
    }

    [Test]
    public void WorldToCell_RightTopEdge_BelongsToNextCell()
    {
        // 整格边界 x=2,z=1 会归入 (2,1)
        Assert.AreEqual(new Vector2Int(2, 1), _map.WorldToCell(new Vector3(2f, 0f, 1f)));
    }

    [Test]
    public void WorldToCell_InsideCell_ReturnsContainingCell()
    {
        // (2.4, 1.9) 在 (2,1) 格内
        Assert.AreEqual(new Vector2Int(2, 1), _map.WorldToCell(new Vector3(2.4f, 0f, 1.9f)));
    }

    [TestCase(-0.1f, -0.1f, -1, -1)]
    [TestCase(-1.0f, -1.0f, -1, -1)]
    [TestCase(-0.001f, 0f, -1, 0)]
    public void WorldToCell_NegativeCoordinates_UsesFloor(float wx, float wz, int ex, int ey)
    {
        // Act
        var cell = _map.WorldToCell(new Vector3(wx, 0f, wz));

        // Assert
        Assert.AreEqual(new Vector2Int(ex, ey), cell);
    }


    // ---------- Transform 位移 / 旋转 ----------

    [Test]
    public void WorldToCell_WithTransformOffsetAndRotation_RoundTripStillWorks()
    {
        // Arrange：移动 + 绕 Y 旋转
        _go.transform.position = new Vector3(10f, 0f, 5f);
        _go.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        var cell = new Vector2Int(2, 1);

        // Act
        Vector3 world = _map.CellToWorld(cell);
        Vector2Int roundTrip = _map.WorldToCell(world);

        // Assert
        Assert.AreEqual(cell, roundTrip);
    }

    [Test]
    public void CellToWorld_WithTransformOffset_RotatesAroundTransform()
    {
        // Arrange
        _go.transform.position = new Vector3(10f, 0f, 5f);
        _go.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        // 本地格心 (0.5, 0, 0.5)；绕 Y 90° 后为 (0.5, 0, -0.5)，再加位移 -> (10.5, 0, 4.5)
        // Act
        Vector3 world = _map.CellToWorld(new Vector2Int(0, 0));

        // Assert
        Assert.AreEqual(10.5f, world.x, 1e-4f);
        Assert.AreEqual(0f, world.y, 1e-4f);
        Assert.AreEqual(4.5f, world.z, 1e-4f);
    }

    [Test]
    public void WorldToCell_TransformNull_FallsBackToRawWorld()
    {
        // Arrange：传 null transform 的独立实例
        var noTransformMap = new GridMap(5, 4, 1f, null);

        // Act
        var cell = noTransformMap.WorldToCell(new Vector3(2.5f, 0f, 1.5f));

        // Assert
        Assert.AreEqual(new Vector2Int(2, 1), cell);
    }

    // ---------- 补充：CellSize 缩放（锁住乘/除 CellSize） ----------

    [Test]
    public void CellToWorld_CellSize2_ReturnsScaledCellCenter()
    {
        // Arrange：单独建一张 CellSize=2 的地图（复用 SetUp 的 GameObject/transform）
        var map = new GridMap(Width, Height, 2f, _go.transform);
        var cell = new Vector2Int(2, 1);

        // Act
        Vector3 world = map.CellToWorld(cell);

        // Assert：强断言具体值，锁死 (x+0.5)*CellSize 和 (y+0.5)*CellSize
        Assert.AreEqual(5f, world.x, 1e-5f);   // (2 + 0.5) * 2
        Assert.AreEqual(0f, world.y, 1e-5f);   // 默认高度 0
        Assert.AreEqual(3f, world.z, 1e-5f);   // (1 + 0.5) * 2
    }

    [Test]
    public void WorldToCell_CellSize2_DividesByCellSize_AndRoundTrips()
    {
        // Arrange
        var map = new GridMap(Width, Height, 2f, _go.transform);
        var expected = new Vector2Int(2, 1);

        // Act：直接给世界坐标反算（强断言 WorldToCell 的 /CellSize）
        Vector2Int fromWorld = map.WorldToCell(new Vector3(5f, 0f, 3f));

        // Act + Assert：再从格心往返一次
        Vector2Int roundTrip = map.WorldToCell(map.CellToWorld(expected));

        // Assert
        Assert.AreEqual(expected, fromWorld);
        Assert.AreEqual(expected, roundTrip);
    }

    // ---------- 补充：索引别名 / 隔离（锁住 y * Width + x 的 Width） ----------

    [Test]
    public void SetTile_WidthNotEqualHeight_DoesNotAliasAcrossRows()
    {
        // Width=5, Height=4：若误用 y*Height+x，
        // (4,0) -> 0*4+4=4 与 (0,1) -> 1*4+0=4 撞索引，会互相串写。
        var a = new Vector2Int(4, 0);
        var b = new Vector2Int(0, 1);

        // Act
        _map.SetTile(a, TileState.Occupied);

        // Assert：自身写入正常，另一格不该被影响
        Assert.AreEqual(TileState.Occupied, _map.GetTile(a));
        Assert.AreEqual(TileState.Empty, _map.GetTile(b));
    }

    // ---------- 可选：相邻格隔离（防水平/垂直 +1 写偏） ----------

    [Test]
    public void SetTile_DoesNotAffectNeighborCells()
    {
        var center = new Vector2Int(2, 2);
        var right = new Vector2Int(3, 2);
        var up = new Vector2Int(2, 3);

        _map.SetTile(center, TileState.Path);

        Assert.AreEqual(TileState.Path, _map.GetTile(center));
        Assert.AreEqual(TileState.Empty, _map.GetTile(right));
        Assert.AreEqual(TileState.Empty, _map.GetTile(up));
    }



}

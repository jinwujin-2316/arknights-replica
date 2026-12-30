using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class OperatorUnitRulesTests
{
    // ---------- 旋转四朝向 ----------

    [TestCase(1, 0, 0, 1, 0)]    // Right 不转
    [TestCase(1, 0, 1, 0, 1)]    // 转 90° -> Up
    [TestCase(1, 0, 2, -1, 0)]   // 转 180° -> Left
    [TestCase(1, 0, 3, 0, -1)]   // 转 270° -> Down
    public void RotateCCW_BaseRightOffset_ReturnsExpected(
        int ox, int oy, int steps, int ex, int ey)
    {
        var actual = OperatorUnitRules.RotateCCW(new Vector2Int(ox, oy), steps);
        Assert.AreEqual(new Vector2Int(ex, ey), actual);
    }

    // 用 GetRangeCells 走一遍四方向映射，锁住 Direction -> 旋转步数 的对应关系
    [TestCase(OperatorDirection.Right, 3, 2)]
    [TestCase(OperatorDirection.Up, 2, 3)]
    [TestCase(OperatorDirection.Left, 1, 2)]
    [TestCase(OperatorDirection.Down, 2, 1)]
    public void CalculateRangeCells_FourDirections_RotatesOffsetCorrectly(
        OperatorDirection dir, int expectedX, int expectedY)
    {
        // Arrange
        var map = new GridMap(5, 4, 1f, null);
        var anchor = new Vector2Int(2, 2);
        var offsets = new List<Vector2Int> { new Vector2Int(1, 0) }; // 基础朝右一格

        // Act
        var cells = OperatorUnitRules.CalculateRangeCells(anchor, dir, offsets, map);

        // Assert
        Assert.AreEqual(1, cells.Count);
        Assert.AreEqual(new Vector2Int(expectedX, expectedY), cells[0]);
    }

    // ---------- 越界过滤 ----------

    [Test]
    public void CalculateRangeCells_OutOfBoundsCell_IsFiltered()
    {
        // Arrange：5x4，x∈[0,4]，y∈[0,3]
        var map = new GridMap(5, 4, 1f, null);
        var anchor = new Vector2Int(4, 1); // 右边缘
        var offsets = new List<Vector2Int>
        {
            new Vector2Int(1, 0),   // 右一格 -> (5,1) 越界，应过滤
            new Vector2Int(0, 1),   // 上一格 -> (4,2) 合法
            new Vector2Int(-1, 0),  // 左一格 -> (3,1) 合法
        };

        // Act
        var cells = OperatorUnitRules.CalculateRangeCells(
            anchor, OperatorDirection.Right, offsets, map);

        // Assert
        Assert.AreEqual(2, cells.Count);
        CollectionAssert.Contains(cells, new Vector2Int(4, 2));
        CollectionAssert.Contains(cells, new Vector2Int(3, 1));
        CollectionAssert.DoesNotContain(cells, new Vector2Int(5, 1));
    }

    [Test]
    public void CalculateRangeCells_AllOffsetsOutOfBounds_ReturnsEmpty()
    {
        var map = new GridMap(5, 4, 1f, null);
        var anchor = new Vector2Int(0, 0);
        var offsets = new List<Vector2Int>
        {
            new Vector2Int(-1, 0),
            new Vector2Int(0, -1),
        };

        var cells = OperatorUnitRules.CalculateRangeCells(
            anchor, OperatorDirection.Right, offsets, map);

        Assert.AreEqual(0, cells.Count);
    }

    // ---------- 空防御 ----------

    [Test]
    public void CalculateRangeCells_NullMapOrOffsets_ReturnsEmptyWithoutThrow()
    {
        Assert.DoesNotThrow(() =>
        {
            var a = OperatorUnitRules.CalculateRangeCells(
                Vector2Int.zero, OperatorDirection.Right, null, new GridMap(5, 4, 1f, null));
            var b = OperatorUnitRules.CalculateRangeCells(
                Vector2Int.zero, OperatorDirection.Right, new List<Vector2Int>(), null);
            Assert.AreEqual(0, a.Count);
            Assert.AreEqual(0, b.Count);
        });
    }
}
using System;
using NUnit.Framework;

public class GameEventsTests
{
    [SetUp]
    public void SetUp()
    {
        GameEvents.ClearAllEvents();
    }

    [TearDown]
    public void TearDown()
    {
        GameEvents.ClearAllEvents();
    }

    // 1) 订阅者收到广播值
    [Test]
    public void BloodChanged_WithSubscriber_ReceivesValue()
    {
        // Arrange
        int received = -1;
        Action<int> handler = v => received = v;
        GameEvents.OnBloodChanged += handler;

        try
        {
            // Act
            GameEvents.BloodChanged(42);
        }
        finally
        {
            GameEvents.OnBloodChanged -= handler;
        }

        // Assert
        Assert.AreEqual(42, received);
    }

    [Test]
    public void EnemyNumberChanged_WithSubscriber_ReceivesThreeValues()
    {
        // Arrange
        int a = -1, k = -1, t = -1;
        Action<int, int, int> handler = (arrived, killed, total) =>
        {
            a = arrived;
            k = killed;
            t = total;
        };
        GameEvents.OnEnemyNumberChanged += handler;

        try
        {
            // Act
            GameEvents.EnemyNumberChanged(1, 2, 3);
        }
        finally
        {
            GameEvents.OnEnemyNumberChanged -= handler;
        }

        // Assert
        Assert.AreEqual(1, a);
        Assert.AreEqual(2, k);
        Assert.AreEqual(3, t);
    }

    // 2) 无订阅者时不抛异常
    [Test]
    public void AllBroadcastMethods_NoSubscribers_DoNotThrow()
    {
        Assert.DoesNotThrow(() =>
        {
            GameEvents.BloodChanged(1);
            GameEvents.CostChanged(2);
            GameEvents.EnemyNumberChanged(1, 1, 2);
            GameEvents.GameStateChanged(GameState.Playing);
        });
    }

    // 3) HasSnapshot 初始 false 且 RequestRefresh 不广播
    [Test]
    public void RequestRefresh_WhenNoSnapshot_DoesNotBroadcast()
    {
        // Arrange
        bool bloodFired = false;
        bool costFired = false;
        bool enemyFired = false;
        bool stateFired = false;

        Action<int> hBlood = _ => bloodFired = true;
        Action<int> hCost = _ => costFired = true;
        Action<int, int, int> hEnemy = (_, _, _) => enemyFired = true;
        Action<GameState> hState = _ => stateFired = true;

        GameEvents.OnBloodChanged += hBlood;
        GameEvents.OnCostChanged += hCost;
        GameEvents.OnEnemyNumberChanged += hEnemy;
        GameEvents.OnGameStateChanged += hState;

        try
        {
            // Assert 初始状态
            Assert.IsFalse(GameEvents.HasSnapshot);

            // Act
            GameEvents.RequestRefresh();

            // Assert 一个都没触发
            Assert.IsFalse(bloodFired);
            Assert.IsFalse(costFired);
            Assert.IsFalse(enemyFired);
            Assert.IsFalse(stateFired);
            Assert.IsFalse(GameEvents.HasSnapshot);
        }
        finally
        {
            GameEvents.OnBloodChanged -= hBlood;
            GameEvents.OnCostChanged -= hCost;
            GameEvents.OnEnemyNumberChanged -= hEnemy;
            GameEvents.OnGameStateChanged -= hState;
        }
    }

    // 4) 一次广播后 RequestRefresh 重放 4 条最新值
    [Test]
    public void RequestRefresh_AfterBroadcasts_ReplaysFourLatestValues()
    {
        // Arrange：让 4 条通道各写入一次最新值，建立快照
        GameEvents.BloodChanged(7);
        GameEvents.CostChanged(8);
        GameEvents.EnemyNumberChanged(1, 2, 3);
        GameEvents.GameStateChanged(GameState.Victory);

        Assert.IsTrue(GameEvents.HasSnapshot);

        int blood = -1, cost = -1;
        int arrived = -1, killed = -1, total = -1;
        GameState state = GameState.Playing;

        Action<int> hBlood = v => blood = v;
        Action<int> hCost = v => cost = v;
        Action<int, int, int> hEnemy = (a, k, t) => { arrived = a; killed = k; total = t; };
        Action<GameState> hState = s => state = s;

        GameEvents.OnBloodChanged += hBlood;
        GameEvents.OnCostChanged += hCost;
        GameEvents.OnEnemyNumberChanged += hEnemy;
        GameEvents.OnGameStateChanged += hState;

        try
        {
            // Act
            GameEvents.RequestRefresh();
        }
        finally
        {
            GameEvents.OnBloodChanged -= hBlood;
            GameEvents.OnCostChanged -= hCost;
            GameEvents.OnEnemyNumberChanged -= hEnemy;
            GameEvents.OnGameStateChanged -= hState;
        }

        // Assert：4 条最新值都被重放
        Assert.AreEqual(7, blood);
        Assert.AreEqual(8, cost);
        Assert.AreEqual(1, arrived);
        Assert.AreEqual(2, killed);
        Assert.AreEqual(3, total);
        Assert.AreEqual(GameState.Victory, state);
    }



    /*
    // 5) ClearAllEvents 后：无订阅、HasSnapshot == false、Current 归零
    [Test]
    public void ClearAllEvents_ResetsSubscriptionsSnapshotAndCurrent()
    {
        // Arrange：先挂订阅并写入快照
        int firedAfterClear = 0;
        Action<int> handler = _ => firedAfterClear++;
        GameEvents.OnBloodChanged += handler;

        GameEvents.BloodChanged(99);
        GameEvents.CostChanged(10);
        GameEvents.EnemyNumberChanged(1, 1, 2);
        GameEvents.GameStateChanged(GameState.Defeat);

        Assert.IsTrue(GameEvents.HasSnapshot);

        // Act
        GameEvents.ClearAllEvents();

        // Assert 1：HasSnapshot 复位
        Assert.IsFalse(GameEvents.HasSnapshot);

        // Assert 2：Current 归零（需要按方案 A 把 Current 暴露为只读属性）
        Assert.AreEqual(0, GameEvents.current.blood);
        Assert.AreEqual(0, GameEvents.current.cost);
        Assert.AreEqual(0, GameEvents.current.ArrivedEnemyNum);
        Assert.AreEqual(0, GameEvents.current.KilledEnemyNum);
        Assert.AreEqual(0, GameEvents.current.totalEnemy);
        Assert.AreEqual(default(GameState), GameEvents.current.state);

        // Assert 3：旧订阅被清空，再广播不会触发旧 handler
        GameEvents.BloodChanged(100);
        Assert.AreEqual(0, firedAfterClear);

        // Assert 4：清空后 RequestRefresh 不广播任何东西
        bool refreshFired = false;
        Action<int> h2 = _ => refreshFired = true;
        GameEvents.OnBloodChanged += h2;
        try
        {
            GameEvents.RequestRefresh();
            Assert.IsFalse(refreshFired);
        }
        finally
        {
            GameEvents.OnBloodChanged -= h2;
        }
    }


    */


    // 5) ClearAllEvents 后：无订阅、HasSnapshot == false、Current 归零
    [Test]
    public void ClearAllEvents_ResetsSubscriptionsSnapshotAndCurrent()
    {
        // Arrange：先写入快照，建立 HasSnapshot = true
        GameEvents.BloodChanged(99);
        GameEvents.CostChanged(10);
        GameEvents.EnemyNumberChanged(1, 1, 2);
        GameEvents.GameStateChanged(GameState.Defeat);

        Assert.IsTrue(GameEvents.HasSnapshot);

        // 再挂订阅，这样 Clear 前不会误触发计数
        int firedAfterClear = 0;
        Action<int> handler = _ => firedAfterClear++;
        GameEvents.OnBloodChanged += handler;

        // Act
        GameEvents.ClearAllEvents();

        // Assert 1：HasSnapshot 复位
        Assert.IsFalse(GameEvents.HasSnapshot);

        // Assert 2：current 归零
        Assert.AreEqual(0, GameEvents.current.blood);
        Assert.AreEqual(0, GameEvents.current.cost);
        Assert.AreEqual(0, GameEvents.current.ArrivedEnemyNum);
        Assert.AreEqual(0, GameEvents.current.KilledEnemyNum);
        Assert.AreEqual(0, GameEvents.current.totalEnemy);
        Assert.AreEqual(default(GameState), GameEvents.current.state);

        // Assert 3：清空后 RequestRefresh 不广播（此时 HasSnapshot 仍为 false）
        bool refreshFired = false;
        Action<int> h2 = _ => refreshFired = true;
        GameEvents.OnBloodChanged += h2;
        try
        {
            GameEvents.RequestRefresh();
            Assert.IsFalse(refreshFired);
        }
        finally
        {
            GameEvents.OnBloodChanged -= h2;
        }

        // Assert 4：旧订阅被清空，再广播不会触发旧 handler
        GameEvents.BloodChanged(100);
        Assert.AreEqual(0, firedAfterClear);
    }






}
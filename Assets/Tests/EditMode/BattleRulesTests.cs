using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

public class BattleRulesTests
{
    // 1) blood <= 0 优先 Defeat
    [Test]
    public void DecideOutcome_BloodZero_ReturnsDefeat()
    {
        var state = BattleRules.DecideOutcome(
            blood: 0, arrived: 0, killed: 0, total: 5, levelBlood: 10);
        Assert.AreEqual(GameState.Defeat, state);
    }

    [Test]
    public void DecideOutcome_BloodNegative_ReturnsDefeat()
    {
        var state = BattleRules.DecideOutcome(
            blood: -1, arrived: 0, killed: 5, total: 5, levelBlood: 10);
        Assert.AreEqual(GameState.Defeat, state);
    }

    // 同帧归零：即使已结算 == 总数，仍必须 Defeat，不能 Victory
    [Test]
    public void DecideOutcome_SameFrameBloodZeroAndAllResolved_ReturnsDefeat()
    {
        var state = BattleRules.DecideOutcome(
            blood: 0, arrived: 0, killed: 5, total: 5, levelBlood: 10);
        Assert.AreEqual(GameState.Defeat, state);
    }

    // 2) total == 0 不判胜
    [Test]
    public void DecideOutcome_TotalZero_ReturnsPlaying()
    {
        var state = BattleRules.DecideOutcome(
            blood: 10, arrived: 0, killed: 0, total: 0, levelBlood: 10);
        Assert.AreEqual(GameState.Playing, state);
    }

    // 3) arrived == 0 && 已结算 == 总数 -> Victory
    [Test]
    public void DecideOutcome_AllResolved_ArrivedZero_ReturnsVictory()
    {
        var state = BattleRules.DecideOutcome(
            blood: 10, arrived: 0, killed: 5, total: 5, levelBlood: 10);
        Assert.AreEqual(GameState.Victory, state);
    }

    // 4) arrived > 0 && 已结算 == 总数 -> ImperfectVictory
    [Test]
    public void DecideOutcome_AllResolved_ArrivedPositive_ReturnsImperfectVictory()
    {
        var state = BattleRules.DecideOutcome(
            blood: 10, arrived: 2, killed: 3, total: 5, levelBlood: 10);
        Assert.AreEqual(GameState.ImperfectVictory, state);
    }

    // 5) 未结算完 -> Playing
    [Test]
    public void DecideOutcome_NotAllResolved_ReturnsPlaying()
    {
        var state = BattleRules.DecideOutcome(
            blood: 10, arrived: 1, killed: 2, total: 5, levelBlood: 10);
        Assert.AreEqual(GameState.Playing, state);
    }

    [Test]
    public void DecideOutcome_ArrivedZeroButKilledLessThanTotal_ReturnsPlaying()
    {
        var state = BattleRules.DecideOutcome(
            blood: 10, arrived: 0, killed: 4, total: 5, levelBlood: 10);
        Assert.AreEqual(GameState.Playing, state);
    }
}

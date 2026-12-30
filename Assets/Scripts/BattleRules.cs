// 全局命名空间，与 GridMap 保持一致
public static class BattleRules
{
    /// <summary>
    /// 纯函数：根据战局数据判定下一状态。
    /// Playing 表示未结束。
    /// 规则顺序必须与旧 GameOutCome 逐条等价：
    /// 1) blood <= 0 优先 Defeat（同帧归零也走这条）
    /// 2) total == 0 不判胜 -> Playing
    /// 3) 已结算 = killed + arrived
    ///    arrived == 0 且 已结算 == total -> Victory
    ///    arrived > 0  且 已结算 == total -> ImperfectVictory
    /// 4) 其他 -> Playing
    /// </summary>
    public static GameState DecideOutcome(
        int blood,
        int arrived,
        int killed,
        int total,
        int levelBlood)
    {
        // 1. 血量归零优先判负（同帧全清也算负）
        if (blood <= 0)
            return GameState.Defeat;

        // 2. total == 0 不判胜
        if (total <= 0)
            return GameState.Playing;

        // 3. 已结算数
        int resolved = killed + arrived;

        // 未全部结算
        if (resolved < total)
            return GameState.Playing;

        // 全部结算
        if (resolved == total)
        {
            return arrived == 0
                ? GameState.Victory
                : GameState.ImperfectVictory;
        }

        // 理论不会走到（resolved > total），保守返回 Playing
        return GameState.Playing;
    }
}

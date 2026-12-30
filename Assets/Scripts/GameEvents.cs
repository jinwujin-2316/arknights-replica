using System;
using UnityEngine;



public struct BattleSnapshot
{
    public int blood;
    public int cost;
    public int ArrivedEnemyNum;
    public int KilledEnemyNum;
    public int totalEnemy;
    public GameState state;
}

public static class GameEvents
{


    public static event Action<int> OnBloodChanged;
    public static event Action<int> OnCostChanged;
    public static event Action<int, int, int> OnEnemyNumberChanged;
    public static event Action<GameState> OnGameStateChanged;



    //快照部分
    private static BattleSnapshot Current;
    public static BattleSnapshot current => Current;


    public static bool HasSnapshot {  get; private set; }

    //HUD刷新部分
    public static void RequestRefresh()
    {
        if (!HasSnapshot)
        {
            return;
        }

        OnBloodChanged?.Invoke(Current.blood);
        OnCostChanged?.Invoke(Current.cost);
        OnEnemyNumberChanged?.Invoke(Current.ArrivedEnemyNum, Current.KilledEnemyNum, Current.totalEnemy);
        OnGameStateChanged?.Invoke(Current.state);
    }

    public static void BloodChanged(int newBlood)
    {
        Current.blood = newBlood;
        HasSnapshot = true;

        // ?.Invoke 的意思是：如果有人听，就把数据发给他们；没人听就啥也不干，防止报错
        OnBloodChanged?.Invoke(newBlood);
    }

    public static void CostChanged(int newCost)
    {

        Current.cost = newCost;
        HasSnapshot = true;

        OnCostChanged?.Invoke(newCost);
    }


    public static void EnemyNumberChanged(int ArrivedEnemyNum,int KilledEnemyNum,int totalEnemy)
    {
        Current.ArrivedEnemyNum = ArrivedEnemyNum;
        Current.KilledEnemyNum = KilledEnemyNum;
        Current.totalEnemy = totalEnemy;
        HasSnapshot = true;

        OnEnemyNumberChanged?.Invoke(ArrivedEnemyNum,KilledEnemyNum,totalEnemy);

    }

    public static void GameStateChanged(GameState state)
    {
        Current.state = state;
        HasSnapshot = true;

        OnGameStateChanged?.Invoke(state);
    }



    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ClearAllEvents()
    {
        OnBloodChanged = null;
        OnCostChanged = null;
        OnEnemyNumberChanged = null;
        OnGameStateChanged = null;

        Current =default;
        HasSnapshot = false;

    }










}
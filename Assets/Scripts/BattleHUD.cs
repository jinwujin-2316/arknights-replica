using TMPro;
using UnityEngine;

public class BattleHUD : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text bloodText;
    [SerializeField] private TMP_Text enemyText;
    [SerializeField] private TMP_Text castText;
    [SerializeField] private TMP_Text stateText;


    public void OnEnable()
    {
        GameEvents.OnBloodChanged += UpdateBloodUI;
        GameEvents.OnCostChanged += UpdateCostUI;
        GameEvents.OnEnemyNumberChanged += UpdateEnemyNumberUI;
        GameEvents.OnGameStateChanged += UpdateGameStateUI;
        #if UNITY_EDITOR 
        Debug.Log($"HUD 订阅 {name}", this);
        #endif
        GameEvents.RequestRefresh();
    }

    public void OnDisable()
    {
         GameEvents.OnBloodChanged -= UpdateBloodUI;
        GameEvents.OnCostChanged -= UpdateCostUI;
        GameEvents.OnEnemyNumberChanged -= UpdateEnemyNumberUI;
        GameEvents.OnGameStateChanged -= UpdateGameStateUI;
        #if UNITY_EDITOR
        Debug.Log("HUD 退订");
        #endif
    }

    private void UpdateBloodUI(int newblood)
    {
        bloodText.text = "防线：" + newblood;
    }


    private void UpdateCostUI(int newcost)
    {
        castText.text = "费用：" + newcost;
    }
    private void UpdateEnemyNumberUI(int ArrivedEnemyNum,int KilledEnemyNum,int totalEnemy)
    {
        int DeadEnemyNum = ArrivedEnemyNum + KilledEnemyNum;
        enemyText.text = "敌人数" + DeadEnemyNum + "/" + totalEnemy;
    }

    private void UpdateGameStateUI(GameState state)
    {
        if (state != GameState.Playing)
        {
            if (state == GameState.Defeat)
                stateText.text = "GAME DEFEAT";
            else if (state == GameState.Victory)
                stateText.text = "GAME  WIN";
            else if (state == GameState.ImperfectVictory)
                stateText.text = "IMPERFECT WIN";

            stateText.gameObject.SetActive(true);
        }
        else { stateText.gameObject.SetActive(false); }

    }
}
  


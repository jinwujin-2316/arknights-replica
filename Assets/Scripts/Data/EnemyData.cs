using UnityEngine;




[CreateAssetMenu(fileName = "EnemyData", menuName = "TD/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Basic")]
    [SerializeField] private string displayName = "OperatorData";
    [SerializeField] private int maxHp = 1;
    [SerializeField] private float speed = 1;

    public string DisplayName => displayName;
    public int MaxHp => maxHp;
    public float Speed => speed;


}

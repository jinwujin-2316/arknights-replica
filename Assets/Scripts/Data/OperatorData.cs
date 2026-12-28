using UnityEngine;





[CreateAssetMenu(fileName = "OperatorData", menuName = "TD/OperatorData")]
public class OperatorData : ScriptableObject
{



    [Header("Basic")]
    [SerializeField] private string displayName = "OperatorData";
    [SerializeField] private float attackInterval = 1f;
    [SerializeField] private int damage = 1;
    [SerializeField] private int outCast = 3;

    //攻击范围
    [SerializeField] private Vector2Int[] rangeOffsets =
    {
        new Vector2Int(0 , 0),      // 自身格
        new Vector2Int(1 , 0),      //正前方一格 
        new Vector2Int(2 , 0),new Vector2Int(3 , 0),

    };



    public string DisplayName => displayName;
    public float AttackInterval => attackInterval;
    public int Damage => damage;
    public Vector2Int[] RangeOffsets => rangeOffsets;
    public int OutCast => outCast;


}

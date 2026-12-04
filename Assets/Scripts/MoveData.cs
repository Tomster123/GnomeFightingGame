using UnityEngine;

[CreateAssetMenu(fileName = "NewMove", menuName = "Battle/Move Data")]
public class MoveData : ScriptableObject
{
    public string moveName = "Tackle";
    public int power = 40;
    [Range(1, 100)] public int accuracy = 100;
    public int priority = 0;

    [Header("Optional Effects")]
    public int healAmount = 0;
    public int attackStageChange = 0;
    public int defenseStageChange = 0;
}
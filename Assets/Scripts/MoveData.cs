using UnityEngine;

public enum StatBuffType
{
    None,
    Attack,
    Defense,
    Accuracy
}

[CreateAssetMenu(fileName = "NewMove", menuName = "Battle/Move Data")]
public class MoveData : ScriptableObject
{
    public string moveName;
    [TextArea(2, 3)]
    public string description;

    [Header("Damage & Accuracy")]
    public int power = 0;
    [Range(1, 100)]
    public int accuracy = 100;
    public int priority = 0;

    [Header("Healing")]
    [Range(0f, 1f)]
    public float healPercent = 0f;

    [Header("Stat Buff (Self)")]
    public StatBuffType buffType = StatBuffType.None;
    public float buffAmount = 0f;
}
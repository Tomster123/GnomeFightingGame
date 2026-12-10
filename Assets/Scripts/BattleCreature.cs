using UnityEngine;

public class BattleCreature
{
    public CreatureData Data { get; }
    public int CurrentHP { get; private set; }
    public bool IsFainted => CurrentHP <= 0;
    public float attackMultiplier = 1f;
    public float defenseMultiplier = 1f;
    public float bonusAccuracy = 0f;

    public BattleCreature(CreatureData data)
    {
        Data = data;
        CurrentHP = data.maxHP;
    }

    public void TakeDamage(int amount)
    {
        CurrentHP = Mathf.Max(0, CurrentHP - Mathf.Max(0, amount));
    }

    public void Heal(int amount)
    {
        CurrentHP = Mathf.Clamp(CurrentHP + amount, 0, Data.maxHP);
    }
}

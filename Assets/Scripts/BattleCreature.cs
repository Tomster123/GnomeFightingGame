using UnityEngine;

public class BattleCreature
{
    public CreatureData Data { get; }
    public int CurrentHP { get; private set; }
    public bool IsFainted => CurrentHP <= 0;

    public BattleCreature(CreatureData data)
    {
        Data = data;
        CurrentHP = data.maxHP;
    }

    public void TakeDamage(int amount)
    {
        CurrentHP = Mathf.Max(0, CurrentHP - Mathf.Max(0, amount));
    }
}

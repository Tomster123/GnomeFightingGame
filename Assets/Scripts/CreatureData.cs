using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCreature", menuName = "Battle/Creature Data")]
public class CreatureData : ScriptableObject
{
    public string creatureName;
    public int maxHP = 100;
    public int attack = 50;
    public int defense = 50;
    public int speed = 50;

    [Header("Option B Visuals")]
    public Sprite battleSprite;
    public RuntimeAnimatorController animatorController;
    public Vector2 spriteOffset = Vector2.zero;
    public Vector3 spriteScale = Vector3.one;
    public bool flipXByDefault = false;

    public List<MoveData> moves = new List<MoveData>();
}

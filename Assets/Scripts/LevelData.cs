using UnityEngine;


[CreateAssetMenu(fileName = "NewLevelData", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    public int levelNumber;
    public string levelTitle;
    [TextArea(2, 4)]
    public string enemyDescription;
    public CreatureData enemyCreature;

    [Header("Rewards")]
    public CreatureData rewardCreature;
    public bool unlocksNewCreature => rewardCreature != null;
}

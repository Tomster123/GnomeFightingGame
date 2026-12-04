using UnityEngine;

public class BattleSpawner : MonoBehaviour
{
    [SerializeField] private FighterView fighterPrefab;
    [SerializeField] private Transform playerSpawn;
    [SerializeField] private Transform enemySpawn;

    public (BattleCreature player, FighterView playerView, BattleCreature enemy, FighterView enemyView)
        SpawnFighters(CreatureData playerData, CreatureData enemyData)
    {
        var playerCreature = new BattleCreature(playerData);
        var playerView = Instantiate(fighterPrefab, playerSpawn.position, Quaternion.identity);
        playerView.Bind(playerCreature, faceLeft: false);

        var enemyCreature = new BattleCreature(enemyData);
        var enemyView = Instantiate(fighterPrefab, enemySpawn.position, Quaternion.identity);
        enemyView.Bind(enemyCreature, faceLeft: true);

        return (playerCreature, playerView, enemyCreature, enemyView);
    }
}
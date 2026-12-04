using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleSystem : MonoBehaviour
{
    private enum BattleState { Start, PlayerTurn, Busy, Won, Lost }

    [Header("Setup")]
    [SerializeField] private BattleSpawner spawner;
    [SerializeField] private CreatureData playerData;
    [SerializeField] private CreatureData enemyData;

    [Header("UI")]
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private Slider playerHpSlider;
    [SerializeField] private TMP_Text enemyNameText;
    [SerializeField] private Slider enemyHpSlider;
    [SerializeField] private TMP_Text logText;
    [SerializeField] private Transform moveButtonContainer;
    [SerializeField] private Button moveButtonPrefab;

    private BattleState state = BattleState.Start;
    private BattleCreature player;
    private FighterView playerView;
    private BattleCreature enemy;
    private FighterView enemyView;

    private readonly List<Button> spawnedMoveButtons = new List<Button>();

    private void Start()
    {
        StartCoroutine(SetupBattle());
    }

    private IEnumerator SetupBattle()
    {
        state = BattleState.Busy;
        (player, playerView, enemy, enemyView) = spawner.SpawnFighters(playerData, enemyData);

        playerNameText.text = player.Data.creatureName;
        enemyNameText.text = enemy.Data.creatureName;

        playerHpSlider.maxValue = player.Data.maxHP;
        enemyHpSlider.maxValue = enemy.Data.maxHP;
        RefreshHPBars();

        BuildMoveButtons();

        logText.text = $"A wild {enemy.Data.creatureName} appeared!";
        yield return new WaitForSeconds(1.2f);

        BeginPlayerTurn();
    }

    private void BuildMoveButtons()
    {
        foreach (var btn in spawnedMoveButtons)
            Destroy(btn.gameObject);
        spawnedMoveButtons.Clear();

        foreach (var move in player.Data.moves)
        {
            if (move == null) continue;
            Button btn = Instantiate(moveButtonPrefab, moveButtonContainer);
            var label = btn.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = move.moveName;

            MoveData capturedMove = move;
            btn.onClick.AddListener(() => OnPlayerSelectMove(capturedMove));
            spawnedMoveButtons.Add(btn);
        }
    }

    private void BeginPlayerTurn()
    {
        state = BattleState.PlayerTurn;
        SetMoveButtonsInteractable(true);
        logText.text = $"Choose a move for {player.Data.creatureName}!";
    }

    private void OnPlayerSelectMove(MoveData playerMove)
    {
        if (state != BattleState.PlayerTurn) return;

        SetMoveButtonsInteractable(false);
        MoveData enemyMove = ChooseEnemyMove();
        StartCoroutine(ResolveTurn(playerMove, enemyMove));
    }

    private MoveData ChooseEnemyMove()
    {
        var validMoves = enemy.Data.moves;
        if (validMoves == null || validMoves.Count == 0) return null;
        return validMoves[Random.Range(0, validMoves.Count)];
    }

    private IEnumerator ResolveTurn(MoveData playerMove, MoveData enemyMove)
    {
        state = BattleState.Busy;

        bool playerGoesFirst = ShouldPlayerGoFirst(playerMove, enemyMove);

        if (playerGoesFirst)
        {
            yield return ExecuteAction(player, playerView, enemy, enemyView, playerMove);
            if (!enemy.IsFainted)
                yield return ExecuteAction(enemy, enemyView, player, playerView, enemyMove);
        }
        else
        {
            yield return ExecuteAction(enemy, enemyView, player, playerView, enemyMove);
            if (!player.IsFainted)
                yield return ExecuteAction(player, playerView, enemy, enemyView, playerMove);
        }

        if (enemy.IsFainted)
        {
            enemyView.PlayFaint();
            state = BattleState.Won;
            logText.text = $"{enemy.Data.creatureName} fainted! You win!";
            yield break;
        }

        if (player.IsFainted)
        {
            playerView.PlayFaint();
            state = BattleState.Lost;
            logText.text = $"{player.Data.creatureName} fainted! You lost!";
            yield break;
        }

        BeginPlayerTurn();
    }

    private bool ShouldPlayerGoFirst(MoveData playerMove, MoveData enemyMove)
    {
        int pPrio = playerMove != null ? playerMove.priority : 0;
        int ePrio = enemyMove != null ? enemyMove.priority : 0;
        if (pPrio != ePrio) return pPrio > ePrio;

        if (player.Data.speed != enemy.Data.speed)
            return player.Data.speed > enemy.Data.speed;

        return Random.value < 0.5f;
    }

    private IEnumerator ExecuteAction(
        BattleCreature attacker, FighterView attackerView,
        BattleCreature defender, FighterView defenderView,
        MoveData move)
    {
        if (move == null)
        {
            logText.text = $"{attacker.Data.creatureName} has no move to use!";
            yield return new WaitForSeconds(1f);
            yield break;
        }

        logText.text = $"{attacker.Data.creatureName} used {move.moveName}!";
        attackerView.PlayAttack();
        yield return new WaitForSeconds(0.5f);

        // Accuracy roll
        if (Random.Range(1, 101) > move.accuracy)
        {
            logText.text = $"{attacker.Data.creatureName}'s attack missed!";
            yield return new WaitForSeconds(1f);
            yield break;
        }

        // Damage calculation (simple starter formula)
        if (move.power > 0)
        {
            int rawDamage = Mathf.RoundToInt(
                ((2f * attacker.Data.attack / Mathf.Max(1, defender.Data.defense)) * (move.power / 20f)) + 2f
            );
            int damage = Mathf.Max(1, rawDamage);

            defender.TakeDamage(damage);
            defenderView.PlayHurt();
            RefreshHPBars();

            logText.text = $"{defender.Data.creatureName} took {damage} damage!";
            yield return new WaitForSeconds(1f);
        }
    }

    private void RefreshHPBars()
    {
        playerHpSlider.value = player.CurrentHP;
        enemyHpSlider.value = enemy.CurrentHP;
    }

    private void SetMoveButtonsInteractable(bool interactable)
    {
        foreach (var btn in spawnedMoveButtons)
            btn.interactable = interactable;
    }
}
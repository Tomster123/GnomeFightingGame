using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AdaptivePerformance.Provider;
using UnityEngine.UI;

public class BattleSystem : MonoBehaviour
{
    private enum BattleState { Start, PlayerTurn, Busy, Won, Lost }

    [Header("Setup")]
    [SerializeField] private BattleSpawner spawner;
    [SerializeField] private List<CreatureData> playerPartyData = new List<CreatureData>();
    [SerializeField] private CreatureData enemyData;

    [Header("UI")]
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private Slider playerHpSlider;
    [SerializeField] private TMP_Text enemyNameText;
    [SerializeField] private Slider enemyHpSlider;
    [SerializeField] private TMP_Text logText;
    [SerializeField] private Transform moveButtonContainer;
    [SerializeField] private Button moveButtonPrefab;
    [SerializeField] private GameObject bagPanel;
    [SerializeField] private Transform bagSlotContainer;
    [SerializeField] private Button bagSlotButtonPrefab;

    private BattleState state = BattleState.Start;
    private BattleCreature player;
    private FighterView playerView;
    private BattleCreature enemy;
    private FighterView enemyView;


    
    private readonly List<BattleCreature> party = new List<BattleCreature>();
    private readonly List<Button> spawnedMoveButtons = new List<Button>();
    private readonly List<Button> spawnedBagButtons = new List<Button>();
    private BattleCreature ActivePlayer => party[activeIndex];

    private int activeIndex = 0;
    private bool isForcedSwitch = false;

    private void Start()
    {
        if (bagPanel != null)
        {
            bagPanel.SetActive(false);
        }
        StartCoroutine(SetupBattle());
    }

    private void InitParty()
    {
        party.Clear();
        foreach(var data in playerPartyData)
        {
            if (data != null)
                party.Add(new BattleCreature(data)); 
        }

        activeIndex = 0;
    }

    private IEnumerator SetupBattle()
    {
        // Load from GameManager instead of hardcoded inspector values
        if (GameManager.instance != null)
        {
            playerPartyData = GameManager.instance.PlayerParty;
            enemyData = GameManager.instance.SelectedLevel.enemyCreature;
        }

        InitParty();

        if (party.Count == 0)
        {
            logText.text = "No creatures in player party!";
            yield break;
        }

        CreatureData leadData = ActivePlayer.Data;
        (player, playerView, enemy, enemyView) = spawner.SpawnFighters(leadData, enemyData);

        player = ActivePlayer;
        playerView.Bind(player, false);

        RefreshPlayerHUD();
        enemyNameText.text = enemy.Data.creatureName;
        enemyHpSlider.maxValue = enemy.Data.maxHP;
        RefreshHPBars();

        BuildMoveButtons();

        logText.text = $"Level {GameManager.instance?.SelectedLevel?.levelNumber ?? 1}: A wild {enemy.Data.creatureName} appeared!";
        yield return new WaitForSeconds(1.2f);

        BeginPlayerTurn();
    }

    private void RefreshPlayerHUD()
    {
        playerNameText.text = player.Data.creatureName;
        playerHpSlider.maxValue = player.Data.maxHP;
        playerHpSlider.value = player.CurrentHP;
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
        isForcedSwitch = false;
        SetMoveButtonsInteractable(true);
        logText.text = $"Choose a move for {player.Data.creatureName}!";
    }

    public void OpenBag()
    {
        OpenBagInternal(false);
    }

    private void OpenBagInternal(bool forced)
    {
        if (!forced && state != BattleState.PlayerTurn) return;
        if (bagPanel == null) return;

        isForcedSwitch = forced;
        SetMoveButtonsInteractable(false);
        bagPanel.SetActive(true);
        RebuildBagSlots();
        logText.text = forced
            ? $"{player.Data.creatureName} fainted! Choose another creature."
            : "Choose a creature to switch in";
    }

    public void CloseBag()
    {
        if (isForcedSwitch) return;
        if (bagPanel != null);
        bagPanel.SetActive(false);

        if(state == BattleState.PlayerTurn)
            BeginPlayerTurn();
    }

    private void RebuildBagSlots()
    {
        foreach (var btn in spawnedBagButtons)
            Destroy(btn.gameObject);
        spawnedBagButtons.Clear();

        if (bagSlotContainer == null || bagSlotButtonPrefab == null) return;

        for (int i = 0; i < party.Count; i++)
        {
            int index = i;
            BattleCreature member = party[i];

            Button slotBtn = Instantiate(bagSlotButtonPrefab, bagSlotContainer);

            // Find the preview Image child on the slot button
            Image previewIcon = slotBtn.transform.Find("Sprite")?.GetComponent<Image>();
            if (previewIcon != null && member.Data != null)
            {
                previewIcon.sprite = member.Data.battleSprite;
                previewIcon.enabled = member.Data.battleSprite != null;
                previewIcon.color = member.IsFainted
                    ? new Color(0.5f, 0.5f, 0.5f, 0.6f)
                    : Color.white;
            }

            var label = slotBtn.GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                string status = member.IsFainted ? " [Fainted]" : (index == activeIndex ? " [Active]" : "");
                label.text = $"{member.Data.creatureName} ({member.CurrentHP}/{member.Data.maxHP}){status}";
            }

            bool canSwitch = !member.IsFainted && index != activeIndex;
            slotBtn.interactable = canSwitch;

            slotBtn.onClick.AddListener(() => OnSelectPartyMember(index));
            spawnedBagButtons.Add(slotBtn);
        }
    }

    private void OnSelectPartyMember(int newIndex)
    {
        if(newIndex < 0 || newIndex >= party.Count) return;
        if (newIndex == activeIndex || party[newIndex].IsFainted) return;

        if(bagPanel != null)
            bagPanel.SetActive(false);

        StartCoroutine(PerformSwitch(newIndex, isForcedSwitch));
        
    }

    private IEnumerator PerformSwitch(int newIndex, bool wasForced)
    {
        state = BattleState.Busy;

        if(!wasForced && !player.IsFainted)
        {
            logText.text = $"Come back, {player.Data.creatureName}!";
            yield return new WaitForSeconds(0.8f);
        }

        activeIndex = newIndex;
        player = ActivePlayer;

        playerView.Bind(player, false);
        RefreshPlayerHUD();
        RefreshHPBars();
        BuildMoveButtons();

        logText.text = $"Go, {player.Data.creatureName}!";
        yield return new WaitForSeconds(1f);

        if (wasForced)
        {
            isForcedSwitch = false;
            BeginPlayerTurn();
        }
        else
        {
            MoveData enemyMove = ChooseEnemyMove();
            yield return ExecuteAction(enemy, enemyView, player, playerView, enemyMove);

            if (enemy.IsFainted)
            {
                enemyView.PlayFaint();
                state = BattleState.Won;
                logText.text = $"{enemy.Data.creatureName} fainted! You Win!";
                yield break;
            }
            if (player.IsFainted)
            {
                yield return HandlePlayerFainted();
                yield break;
            }

            BeginPlayerTurn();
        }

    }

    private bool HasHealthyTeammate()
    {
        foreach(var member in party)
        {
            if (!member.IsFainted)
                return true;

        }
        return false;
    }

    private IEnumerator HandlePlayerFainted()
    {
        playerView.PlayFaint();
        yield return new WaitForSeconds(0.8f);

        if (HasHealthyTeammate())
        {
            OpenBagInternal(true);
        }
        else
        {
            state = BattleState.Lost;
            logText.text = "All your creatures fainted! You Lost!";
        }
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
            if (GameManager.instance != null && GameManager.instance.SelectedLevel != null)
            {
                LevelData lvl = GameManager.instance.SelectedLevel;
                if (lvl.unlocksNewCreature && !GameManager.instance.PlayerParty.Contains(lvl.rewardCreature))
                {
                    logText.text = $"{enemy.Data.creatureName} fainted! You won!\nNew ally unlocked: {lvl.rewardCreature.creatureName}!";
                }
                else
                {
                    logText.text = $"{enemy.Data.creatureName} fainted! You won!";
                }
            }
            else
            {
                logText.text = $"{enemy.Data.creatureName} fainted! You win!";
            }

            yield return new WaitForSeconds(2.5f);

            // Return to Level Select scene
            if (GameManager.instance != null)
                GameManager.instance.CompleteCurrentLevel();

            yield break;
        }

        if (player.IsFainted)
        {
            yield return HandlePlayerFainted();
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

        // 1. Damaging Moves (with Aim Sights bonusAccuracy)
        if (move.power > 0)
        {
            float hitChance = Mathf.Clamp(move.accuracy + attacker.bonusAccuracy, 5f, 100f);
            if (Random.Range(0f, 100f) > hitChance)
            {
                logText.text = $"{attacker.Data.creatureName}'s attack missed!";
                yield return new WaitForSeconds(1f);
                yield break;
            }

            int finalDamage = CalculateDamage(attacker, defender, move);
            defender.TakeDamage(finalDamage);
            RefreshHPBars();

            logText.text = $"{attacker.Data.creatureName} used {move.moveName}! Dealt {finalDamage} damage!";
            yield return new WaitForSeconds(1f);
        }

        // 2. Healing Moves (e.g., Healing Nova = 20%)
        if (move.healPercent > 0f)
        {
            int healAmount = Mathf.Max(1, Mathf.RoundToInt(attacker.Data.maxHP * move.healPercent));
            attacker.Heal(healAmount);
            RefreshHPBars();

            logText.text = $"{attacker.Data.creatureName} restored {healAmount} HP!";
            yield return new WaitForSeconds(1f);
        }

        // 3. Stat Buff Moves (Aim Sights, Pierce, War Cry)
        switch (move.buffType)
        {
            case StatBuffType.Attack:
                attacker.attackMultiplier += move.buffAmount;
                logText.text = $"{attacker.Data.creatureName}'s Attack rose!";
                yield return new WaitForSeconds(1f);
                break;

            case StatBuffType.Defense:
                attacker.defenseMultiplier += move.buffAmount;
                logText.text = $"{attacker.Data.creatureName}'s Defense rose!";
                yield return new WaitForSeconds(1f);
                break;

            case StatBuffType.Accuracy:
                attacker.bonusAccuracy += move.buffAmount;
                logText.text = $"{attacker.Data.creatureName}'s Accuracy rose!";
                yield return new WaitForSeconds(1f);
                break;
        }
    }

    private int CalculateDamage(BattleCreature attacker, BattleCreature defender, MoveData move)
    {
        float rawDamage = move.power * (attacker.Data.attack * attacker.attackMultiplier)
                          / Mathf.Max(1f, defender.Data.defense * defender.defenseMultiplier);

        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(rawDamage));
        return finalDamage;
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
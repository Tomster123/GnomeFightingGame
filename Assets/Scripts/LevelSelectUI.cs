using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelSelectUI : MonoBehaviour
{
    [Header("Top Bar")]
    [SerializeField] private TMP_Text progressionText; // e.g. "Progress: 1 / 7 Levels Beat"
    [SerializeField] private TMP_Text partyCountText;  // e.g. "Party Size: 1 / 4"
    [SerializeField] private Button resetProgressButton;

    [Header("Level Grid")]
    [SerializeField] private Transform levelButtonsContainer;
    [SerializeField] private Button levelButtonPrefab;

    [Header("Details Panel")]
    [SerializeField] private GameObject detailsPanel;
    [SerializeField] private TMP_Text detailTitleText;
    [SerializeField] private Image detailEnemySprite;
    [SerializeField] private TMP_Text detailEnemyNameText;
    [SerializeField] private TMP_Text detailDescriptionText;
    [SerializeField] private TMP_Text rewardText;
    [SerializeField] private Button fightButton;

    private LevelData activeSelectedLevel;

    private void Start()
    {
        if(detailsPanel != null)
            detailsPanel.SetActive(false);
        if (resetProgressButton != null)
            resetProgressButton.onClick.AddListener(() => GameManager.instance.ResetProgress());

        RefreshUI();
    }

    private void RefreshUI()
    {
        if (GameManager.instance == null) return;

        int totalLevels = GameManager.instance.AllLevels.Count;
        int completedCount = GameManager.instance.HighestUnlockedLevel - 1;
        progressionText.text = $"Progress: {completedCount} / {totalLevels} Levels Beaten.";
        partyCountText.text = $"Party: {GameManager.instance.PlayerParty.Count} Creatures";

        foreach (Transform child in levelButtonsContainer)
        {
            Destroy(child.gameObject);
        }

        // Build 7 level buttons
        foreach (LevelData level in GameManager.instance.AllLevels)
        {
            Button btn = Instantiate(levelButtonPrefab, levelButtonsContainer);

            // Text on button (e.g., "Level 1\nTitle")
            TMP_Text btnText = btn.GetComponentInChildren<TMP_Text>();
            if (btnText != null)
                btnText.text = $"Level {level.levelNumber}\n{level.levelTitle}";

            bool isUnlocked = level.levelNumber <= GameManager.instance.HighestUnlockedLevel;
            btn.interactable = isUnlocked;

            // Visual indicator if locked
            Image img = btn.GetComponent<Image>();
            if (img != null)
                img.color = isUnlocked ? Color.white : new Color(0.5f, 0.5f, 0.5f, 0.6f);

            LevelData capturedLevel = level;
            btn.onClick.AddListener(() => ShowLevelDetails(capturedLevel));
        }
    }

    private void ShowLevelDetails(LevelData level)
    {
        activeSelectedLevel = level;
        detailsPanel.SetActive(true);

        detailTitleText.text = $"Level {level.levelNumber}: {level.levelTitle}";
        detailEnemyNameText.text = $"Enemy: {level.enemyCreature.creatureName}";
        detailDescriptionText.text = level.enemyDescription;

        if (detailEnemySprite != null)
        {
            detailEnemySprite.sprite = level.enemyCreature.battleSprite;
            detailEnemySprite.preserveAspect = true;
        }

        // Show Reward if levels 1, 2, or 3
        if (level.unlocksNewCreature)
        {
            bool alreadyOwned = GameManager.instance.PlayerParty.Contains(level.rewardCreature);
            rewardText.text = alreadyOwned
                ? $"Reward: Already Obtained ({level.rewardCreature.creatureName})"
                : $"Completion Reward:\nUnlocks {level.rewardCreature.creatureName}!";
            rewardText.color = alreadyOwned ? Color.gray : Color.yellow;
        }
        else
        {
            rewardText.text = "Completion Reward:\nNext Level Unlocked!";
            rewardText.color = Color.white;
        }

        fightButton.onClick.RemoveAllListeners();
        fightButton.onClick.AddListener(() => GameManager.instance.SelectLevelAndLoad(level));
    }
}




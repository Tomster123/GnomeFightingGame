using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelSelectUI : MonoBehaviour
{
    [Header("Top Bar")]
    [SerializeField] private TMP_Text progressionText;
    [SerializeField] private TMP_Text partyCountText;
    [SerializeField] private Button resetProgressButton;

    [Header("Map Level Buttons (In Order 1 -> 7)")]
    [SerializeField] private List<Button> levelButtons = new List<Button>();

    [Header("Details Panel")]
    [SerializeField] private GameObject detailsPanel;
    [SerializeField] private TMP_Text detailTitleText;
    [SerializeField] private Image detailEnemySprite;
    [SerializeField] private TMP_Text detailEnemyNameText;
    [SerializeField] private TMP_Text detailDescriptionText;
    [SerializeField] private TMP_Text rewardText;
    [SerializeField] private Button fightButton;

    [Header("Campaign Victory Overlay")]
    [SerializeField] private GameObject campaignWinPanel;
    [SerializeField] private Button closeWinPanelButton;
    [SerializeField] private Button playAgainButton;

    private void Start()
    {
        if (detailsPanel != null)
            detailsPanel.SetActive(false);

        if (resetProgressButton != null)
        {
            resetProgressButton.onClick.RemoveAllListeners();
            resetProgressButton.onClick.AddListener(() =>
            {
                if (GameManager.instance != null)
                    GameManager.instance.ResetProgress();
            });
        }
        if (campaignWinPanel != null)
        {
            bool showWin = GameManager.instance != null && GameManager.instance.JustWonCampaign;
            campaignWinPanel.SetActive(showWin);

            if (showWin)
                GameManager.instance.ClearCampaignWinFlag();
        }

        if (closeWinPanelButton != null)
        {
            closeWinPanelButton.onClick.RemoveAllListeners();
            closeWinPanelButton.onClick.AddListener(() =>
            {
                if (campaignWinPanel != null)
                    campaignWinPanel.SetActive(false);
            });
        }

        if (playAgainButton != null)
        {
            playAgainButton.onClick.RemoveAllListeners();
            playAgainButton.onClick.AddListener(() =>
            {
                if (campaignWinPanel != null)
                    campaignWinPanel.SetActive(false);
                if (GameManager.instance != null)
                    GameManager.instance.ResetProgress();
            });
        }

        RefreshUI();
    }

    public void RefreshUI()
    {
        if (GameManager.instance == null) return;

        var levels = GameManager.instance.AllLevels;
        int totalLevels = levels.Count;
        int completedCount = Mathf.Clamp(GameManager.instance.HighestUnlockedLevel - 1, 0, totalLevels);

        if (progressionText != null)
            progressionText.text = $"{completedCount} / {totalLevels}";

        if (partyCountText != null)
            partyCountText.text = $"Party: {GameManager.instance.PlayerParty.Count} / 4";

        for (int i = 0; i < levelButtons.Count; i++)
        {
            Button btn = levelButtons[i];
            if (btn == null) continue;

            if (i >= levels.Count)
            {
                btn.gameObject.SetActive(false);
                continue;
            }

            btn.gameObject.SetActive(true);
            LevelData level = levels[i];

            bool isUnlocked = level.levelNumber <= GameManager.instance.HighestUnlockedLevel;
            btn.interactable = isUnlocked;

            Image img = btn.GetComponent<Image>();
            if (img != null && img.color.a > 0.01f)
            {
                img.color = isUnlocked ? Color.white : new Color(0.4f, 0.4f, 0.4f, 0.75f);
            }

            LevelData capturedLevel = level;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => ShowLevelDetails(capturedLevel));
        }
    }

    private void ShowLevelDetails(LevelData level)
    {
        if (level == null || GameManager.instance == null) return;

        if (detailsPanel != null)
            detailsPanel.SetActive(true);

        if (detailTitleText != null)
            detailTitleText.text = $"Level {level.levelNumber}: {level.levelTitle}";

        if (detailEnemyNameText != null && level.enemyCreature != null)
            detailEnemyNameText.text = $"Enemy: {level.enemyCreature.creatureName}";

        if (detailDescriptionText != null)
            detailDescriptionText.text = level.enemyDescription;

        if (detailEnemySprite != null && level.enemyCreature != null)
        {
            detailEnemySprite.sprite = level.enemyCreature.battleSprite;
            detailEnemySprite.preserveAspect = true;
        }

        if (rewardText != null)
        {
            if (level.unlocksNewCreature && level.rewardCreature != null)
            {
                bool alreadyOwned = GameManager.instance.PlayerParty.Contains(level.rewardCreature);
                rewardText.text = alreadyOwned
                    ? $"Reward Claimed: {level.rewardCreature.creatureName}"
                    : $"Reward: Unlocks {level.rewardCreature.creatureName}!";
            }
            else
            {
                rewardText.text = "Reward: Next Level Unlocked";
            }
        }

        if (fightButton != null)
        {
            LevelData capturedLevel = level;
            fightButton.onClick.RemoveAllListeners();
            fightButton.onClick.AddListener(() => GameManager.instance.SelectLevelAndLoad(capturedLevel));
        }
    }
}
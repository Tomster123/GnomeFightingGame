using UnityEngine;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("Progression Setup")]
    [SerializeField] private CreatureData starterCreature;
    [SerializeField] private List<LevelData> allLevels = new List<LevelData>();

    [Header("Scene Names")]
    [SerializeField] private string levelSelectSceneName = "LevelSelect";
    [SerializeField] private string battleSceneName = "BattleScene";

    //Runtime states
    public List<CreatureData> PlayerParty { get; private set; } = new List<CreatureData>();
    public int HighestUnlockedLevel { get; private set; } = 1;
    public LevelData SelectedLevel { get; private set; }
    public List<LevelData> AllLevels => allLevels;

    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeGame();
    }

    private void InitializeGame()
    {
        PlayerParty.Clear();
        if(starterCreature != null)
        {
            PlayerParty.Add(starterCreature);
        }

        HighestUnlockedLevel = PlayerPrefs.GetInt("HighestUnlockedLevel", 1);

        for (int i = 0; i < allLevels.Count; i++) 
        {
            LevelData lvl = allLevels[i];
            if(lvl.levelNumber < HighestUnlockedLevel && lvl.unlocksNewCreature)
            {
                if (!PlayerParty.Contains(lvl.rewardCreature))
                {
                    PlayerParty.Add(lvl.rewardCreature);
                }
            }
        }
    }

    public void SelectLevelAndLoad(LevelData level)
    {
        SelectedLevel = level;
        SceneManager.LoadScene(battleSceneName);
    }

    public void CompleteCurrentLevel()
    {
        if (SelectedLevel == null) return;

        if(SelectedLevel.levelNumber == HighestUnlockedLevel)
        {
            if(SelectedLevel.unlocksNewCreature && !PlayerParty.Contains(SelectedLevel.rewardCreature))
            {
                PlayerParty.Add(SelectedLevel.rewardCreature);
            }

            HighestUnlockedLevel = Mathf.Min(HighestUnlockedLevel + 1, allLevels.Count + 1);
            PlayerPrefs.SetInt("HighestUnlockedLevel", HighestUnlockedLevel);
            PlayerPrefs.Save();
        }

        SceneManager.LoadScene(levelSelectSceneName);
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
        InitializeGame();
        SceneManager.LoadScene(levelSelectSceneName);
    }

}

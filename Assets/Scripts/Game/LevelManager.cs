using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Ustawienia poziomu")]
    public int levelNumber = 1;
    public string mainMenuSceneName = "MainMenu";

    [Header("Referencje na scenie")]
    public LevelExit levelExit;
    public TMP_Text dotsCounterText;

    private int totalDots;
    private int collectedDots;
    private bool levelFinished = false;

    private const string CurrentLevelKey = "CurrentUnlockedLevel";
    private const string CompletedPrefix = "LevelCompleted_";

    private void Awake()
    {
        Instance = this;
    }

    public void SetTotalDots(int count)
    {
        totalDots = count;
        collectedDots = 0;
        UpdateCounterUI();

        if (levelExit != null)
            levelExit.SetUnlocked(totalDots == 0);
    }

    public void CollectDot()
    {
        if (levelFinished)
            return;

        collectedDots++;
        UpdateCounterUI();

        if (collectedDots >= totalDots && levelExit != null)
        {
            levelExit.SetUnlocked(true);
        }
    }

    private void UpdateCounterUI()
    {
        if (dotsCounterText != null)
            dotsCounterText.text = $"{collectedDots} / {totalDots}";
    }

    public void FinishLevel()
    {
        if (levelFinished)
            return;

        levelFinished = true;

        PlayerPrefs.SetInt(CompletedPrefix + levelNumber, 1);

        int nextLevel = levelNumber + 1;
        int savedCurrent = PlayerPrefs.GetInt(CurrentLevelKey, 1);
        if (nextLevel > savedCurrent)
            PlayerPrefs.SetInt(CurrentLevelKey, nextLevel);

        PlayerPrefs.Save();

        CameraFocusController.LevelToFocusOnReturn = levelNumber;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
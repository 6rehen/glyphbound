using UnityEngine;
using UnityEngine.UI;

public class LevelProgressManager : MonoBehaviour
{
    public enum MaskVisualState
    {
        Locked,
        Current,
        Completed
    }

    [Header("Sprite'y 3 stanów maski")]
    public Sprite lockedSprite;
    public Sprite currentWhiteSprite;
    public Sprite completedBlueSprite;

    [Header("Ustawienia postępu")]
    public int startingCurrentLevel = 1;

    private const string CurrentLevelKey = "CurrentUnlockedLevel";
    private const string CompletedPrefix = "LevelCompleted_";

    public int CurrentLevel { get; private set; }
    public int TotalLevels { get; private set; }

    private void Awake()
    {
        if (!PlayerPrefs.HasKey(CurrentLevelKey))
        {
            PlayerPrefs.SetInt(CurrentLevelKey, Mathf.Max(1, startingCurrentLevel));
            PlayerPrefs.Save();
        }

        CurrentLevel = PlayerPrefs.GetInt(CurrentLevelKey, 1);
    }

    public void ApplyStatesToMasks(Button[] maskButtons)
    {
        if (maskButtons == null || maskButtons.Length == 0)
            return;

        TotalLevels = maskButtons.Length;
        CurrentLevel = Mathf.Clamp(PlayerPrefs.GetInt(CurrentLevelKey, 1), 1, TotalLevels);

        for (int i = 0; i < maskButtons.Length; i++)
        {
            int levelNumber = i + 1;
            MaskVisualState state = GetLevelState(levelNumber);

            Image img = maskButtons[i].GetComponent<Image>();
            if (img == null)
                img = maskButtons[i].GetComponentInChildren<Image>();

            if (img != null)
                img.sprite = GetSpriteForState(state);
        }
    }

    public MaskVisualState GetLevelState(int levelNumber)
    {
        if (PlayerPrefs.GetInt(CompletedPrefix + levelNumber, 0) == 1)
            return MaskVisualState.Completed;

        if (levelNumber == CurrentLevel)
            return MaskVisualState.Current;

        return MaskVisualState.Locked;
    }

    public bool IsLevelPlayable(int levelNumber)
    {
        MaskVisualState state = GetLevelState(levelNumber);
        return state == MaskVisualState.Current || state == MaskVisualState.Completed;
    }

    public Sprite GetSpriteForState(MaskVisualState state)
    {
        switch (state)
        {
            case MaskVisualState.Completed:
                return completedBlueSprite;
            case MaskVisualState.Current:
                return currentWhiteSprite;
            default:
                return lockedSprite;
        }
    }

    public void CompleteLevel(int completedLevelNumber)
    {
        PlayerPrefs.SetInt(CompletedPrefix + completedLevelNumber, 1);

        int nextLevel = completedLevelNumber + 1;
        int savedCurrent = PlayerPrefs.GetInt(CurrentLevelKey, 1);
        if (nextLevel > savedCurrent)
            PlayerPrefs.SetInt(CurrentLevelKey, nextLevel);

        PlayerPrefs.Save();
        CurrentLevel = PlayerPrefs.GetInt(CurrentLevelKey, 1);
    }

    [ContextMenu("Zresetuj postęp (ustaw poziom 1 jako aktualny)")]
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(CurrentLevelKey);
        for (int i = 1; i <= 100; i++)
        {
            PlayerPrefs.DeleteKey(CompletedPrefix + i);
        }
        PlayerPrefs.SetInt(CurrentLevelKey, Mathf.Max(1, startingCurrentLevel));
        PlayerPrefs.Save();
        CurrentLevel = Mathf.Max(1, startingCurrentLevel);
    }
}
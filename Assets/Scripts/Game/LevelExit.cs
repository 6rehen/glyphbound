using UnityEngine;

public class LevelExit : MonoBehaviour
{
    [Header("Wygląd zamkniętego i otwartego wyjścia")]
    public SpriteRenderer exitRenderer;
    public Color lockedColor = new Color(1f, 1f, 1f, 0.25f);
    public Color unlockedColor = new Color(0.3f, 0.9f, 1f, 1f);

    private bool isUnlocked = false;

    private void Awake()
    {
        if (exitRenderer == null)
            exitRenderer = GetComponent<SpriteRenderer>();

        SetUnlocked(false);
    }

    public void SetUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (exitRenderer != null)
            exitRenderer.color = unlocked ? unlockedColor : lockedColor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isUnlocked || (!other.CompareTag("Player") && other.name != "Player"))
            return;

        if (LevelManager.Instance != null)
            LevelManager.Instance.FinishLevel();
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CameraFocusController : MonoBehaviour
{
    public static int LevelToFocusOnReturn = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        LevelToFocusOnReturn = -1;
    }

    [Header("Посилання")]
    public Transform gridContainer;
    public LevelProgressManager progressManager;

    [Header("Напис рівня (картинка зверху)")]
    [Tooltip("UI Image на ScreenHUDCanvas, куди підставляється картинка рівня")]
    public Image levelTitleImage;
    [Tooltip("Масив спрайтів написів: Елемент 0 = Level I, Елемент 1 = Level II і т.д.")]
    public Sprite[] levelTitleSprites;

    [Header("Підказка стану (текст знизу)")]
    public TMP_Text levelStatusText;

    [Header("Стрілки навігації")]
    public Button prevLevelButton;
    public Button nextLevelButton;

    [Header("Рівні")]
    public string level1SceneName = "Level1";

    [Header("Налаштування наближення")]
    [Tooltip("Позиція Z камери на загальному плані (має збігатися з Target Z у MenuIntroController)")]
    public float overviewZ = -2.5f;
    public float zoomZ = 1.7f;
    public float offsetX = 0f;
    public float zoomDuration = 0.6f;
    public float switchDuration = 0.35f;

    private Vector3 overviewPosition;
    private bool isIntroFinished = false;
    private bool isZoomedIn = false;
    private bool isMoving = false;
    private int selectedLevel = -1;

    private Coroutine moveCoroutine;
    private CanvasGroup gridCanvasGroup;
    private Button[] maskButtons;

    private void Start()
    {
        SetLevelVisualsVisible(false);
        SetNavigationArrowsVisible(false);

        if (prevLevelButton != null)
            prevLevelButton.onClick.AddListener(SelectPreviousLevel);

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(SelectNextLevel);

        gridCanvasGroup = gridContainer.GetComponent<CanvasGroup>();
        if (gridCanvasGroup == null)
            gridCanvasGroup = gridContainer.gameObject.AddComponent<CanvasGroup>();

        isIntroFinished = false;
        SetGridRaycasts(false);

        maskButtons = gridContainer.GetComponentsInChildren<Button>();
        for (int i = 0; i < maskButtons.Length; i++)
        {
            int levelNumber = i + 1;
            Transform maskTransform = maskButtons[i].transform;
            maskButtons[i].onClick.AddListener(() => OnMaskClicked(maskTransform, levelNumber));
        }

        RefreshMaskStates();

        // Якщо повернулися після проходження рівня — одразу фокусуємося на цій масці
        if (LevelToFocusOnReturn > 0 && maskButtons.Length > 0)
        {
            int targetLevel = Mathf.Clamp(LevelToFocusOnReturn, 1, maskButtons.Length);
            LevelToFocusOnReturn = -1;

            Canvas.ForceUpdateCanvases();

            overviewPosition = new Vector3(transform.position.x, transform.position.y, overviewZ);
            isIntroFinished = true;
            isZoomedIn = true;
            isMoving = false;
            selectedLevel = targetLevel;

            Transform targetMask = maskButtons[targetLevel - 1].transform;
            transform.position = new Vector3(
                targetMask.position.x + offsetX,
                targetMask.position.y,
                zoomZ
            );

            UpdateLevelVisuals(selectedLevel);
            SetLevelVisualsVisible(true);
            UpdateNavigationArrows();
            SetOnlySelectedMaskRaycastable(selectedLevel - 1);
            SetGridRaycasts(true);
        }
    }

    public void RefreshMaskStates()
    {
        if (progressManager != null && maskButtons != null)
            progressManager.ApplyStatesToMasks(maskButtons);
    }

    private void Update()
    {
        if (!isZoomedIn || isMoving)
            return;

        if (IsEscapePressed())
            ZoomOut();
        else if (IsLeftPressed())
            SelectPreviousLevel();
        else if (IsRightPressed())
            SelectNextLevel();
    }

    private bool IsEscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    private bool IsLeftPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A);
#endif
    }

    private bool IsRightPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D);
#endif
    }

    public void EnableMaskSelection()
    {
        isIntroFinished = true;
        RefreshMaskStates();
        SetAllMasksRaycastable(true);
        SetGridRaycasts(true);
    }

    private void OnMaskClicked(Transform targetMask, int levelNumber)
    {
        if (!isIntroFinished || isMoving)
            return;

        if (!isZoomedIn)
        {
            overviewPosition = transform.position;
            isZoomedIn = true;
            FocusOnLevel(levelNumber, zoomDuration);
        }
        else if (levelNumber == selectedLevel)
        {
            LaunchLevel(levelNumber);
        }
    }

    public void SelectPreviousLevel()
    {
        if (!isZoomedIn || isMoving || selectedLevel <= 1)
            return;

        FocusOnLevel(selectedLevel - 1, switchDuration);
    }

    public void SelectNextLevel()
    {
        if (!isZoomedIn || isMoving || selectedLevel >= maskButtons.Length)
            return;

        FocusOnLevel(selectedLevel + 1, switchDuration);
    }

    private void FocusOnLevel(int levelNumber, float duration)
    {
        selectedLevel = levelNumber;
        Transform targetMask = maskButtons[levelNumber - 1].transform;

        SetGridRaycasts(false);
        SetOnlySelectedMaskRaycastable(levelNumber - 1);
        UpdateNavigationArrows();
        SetLevelVisualsVisible(false);

        Vector3 targetPos = new Vector3(
            targetMask.position.x + offsetX,
            targetMask.position.y,
            zoomZ
        );

        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);

        moveCoroutine = StartCoroutine(MoveCameraRoutine(targetPos, true, duration));
    }

    private void UpdateLevelVisuals(int levelNumber)
    {
        int spriteIndex = levelNumber - 1;
        if (levelTitleImage != null)
        {
            if (levelTitleSprites != null && spriteIndex >= 0 && spriteIndex < levelTitleSprites.Length && levelTitleSprites[spriteIndex] != null)
            {
                levelTitleImage.sprite = levelTitleSprites[spriteIndex];
                levelTitleImage.enabled = true;
            }
            else
            {
                levelTitleImage.enabled = false;
            }
        }

        if (levelStatusText == null)
            return;

        if (progressManager == null)
        {
            levelStatusText.text = "Click to start playing";
            return;
        }

        var state = progressManager.GetLevelState(levelNumber);

        switch (state)
        {
            case LevelProgressManager.MaskVisualState.Current:
                levelStatusText.text = "Click to start playing";
                break;

            case LevelProgressManager.MaskVisualState.Completed:
                levelStatusText.text = "Completed! Click to play again";
                break;

            default:
                levelStatusText.text = "Complete the previous level to unlock this one";
                break;
        }
    }

    private void LaunchLevel(int levelNumber)
    {
        if (progressManager != null && !progressManager.IsLevelPlayable(levelNumber))
            return;

        LevelToFocusOnReturn = levelNumber;

        if (levelNumber == 1)
            SceneManager.LoadScene(level1SceneName);
        else
            Debug.Log("Launch level " + levelNumber);
    }

    public void ZoomOut()
    {
        if (!isZoomedIn || isMoving)
            return;

        isZoomedIn = false;
        selectedLevel = -1;
        SetGridRaycasts(false);
        SetNavigationArrowsVisible(false);
        SetLevelVisualsVisible(false);

        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);

        moveCoroutine = StartCoroutine(MoveCameraRoutine(overviewPosition, false, zoomDuration));
    }

    private IEnumerator MoveCameraRoutine(Vector3 targetPos, bool zoomingIn, float duration)
    {
        isMoving = true;
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;

        if (zoomingIn)
        {
            UpdateLevelVisuals(selectedLevel);
            SetLevelVisualsVisible(true);
            SetGridRaycasts(true);
        }
        else
        {
            SetAllMasksRaycastable(true);
            SetGridRaycasts(true);
        }
    }

    private void SetLevelVisualsVisible(bool state)
    {
        if (levelTitleImage != null)
            levelTitleImage.gameObject.SetActive(state);

        if (levelStatusText != null)
            levelStatusText.gameObject.SetActive(state);
    }

    private void UpdateNavigationArrows()
    {
        if (prevLevelButton != null)
            prevLevelButton.gameObject.SetActive(selectedLevel > 1);

        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(selectedLevel < maskButtons.Length);
    }

    private void SetNavigationArrowsVisible(bool state)
    {
        if (prevLevelButton != null)
            prevLevelButton.gameObject.SetActive(state);

        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(state);
    }

    private void SetGridRaycasts(bool state)
    {
        if (gridCanvasGroup != null)
            gridCanvasGroup.blocksRaycasts = state;
    }

    private void SetOnlySelectedMaskRaycastable(int selectedIndex)
    {
        for (int i = 0; i < maskButtons.Length; i++)
        {
            if (maskButtons[i].targetGraphic != null)
                maskButtons[i].targetGraphic.raycastTarget = (i == selectedIndex);
        }
    }

    private void SetAllMasksRaycastable(bool state)
    {
        for (int i = 0; i < maskButtons.Length; i++)
        {
            if (maskButtons[i].targetGraphic != null)
                maskButtons[i].targetGraphic.raycastTarget = state;
        }
    }
}
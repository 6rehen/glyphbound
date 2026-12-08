using UnityEngine;
using System.Collections;

public class MenuIntroController : MonoBehaviour
{
    [Header("Спрайти ліан у світі")]
    [SerializeField] private Transform leftVine;
    [SerializeField] private Transform rightVine;
    [SerializeField] private float vineSlideDistance = 8f;

    [Header("Камера (Політ по Z)")]
    [SerializeField] private Transform mainCamera;
    [SerializeField] private float startZ = -10f;
    [SerializeField] private float targetZ = -2.5f;

    [Header("Налаштування анімації")]
    [SerializeField] private float animationDuration = 1.3f;

    public CameraFocusController cameraFocus;
    private bool isTriggered = false;

    private void Start()
    {
        // Якщо повернулися після рівня — пропускаємо ліани та початковий відліт камери
        if (CameraFocusController.LevelToFocusOnReturn > 0)
        {
            isTriggered = true;

            if (leftVine != null)
                leftVine.gameObject.SetActive(false);

            if (rightVine != null)
                rightVine.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isTriggered)
        {
            StartIntroAnimation();
        }
    }

    public void StartIntroAnimation()
    {
        if (isTriggered) return;
        isTriggered = true;

        StartCoroutine(AnimateIntro25D());
    }

    private IEnumerator AnimateIntro25D()
    {
        float elapsed = 0f;

        Vector3 leftStartPos = leftVine.position;
        Vector3 rightStartPos = rightVine.position;

        Vector3 leftTargetPos = leftStartPos + new Vector3(-vineSlideDistance, 0f, 0f);
        Vector3 rightTargetPos = rightStartPos + new Vector3(vineSlideDistance, 0f, 0f);

        Vector3 camStartPos = new Vector3(mainCamera.position.x, mainCamera.position.y, startZ);
        Vector3 camTargetPos = new Vector3(mainCamera.position.x, mainCamera.position.y, targetZ);

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;

            float smoothT = Mathf.Sin(t * Mathf.PI * 0.5f);

            leftVine.position = Vector3.Lerp(leftStartPos, leftTargetPos, smoothT);
            rightVine.position = Vector3.Lerp(rightStartPos, rightTargetPos, smoothT);

            mainCamera.position = Vector3.Lerp(camStartPos, camTargetPos, smoothT);

            yield return null;
        }

        leftVine.position = leftTargetPos;
        rightVine.position = rightTargetPos;
        mainCamera.position = camTargetPos;

        leftVine.gameObject.SetActive(false);
        rightVine.gameObject.SetActive(false);

        if (cameraFocus is not null)
            cameraFocus.EnableMaskSelection();
    }
}
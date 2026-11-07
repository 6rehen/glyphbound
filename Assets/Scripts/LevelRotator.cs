using System.Collections;
using UnityEngine;

public class LevelRotator : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 300f;
    private bool isRotating = false;
    private GridFall playerGridFall;

    void Start()
    {
        // Знаходимо скрипт руху гравця при старті
        playerGridFall = GetComponentInChildren<GridFall>();
    }

    void Update()
    {
        // 1. Якщо рівень вже крутиться — ігноруємо ввід
        if (isRotating) return;

        // 2. ЯКЩО ГРАВЕЦЬ У ПОЛЬОТІ — ЗАБОРОНЯЄМО ПОВОРОТ
        if (playerGridFall != null && playerGridFall.IsMoving) return;

        // Обробка повороту лише коли кубик не рухається
        if (Input.GetKeyDown(KeyCode.A))
        {
            StartCoroutine(RotateLevel(90f));
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            StartCoroutine(RotateLevel(-90f));
        }
    }

    private IEnumerator RotateLevel(float angle)
    {
        isRotating = true;
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(0, 0, angle);
        float progress = 0f;

        while (progress < 1f)
        {
            progress += Time.deltaTime * (rotationSpeed / 90f);
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, progress);
            yield return null;
        }

        transform.rotation = endRotation;
        isRotating = false;

        // Після завершення повороту запускаємо падіння
        if (playerGridFall != null)
        {
            playerGridFall.StartFalling();
        }
    }
}
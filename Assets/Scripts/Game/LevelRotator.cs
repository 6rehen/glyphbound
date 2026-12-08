using System.Collections;
using UnityEngine;

public class LevelRotator : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 300f;
    private bool isRotating = false;
    private GridFall playerGridFall;

    void Start()
    {
        playerGridFall = GetComponentInChildren<GridFall>();
    }

    void Update()
    {
        if (isRotating) return;
        
        if (playerGridFall is not null && playerGridFall.IsMoving) return;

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

        if (playerGridFall is not null)
        {
            playerGridFall.StartFalling();
        }
    }
}
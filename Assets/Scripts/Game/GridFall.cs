using System.Collections.Generic;
using UnityEngine;

public class GridFall : MonoBehaviour
{
    [Header("Налаштування")]
    [SerializeField] private float speed = 20f;
    [SerializeField] private LayerMask wallLayer;

    private bool isMoving = false;

    public bool IsMoving => isMoving;
    public Vector2 MoveDirection => isMoving ? ((Vector2)targetPos - (Vector2)transform.position).normalized : Vector2.down;

    private Vector3 targetPos;
    private readonly List<RaycastHit2D> hitResults = new List<RaycastHit2D>();

    public void StartFalling()
    {
        if (isMoving) return;

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(wallLayer);
        filter.useTriggers = false; // Ігноруємо крапочки, пастки та вихід

        hitResults.Clear();
        int hitCount = Physics2D.BoxCast(
            transform.position,
            new Vector2(0.7f, 0.7f),
            0f,
            Vector2.down,
            filter,
            hitResults,
            50f
        );

        if (hitCount > 0)
        {
            RaycastHit2D hit = hitResults[0];

            if (hit.distance <= 0.01f)
            {
                Debug.LogWarning($"Кубик зачепився краєм за стіну: {hit.collider.name}");
                return;
            }

            float targetY = hit.point.y + 0.5f;
            targetPos = new Vector3(transform.position.x, targetY, transform.position.z);

            if (Vector3.Distance(transform.position, targetPos) > 0.05f)
            {
                isMoving = true;
            }
        }
    }

    private void Update()
    {
        if (!isMoving) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.001f)
        {
            transform.position = targetPos;
            isMoving = false;
        }
    }
}
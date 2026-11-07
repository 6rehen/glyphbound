using UnityEngine;

public class GridFall : MonoBehaviour
{
    [Header("Налаштування")]
    [SerializeField] private float speed = 20f;
    [SerializeField] private LayerMask wallLayer;

    private bool isMoving = false;
    
    // Публічна властивість для перевірки з інших скриптів
    public bool IsMoving => isMoving;
    // Додайте цей рядок у GridFall.cs поруч із public bool IsMoving:
    public Vector2 MoveDirection => isMoving ? ((Vector2)targetPos - (Vector2)transform.position).normalized : Vector2.down;
    
    private Vector3 targetPos;

    public void StartFalling()
    {
        if (isMoving) return;

        RaycastHit2D hit = Physics2D.BoxCast(
            transform.position, 
            new Vector2(0.8f, 0.8f), 
            0f, 
            Vector2.down, 
            50f, 
            wallLayer
        );

        if (hit.collider != null)
        {
            Vector3 calculatedTarget = transform.position + (Vector3)(Vector2.down * hit.distance);
            
            float snapX = Mathf.Floor(calculatedTarget.x) + 0.5f;
            float snapY = Mathf.Floor(calculatedTarget.y) + 0.5f;

            targetPos = new Vector3(snapX, snapY, transform.position.z);

            if (Vector3.Distance(transform.position, targetPos) > 0.1f)
            {
                isMoving = true;
            }
        }
    }

    void Update()
    {
        if (!isMoving) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.001f)
        {
            transform.position = targetPos;
            isMoving = false; // Тут кубик зупиняється!
        }
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class Trap : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Player")
        {
            GridFall player = other.GetComponent<GridFall>();

            if (player != null && player.IsMoving)
            {
                // transform.up — це напрямок вістря шипа
                // Vector2.Dot порівнює напрямок руху гравця і напрямок шипа
                float dot = Vector2.Dot(player.MoveDirection, transform.up);

                // Якщо гравець летить НАЗУСТРІЧ вістрю (dot < -0.5) — смерть
                if (dot < -0.5f)
                {
                    Restart();
                }
                // Якщо летить вздовж стіни (dot ≈ 0) — гравець живий!
            }
            else
            {
                // Якщо приземлився прямо на шип
                Restart();
            }
        }
    }

    private void Restart()
    {
        Debug.Log("Гравець зачепив пастку!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
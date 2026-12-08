using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

public class TrapTilemap : MonoBehaviour
{
    private Tilemap tilemap;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckTrapCollision(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        CheckTrapCollision(other);
    }

    private void CheckTrapCollision(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.name != "Player") return;

        GridFall player = other.GetComponent<GridFall>();
        if (player == null) return;

        Vector3 checkPos = other.transform.position;
        if (player.IsMoving)
        {
            checkPos += (Vector3)player.MoveDirection * 0.3f;
        }

        Vector3Int cellPos = tilemap.WorldToCell(checkPos);

        if (!tilemap.HasTile(cellPos)) return;

        Matrix4x4 matrix = tilemap.GetTransformMatrix(cellPos);
        Vector2 spikeUp = matrix.MultiplyVector(Vector3.up).normalized;

        if (player.IsMoving)
        {
            float dot = Vector2.Dot(player.MoveDirection, spikeUp);

            if (dot < -0.5f)
            {
                Restart();
            }
        }
        else
        {
            Restart();
        }
    }

    private void Restart()
    {
        Debug.Log("Гравець зачепив пастку на Tilemap!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
using UnityEngine;

public class Goal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Перевіряємо, чи це гравець торкнувся фінішу
        if (other.name == "Player")
        {
            Debug.Log("ПЕРЕМОГА! Рівень пройдено!");
        }
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.up * (speed * Time.deltaTime), Space.Self);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Player")
        {
            Debug.Log("The player has been destroyed by a shell!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if (!other.isTrigger) 
        {
            Destroy(gameObject);
        }
    }
}
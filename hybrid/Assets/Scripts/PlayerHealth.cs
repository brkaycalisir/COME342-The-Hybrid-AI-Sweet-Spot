using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Die();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Lava"))
        {
            Die();
        }

        if (other.CompareTag("Win"))
        {
            Win();
        }
    }

    void Die()
    {
        GameManager.instance.GameOver();
    }

    void Win()
    {
        GameManager.instance.Win();
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject winUI;

    public GameObject gameOverUI;

    void Awake()
    {
        instance = this;
    }

    public void GameOver()
    {
        gameOverUI.SetActive(true);
        Time.timeScale = 0f; // oyunu durdur
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    

    public void Win()
    {
        winUI.SetActive(true);
        Time.timeScale = 0f;
    }
}
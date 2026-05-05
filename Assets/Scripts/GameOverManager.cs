using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;   // lets EnemyChase call this easily
    public GameObject gameOverPanel;

    void Awake()
    {
        Instance = this;
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);   // show the panel
        Time.timeScale = 0f;             // freeze the game
    }

    public void Restart()
    {
        Time.timeScale = 1f;             // unfreeze
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // reload scene
    }
}
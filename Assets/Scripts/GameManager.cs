using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject gameOverUI;
    private int score;
    private bool isGameOver;

    void Start() { 
        score = 0;

        if (gameOverUI) gameOverUI.SetActive(false);
    }

    public void AddScore() {
        if (!isGameOver) {
            score++;
            scoreText.text = "Score: " + score;
        }
    }

    public void GameOver() {
        if (isGameOver) return;
        isGameOver = true;

        gameOverUI.SetActive(true);

        var spawner = FindObjectOfType<ObstacleSpawner>(); //stops fences from spawning after game ends
        if (spawner) spawner.enabled = false;

        foreach (var rb in FindObjectsOfType<Rigidbody2D>()) {  // freezes any obstacles already in the scene
            if (rb.gameObject.CompareTag("Obstacle")) {
                rb.velocity = Vector2.zero;
                rb.simulated = false;    
            }
        }
    }

    public void RestartGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadTitle() {
    Time.timeScale = 1f;
    UnityEngine.SceneManagement.SceneManager.LoadScene("TitleScene");
}

}

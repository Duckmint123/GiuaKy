using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public GameObject panel;                
    public TextMeshProUGUI scoreText;      

    void Start()
    {
        panel.SetActive(false);
    }

    public void ShowGameOver(int score)
    {
        panel.SetActive(true);

        scoreText.text = "Score: " + score;
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UI : MonoBehaviour
{
    public Slider healthSlider;
    public PlayerHealth playerHealth;
    public TextMeshProUGUI scoreText;
    void Start()
    {
        playerHealth.OnHealthChanged += UpdateHealthUI;
        healthSlider.maxValue = playerHealth.maxHealth;
        healthSlider.value = playerHealth.GetCurrentHealth();
        ScoreManager.instance.OnScoreChanged += UpdateScoreUI;
        UpdateScoreUI(ScoreManager.instance.GetScore());
    }
    void UpdateHealthUI(float current, float max)
    {
        healthSlider.maxValue = max;
        healthSlider.value = current;
    }
    void UpdateScoreUI(int score)
    {
        scoreText.text = "Score: " + score;
    }
}

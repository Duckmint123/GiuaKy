using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    private int score = 0;
    public System.Action<int> OnScoreChanged;
    void Awake()
    {
        instance = this;
    }
    public void AddScore(int amount)
    {
        score += amount;
        OnScoreChanged?.Invoke(score);
    }
    public int GetScore()
    {
        return score;
    }
}

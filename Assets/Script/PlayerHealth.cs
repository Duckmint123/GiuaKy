using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    private float currentHealth;

    private Animator animator;
    private bool isDead = false;
    [SerializeField] private GameOverUI gameOverUI;

    // event gửi cho UI
    public System.Action<float, float> OnHealthChanged;
    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth == 0)
        {
            Die();
        }
    }
    void Die()
{
    if (isDead) return;

    isDead = true;

    animator.SetTrigger("isDead");

    GetComponent<AnimationAndMovementController>().enabled = false;
    GetComponent<ShootingController>().enabled = false;
    gameOverUI.ShowGameOver(ScoreManager.instance.GetScore());
}
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
}

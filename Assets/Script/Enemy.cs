using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float speed = 3f;
    public float health = 20f;
    public float damage = 5f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;

    [Header("Combat")]
    [SerializeField] private LayerMask playerLayer;
    public int scoreValue = 1;

    private Transform player;
    private PlayerHealth playerHealth;
    private EnemyAnimation anim;
    private SpriteRenderer sr;

    private float attackTimer = 0f;
    private bool isStunned = false;
    private bool isDead = false;
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
        else
        {
            Debug.LogError("Không tìm thấy Player!");
        }
        anim = GetComponent<EnemyAnimation>();
        sr = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (isDead || isStunned || player == null) return;
        attackTimer += Time.deltaTime;
        MoveToPlayer();
        HandleRotation();
    }
    void MoveToPlayer()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > attackRange)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime
            );
            anim.PlayWalk(true);
        }
        else
        {
            anim.PlayWalk(false);
            if (attackTimer >= attackCooldown)
            {
                anim.PlayHit();
                AttackPlayer();
                attackTimer = 0f;
            }
        }
    }
    void HandleRotation()
    {
        if (sr == null) return;
        if (player.position.x > transform.position.x)
            sr.flipX = true;   
        else
            sr.flipX = false;
    }
    void AttackPlayer()
    {
        Collider2D hit = Physics2D.OverlapCircle(
            transform.position,
            attackRange,
            playerLayer
        );

        if (hit != null)
        {
            playerHealth?.TakeDamage(damage);
            Debug.Log("Đánh trúng player!");
        }
    }
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        health -= damage;
        anim.PlayGetElectric();
        if (health <= 0)
        {
            Die();
        }
    }
    public void Stun(float duration)
    {
        if (isDead) return;
        StopAllCoroutines();
        StartCoroutine(StunCoroutine(duration));
    }
    IEnumerator StunCoroutine(float duration)
    {
        isStunned = true;
        anim.PlayGetElectric();
        yield return new WaitForSeconds(duration);
        isStunned = false;
    }
    void Die()
    {
        isDead = true;
        anim.PlayDeath();
        ScoreManager.instance?.AddScore(scoreValue);
        Destroy(gameObject, 1.5f);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            TakeDamage(5f);
        }
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Laser"))
        {
            TakeDamage(Time.deltaTime * 10f);
            Stun(0.2f); 
        }
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}

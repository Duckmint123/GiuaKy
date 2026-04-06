using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Setup")]
    public Transform player;
    public GameObject enemyPrefab;
    [Header("Spawn Settings")]
    public float distance = 20f;
    public float spawnInterval = 3f;
    private float timer;
    private AnimationAndMovementController playerScript;
    void Start()
    {
        playerScript = player.GetComponent<AnimationAndMovementController>();

    if (playerScript == null)
    {
        Debug.LogError("Player KHÔNG có AnimationAndMovementController!");
        Debug.Log(player.name);
    }
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }
    void SpawnEnemy()
    {
    if (player == null || enemyPrefab == null || playerScript == null) return;
    float facing = playerScript.IsFacingRight() ? 1f : -1f;
    float dir = (Random.value < 0.5f) ? facing : -facing;
    Vector3 spawnPos = player.position + new Vector3(dir * distance, 0, 0);
    Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}

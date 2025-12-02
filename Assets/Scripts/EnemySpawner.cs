using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    [SerializeField] private GameObject[] enemyPrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnRadius = 8f;
    [SerializeField] private float initialSpawnInterval = 2f;
    [SerializeField] private int enemiesPerWave = 1;

    [Header("Scaling Over Time")]
    [SerializeField] private float spawnAcceleration = 0.95f;
    [SerializeField] private float difficultyIncreaseInterval = 30f;
    [SerializeField] private int maxEnemies = 300;

    private float spawnTimer;
    private float difficultyTimer;
    private float currentSpawnInterval;
    private List<GameObject> activeEnemies = new List<GameObject>();

    private float totalElapsedTime = 0f;

    private bool enemy3Unlocked = false;
    private bool enemy4Unlocked = false;

    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        currentSpawnInterval = initialSpawnInterval;
        spawnTimer = currentSpawnInterval;
        difficultyTimer = 0f;
    }

    void Update()
    {
        if (player == null) return;

        totalElapsedTime += Time.deltaTime;

        HandleEnemyUnlocks();

        activeEnemies.RemoveAll(e => e == null);

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f && activeEnemies.Count < maxEnemies)
        {
            SpawnWave();
            spawnTimer = currentSpawnInterval;
        }

        // Difficulty scaling
        difficultyTimer += Time.deltaTime;
        if (difficultyTimer >= difficultyIncreaseInterval)
        {
            difficultyTimer = 0f;
            currentSpawnInterval *= spawnAcceleration;
            enemiesPerWave += 1;
            Debug.Log($"Spawner leveled up: {currentSpawnInterval}s interval, {enemiesPerWave} enemies per wave");
        }
    }

    private void HandleEnemyUnlocks()
    {
        // Unlock enemy 3 at 2:30 (150 seconds)
        if (!enemy3Unlocked && totalElapsedTime >= 150f)
        {
            Debug.Log("Mid unlocked");
            enemy3Unlocked = true;
        }

        // Unlock enemy 4 at 4:00 (240 seconds)
        if (!enemy4Unlocked && totalElapsedTime >= 240f)
        {
            Debug.Log("Final unlocked");
            enemy4Unlocked = true;
        }
    }

    private void SpawnWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
            SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0) return;
        GameObject prefab;
        if (enemy3Unlocked)
        {
            prefab = enemyPrefabs[Random.Range(0, 3)];
        }
        else if (enemy4Unlocked)
        {
            prefab = enemyPrefabs[Random.Range(0, 4)];
        }
        else
        {
            prefab = enemyPrefabs[Random.Range(0, 2)];
        }
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        Vector3 spawnPos = player.position + (Vector3)(randomDirection * spawnRadius);

        GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
        activeEnemies.Add(enemy);
    }
}

using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    public Transform player;                    // Player reference
    [SerializeField] private GameObject[] enemyPrefabs;  // Enemies to spawn

    [Header("Spawn Settings")]
    [SerializeField] private float spawnRadius = 8f;     // Distance from player
    [SerializeField] private float initialSpawnInterval = 2f; // Time between spawns
    [SerializeField] private int enemiesPerWave = 1;     // Enemies per spawn

    [Header("Scaling Over Time")]
    [SerializeField] private float spawnAcceleration = 0.95f; // Multiplier for faster spawns
    [SerializeField] private float difficultyIncreaseInterval = 30f; // every X seconds
    [SerializeField] private int maxEnemies = 300;

    private float spawnTimer;
    private float difficultyTimer;
    private float currentSpawnInterval;
    private List<GameObject> activeEnemies = new List<GameObject>();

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

        // Clean up dead enemies
        activeEnemies.RemoveAll(e => e == null);

        // Spawn loop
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
            currentSpawnInterval *= spawnAcceleration; // spawns faster
            enemiesPerWave += 1; // spawns more enemies
            Debug.Log($"Spawner leveled up: {currentSpawnInterval}s interval, {enemiesPerWave} enemies per wave");
        }
    }

    private void SpawnWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
        {
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0) return;

        // Choose a random enemy prefab
        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        // Choose a random spawn position in a ring around player
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        Vector3 spawnPos = player.position + (Vector3)(randomDirection * spawnRadius);

        GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
        activeEnemies.Add(enemy);
    }
}

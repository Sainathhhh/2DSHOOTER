using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject enemyPrefab;
    public int poolSize = 10;

    [Header("Spawn Control")]
    public int minEnemiesAlive = 3;
    public float spawnRadius = 6f;
    public float checkInterval = 1f;

    private List<GameObject> enemyPool = new List<GameObject>();
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        CreatePool();
        InvokeRepeating(nameof(CheckAndSpawn), 0.5f, checkInterval);
    }

    void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab);
            enemy.SetActive(false);
            enemyPool.Add(enemy);
        }
    }

    void CheckAndSpawn()
    {
        int aliveCount = GetAliveEnemyCount();

        while (aliveCount < minEnemiesAlive)
        {
            SpawnEnemy();
            aliveCount++;
        }
    }

    void SpawnEnemy()
    {
        GameObject enemy = GetPooledEnemy();
        if (enemy == null) return;

        Vector2 spawnPos = (Vector2)player.position +
                           Random.insideUnitCircle.normalized * spawnRadius;

        enemy.transform.position = spawnPos;
        enemy.transform.rotation = Quaternion.identity;
        enemy.SetActive(true);
    }

    int GetAliveEnemyCount()
    {
        int count = 0;
        foreach (GameObject enemy in enemyPool)
        {
            if (enemy.activeInHierarchy)
                count++;
        }
        return count;
    }

    GameObject GetPooledEnemy()
    {
        foreach (GameObject enemy in enemyPool)
        {
            if (!enemy.activeInHierarchy)
                return enemy;
        }
        return null;
    }
}

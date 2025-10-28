using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 3.5f;
    public float minSpawnRadius = 8f;   // 최소 거리 (플레이어로부터)
    public float maxSpawnRadius = 10f;  // 최대 거리 (플레이어로부터)
    private float timer;

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        // ShooterScene이 아닐 땐 작동 금지
        if (SceneManager.GetActiveScene().name != "ShooterScene")
            return;

        if (enemyPrefab == null || player == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (player == null) return;

        // 플레이어 기준 랜덤 각도 방향의 바깥쪽 좌표 계산
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float distance = Random.Range(minSpawnRadius, maxSpawnRadius);
        Vector2 spawnPos = new Vector2(
            player.position.x + Mathf.Cos(angle) * distance,
            player.position.y + Mathf.Sin(angle) * distance
        );

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}

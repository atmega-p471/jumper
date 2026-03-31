using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    public GameObject platformPrefab;   // ссылка на префаб платформы
    public float spawnY = -2f;          // начальная Y координата первой платформы
    public float platformHeight = 2f;   // расстояние между платформами
    public int platformCount = 5;       // сколько платформ держать в пуле
    private List<GameObject> platforms = new List<GameObject>();
    private float lastSpawnY;
    public GameObject coinPrefab;   // префаб монетки
    public float coinSpawnChance = 0.3f; // шанс появления монетки (30%)

    void Start()
    {
        lastSpawnY = spawnY;
        // Создаём первые платформы
        for (int i = 0; i < platformCount; i++)
        {
            SpawnPlatform();
        }
    }

    void SpawnPlatform()
    {
        float xPos = Random.Range(-2.5f, 2.5f);
        Vector2 spawnPos = new Vector2(xPos, lastSpawnY);
        GameObject newPlatform = Instantiate(platformPrefab, spawnPos, Quaternion.identity);
        platforms.Add(newPlatform);
        lastSpawnY += platformHeight;

        if (Random.value < coinSpawnChance && coinPrefab != null)
        {
            Vector3 coinPos = newPlatform.transform.position + Vector3.up * 0.5f;
            Instantiate(coinPrefab, coinPos, Quaternion.identity);
        }
    }

    // Вызываем, когда игрок поднимается выше определённой границы
    public void CheckAndSpawn(float playerY)
    {
        // Если игрок поднялся выше половины экрана, спавним новую платформу
        if (playerY > Camera.main.transform.position.y + 2f)
        {
            SpawnPlatform();
            // Удаляем самую нижнюю платформу
            if (platforms.Count > platformCount)
            {
                GameObject bottom = platforms[0];
                platforms.RemoveAt(0);
                Destroy(bottom);
            }
        }
    }
}
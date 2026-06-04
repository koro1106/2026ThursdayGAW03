using UnityEngine;
/// <summary>
/// 敵生成
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;

    [Header("生成間隔")]
    [SerializeField] float spawnInterval = 2f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();

            timer = 0f;
        }
    }

    /// <summary>
    /// 敵生成
    /// </summary>
    void SpawnEnemy()
    {
        // Xをランダム
        float randomX = Random.Range(-6f, 6f);

        Vector2 spawnPos =
            new Vector2(randomX, 13f);

        Instantiate(
            enemyPrefab,
            spawnPos,
            Quaternion.identity);
    }
}

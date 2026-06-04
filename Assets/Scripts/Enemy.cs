using UnityEngine;
/// <summary>
/// 敵HP管理
/// </summary>
public class Enemy : MonoBehaviour
{
    [Header("敵HP")]
    [SerializeField] int hp = 30;

    GameManager gameManager;

    [Header("ゲームオーバー判定ライン")]
    [SerializeField] float gameOverY = -12f;

    [SerializeField] float moveSpeed = 3f;

    void Awake()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }
    void Update()
    {
        // 下まで落ちたらゲームオーバー
        if (transform.position.y <= gameOverY)
        {
            gameManager.GameOver();
            Destroy(gameObject);
        }

        transform.Translate(
      Vector2.down * moveSpeed * Time.deltaTime);

        if (transform.position.y <= gameOverY)
        {
            gameManager.GameOver();
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// ダメージ受ける
    /// </summary>
    public void TakeDamage(int damage)
    {
        hp -= damage;

        Debug.Log("敵HP : " + hp);

        // HP0以下で消える
        if (hp <= 0)
        {
            gameManager.EnemyDefeated();
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Die();
        }
    }

    void Die()
    {
        gameManager.EnemyDefeated();
        Destroy(gameObject);
    }
}

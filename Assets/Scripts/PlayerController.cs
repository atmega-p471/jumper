using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;

    private Rigidbody2D rb;
    private bool isGrounded = false;
    private bool collisionEnabled = true;
    private float collisionDisableTimer = 0f;

    private int playerLayer;
    private int platformLayer;

    [Header("Spawner")]
    public PlatformSpawner spawner;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Game Over")]
    public GameOverManager gameOverManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Получаем индексы слоёв
        playerLayer = gameObject.layer;
        platformLayer = LayerMask.NameToLayer("Platform");

        // Проверяем, что слои существуют
        if (platformLayer == -1)
            Debug.LogError("Слой 'Platform' не найден! Создайте его в Project Settings → Tags and Layers.");
    }

    void Update()
    {
        // Движение
        float move = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);

        // Стрельба
        if (Input.GetButtonDown("Fire1"))
            Shoot();

        // Game Over
        if (transform.position.y < Camera.main.transform.position.y - 5f)
            Die();

        // Управление коллизией с платформами
        if (platformLayer != -1)
        {
            if (rb.velocity.y > 0) // движемся вверх
            {
                if (collisionEnabled)
                {
                    Physics2D.IgnoreLayerCollision(playerLayer, platformLayer, true);
                    collisionEnabled = false;
                    collisionDisableTimer = 0f;
                }
            }
            else // падаем или стоим
            {
                if (!collisionEnabled)
                {
                    collisionDisableTimer += Time.deltaTime;
                    if (collisionDisableTimer > 0.1f)
                    {
                        Physics2D.IgnoreLayerCollision(playerLayer, platformLayer, false);
                        collisionEnabled = true;
                    }
                }
            }
        }
    }

    void FixedUpdate()
    {
        if (isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false;
        }
    }   

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"Collision with platform. Velocity Y: {rb.velocity.y}");
        if (collision.gameObject.CompareTag("Platform"))
        {
            // Если игрок движется вверх (скорость > 0), просто игнорируем столкновение
            if (rb.velocity.y > 0)
                return;

            // Если скорость <= 0, значит, падает или стоит – обрабатываем приземление
            ContactPoint2D contact = collision.GetContact(0);
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
            }
        }
    }

    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
    }

    void Die()
    {
        if (gameOverManager != null)
            gameOverManager.ShowGameOver();
        else
            Debug.LogError("GameOverManager не назначен в инспекторе Player!");
        this.enabled = false;
    }
}
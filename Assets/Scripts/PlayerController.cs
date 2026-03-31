using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;      // скорость движения влево/вправо
    public float jumpForce = 8f;      // сила прыжка
    private Rigidbody2D rb;
    private bool isGrounded = false;
    public PlatformSpawner spawner;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public GameOverManager gameOverManager; // перетащить в инспекторе

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
    }

    void Die()
    {
        if (gameOverManager != null)
            gameOverManager.ShowGameOver();

        // Можно отключить управление, чтобы игрок не двигался
        this.enabled = false; // отключаем этот скрипт
    }

    void Update()
    {
        // Движение по горизонтали
        float move = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);

        // Прыжок, только если стоим на платформе
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false; // сразу сбрасываем, чтобы не прыгать в воздухе
        }

        if (spawner != null)
            spawner.CheckAndSpawn(transform.position.y);

        if (Input.GetButtonDown("Fire1")) // левый Ctrl или левая кнопка мыши
        {
            Shoot();
        }

        if (transform.position.y < Camera.main.transform.position.y - 5f)
        {
            // Игрок упал ниже экрана
            Die();
        }
    }

    // При касании платформы
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            // Проверяем, что персонаж сверху платформы
            if (rb.velocity.y <= 0)
            {
                isGrounded = true;
            }
        }
    }

    // Когда уходим с платформы
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            isGrounded = false;
        }
    }
}
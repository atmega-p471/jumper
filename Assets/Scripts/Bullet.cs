using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 2f;

    void Start()
    {
        // Пуля летит вверх по Y
        GetComponent<Rigidbody2D>().velocity = Vector2.up * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Здесь можно добавить уничтожение врагов или что-то ещё
        // Пока просто уничтожаем пулю при столкновении с чем-либо
        Destroy(gameObject);
    }
}
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;          // объект, за которым следим (игрок)

    [Header("Follow Settings")]
    public float smoothSpeed = 0.125f; // скорость сглаживани€ (чем меньше, тем плавнее)
    public Vector3 offset;             // смещение камеры относительно игрока (например, (0, 2, -10))

    [Header("Y Limits")]
    public bool followY = true;        // следить ли по Y
    public bool lockMinY = true;       // не опускатьс€ ниже определЄнной точки
    public float minY = 0f;            // минимальна€ Y камеры (например, начальна€)

    [Header("X Limits")]
    public bool followX = false;       // следить ли по X (обычно false дл€ Doodle Jump, но можно true)
    public float minX = -100f;
    public float maxX = 100f;

    private float currentY;            // текуща€ Y камеры

    void Start()
    {
        if (target == null)
            Debug.LogError("CameraFollow: target is not assigned!");

        // «апоминаем начальную позицию камеры, чтобы потом не опускатьс€ ниже
        if (lockMinY)
            minY = transform.position.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // ∆елаема€ позици€ камеры: целева€ позици€ + смещение
        Vector3 desiredPosition = target.position + offset;

        // ѕо X: либо фиксируем, либо разрешаем движение с ограничени€ми
        float posX = transform.position.x;
        if (followX)
        {
            posX = Mathf.Clamp(desiredPosition.x, minX, maxX);
        }
        else
        {
            // ≈сли не следуем по X, можно оставить камеру на месте или сделать слабое следование
            // ƒл€ Doodle Jump обычно камера неподвижна по X, но если игрок уходит в сторону,
            // можно разрешить небольшое движение, чтобы улучшить обзор.
            // «десь оставим просто текущую X (камера не двигаетс€ по горизонтали).
            posX = transform.position.x;
        }

        // ѕо Y: камера двигаетс€ только вверх, если игрок подн€лс€ выше текущей позиции + offset
        float targetY = desiredPosition.y;
        float currentY = transform.position.y;

        if (followY)
        {
            // ≈сли желаема€ Y выше текущей Y камеры, поднимаем камеру
            if (targetY > currentY)
            {
                // ѕлавное движение вверх
                currentY = Mathf.Lerp(currentY, targetY, smoothSpeed);
            }
            // ≈сли желаема€ Y ниже текущей Y, ничего не делаем (не опускаемс€)
            // Ќо можно добавить ограничение, чтобы камера не опускалась ниже minY
            if (lockMinY && currentY < minY)
                currentY = minY;
        }
        else
        {
            currentY = transform.position.y;
        }

        // ѕримен€ем новую позицию камеры
        transform.position = new Vector3(posX, currentY, transform.position.z);
    }
}
using UnityEngine;

public class Uyazvimost : MonoBehaviour
{
    [Header("Usings")]
    [SerializeField] private GameManager gm;

    [Header("Objects")]
    [SerializeField] private Transform objectU;
    [SerializeField] private Transform pos;

    [Header("Отступы по X (в мировых единицах)")]
    [SerializeField] private float leftPadding = 0.2f;
    [SerializeField] private float rightPadding = 0.2f;

    void Start()
    {
        RandomizePosition();
    }

    private float timer;
    void Update()
    {
        if(timer <= 0)
        {
            RandomizePosition();
            timer = 3f;
        }

        timer -= Time.deltaTime;
    }

    // Ставит objectU в случайную точку по X в пределах ширины pos,
    // по Y — на самый верх pos.
    public void RandomizePosition()
    {
        if(gm.damageScale <= 1) return;
        if (objectU == null || pos == null) return;

        // Ширина pos в мировых координатах
        float halfWidth = GetHalfWidth(pos);
        float left  = pos.position.x - halfWidth + leftPadding;
        float right = pos.position.x + halfWidth - rightPadding;

        // Защита от инвертированных границ (если отступы больше ширины)
        if (left > right)
        {
            float mid = (left + right) * 0.5f;
            left = right = mid;
        }

        float randomX = Random.Range(left, right);

        // Верх pos по Y
        float topY = pos.position.y + GetHalfHeight(pos);

        objectU.position = new Vector3(randomX, topY, objectU.position.z);
    }

    // Вспомогательные: половина ширины/высоты через рендерер или коллайдер
    private float GetHalfWidth(Transform t)
    {
        var rend = t.GetComponentInChildren<Renderer>();
        if (rend != null) return rend.bounds.extents.x;

        var col = t.GetComponentInChildren<Collider2D>();
        if (col != null) return col.bounds.extents.x;

        return t.localScale.x * 0.5f; // fallback
    }

    private float GetHalfHeight(Transform t)
    {
        var rend = t.GetComponentInChildren<Renderer>();
        if (rend != null) return rend.bounds.extents.y;

        var col = t.GetComponentInChildren<Collider2D>();
        if (col != null) return col.bounds.extents.y;

        return t.localScale.y * 0.5f; // fallback
    }
}
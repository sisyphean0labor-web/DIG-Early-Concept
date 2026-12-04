using UnityEngine;

public class CameraFollowY : MonoBehaviour
{
    [Header("Цель")]
    public Transform target;

    [Header("Плавность")]
    [Tooltip("Больше = быстрее догоняет. 5–10 — комфортно.")]
    public float smoothSpeed = 6f;

    [Header("Смещение по Y (опционально)")]
    public float yOffset = 0f;

    [Header("Ограничения по Y (опционально)")]
    public bool clampY = false;
    public float minY = -100f;
    public float maxY = 100f;

    private float _targetY;

    void Start()
    {
        if (target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        if (target != null)
        {
            _targetY = target.position.y + yOffset;
            // Стартуем сразу в нужной точке, чтобы не было рывка на первом кадре
            transform.position = new Vector3(transform.position.x, _targetY, transform.position.z);
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        float desiredY = target.position.y + yOffset;

        if (clampY)
            desiredY = Mathf.Clamp(desiredY, minY, maxY);

        // Плавное приближение, независимое от FPS
        float newY = Mathf.Lerp(transform.position.y, desiredY, 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime));

        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
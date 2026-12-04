using UnityEngine;

[RequireComponent(typeof(Transform))]
public class WallScale : MonoBehaviour
{
    [Header("Camera")]
    public Camera targetCamera;

    [Header("Отступ (доля ширины экрана, 0..0.5)")]
    [Range(0f, 0.5f)]
    public float padding = 0.08f;

    [Header("Расстояние до камеры по Z")]
    public float distanceFromCamera = 10f;

    [Header("Игрок")]
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private Vector3 defaultPos;

    [Header("Спавн")]
    [SerializeField] private SellSpawn spawn_script;
    [SerializeField] private Uyazvimost u_script;

    private float _baseWidth;
    private Vector3 _baseScale;
    private Vector3 _basePosition;

    private int _lastScreenWidth;
    private int _lastScreenHeight;

    void Start()
    {
        if (targetCamera == null) targetCamera = Camera.main;

        _baseScale = transform.localScale;

        var rend = GetComponentInChildren<Renderer>();
        _baseWidth = (rend != null && rend.bounds.size.x > 0.0001f)
            ? rend.bounds.size.x
            : 1f;

        _basePosition = transform.position;

        _lastScreenWidth = Screen.width;
        _lastScreenHeight = Screen.height;

        ApplyStretch();
    }

    void LateUpdate()
    {
        ApplyStretch();

        // Проверяем, изменился ли размер окна с прошлого кадра
        if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
        {
            _lastScreenWidth = Screen.width;
            _lastScreenHeight = Screen.height;

            if (PlayerPos != null)
                PlayerPos.position = defaultPos;

            spawn_script.UpdateSellPlatform();
            u_script.RandomizePosition();
        }
    }

    private void ApplyStretch()
    {
        if (targetCamera == null) return;

        Vector3 leftEdge  = targetCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, distanceFromCamera));
        Vector3 rightEdge = targetCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, distanceFromCamera));

        float screenWorldWidth = rightEdge.x - leftEdge.x;

        float paddingWorld = screenWorldWidth * padding;

        float targetWidth = screenWorldWidth - 2f * paddingWorld;

        float scaleFactor = (_baseWidth > 0.0001f) ? targetWidth / _baseWidth : 1f;

        transform.localScale = new Vector3(
            _baseScale.x * scaleFactor,
            _baseScale.y,
            _baseScale.z
        );

        float centerX = (leftEdge.x + rightEdge.x) * 0.5f;
        transform.position = new Vector3(centerX, _basePosition.y, _basePosition.z);
    }
}
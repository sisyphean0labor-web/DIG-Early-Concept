using UnityEngine;
using UnityEngine.UI;

public class Scorn : MonoBehaviour
{
    [Header("Usings")]
    [SerializeField] private GameManager gm;
    [SerializeField] private Massives mas;

    [Header("Количество")]
    [SerializeField] private int[] maxScorn;

    [Header("Плоть")]
    [SerializeField] private Transform scornTransform;
    [SerializeField] private Transform parentTransform;
    public float percentScale; // 0..100, % от высоты родителя

    [Header("Цвет плоти")]
    [SerializeField] private Color fullColor = new Color(0.5f, 0.05f, 0.1f);  // при 100%
    [SerializeField] private Color emptyColor = new Color(0.1f, 0.01f, 0.02f); // при 0%

    [Header("Texting")]
    [SerializeField] private Text persentTxt;

    // Кэш рендерера, чтобы не искать каждый кадр
    private SpriteRenderer _sr;
    private Renderer _rend;
    private Image _img;

    void Start()
    {
        // Ищем, что есть на объекте — спрайт, меш или UI-картинка
        _sr   = scornTransform.GetComponent<SpriteRenderer>();
        _rend = scornTransform.GetComponent<Renderer>();
        _img  = scornTransform.GetComponent<Image>();

        percentScale = mas.Percent(maxScorn, gm.localScorn);
        persentTxt.text = percentScale + " %";

        UpdateScornScale();
        UpdateScornColor();
    }

    private void Update()
    {
        UpdateScornScale();
        UpdateScornColor();
    }

    public void UpdateScornScale()
    {
        if (scornTransform == null || parentTransform == null) return;

        float percent = Mathf.Clamp(percentScale, 0f, 100f);
        float newScaleY = percent / 100f;

        Vector3 scale = scornTransform.localScale;
        scale.y = newScaleY;
        scornTransform.localScale = scale;

        Vector3 pos = scornTransform.localPosition;
        pos.y = -0.5f + newScaleY * 0.5f;
        scornTransform.localPosition = pos;
    }

    public void UpdateScornColor()
    {
        float t = Mathf.Clamp01(percentScale / 100f);
        Color c = Color.Lerp(emptyColor, fullColor, t);

        if (_sr != null)   _sr.color = c;
        else if (_img != null) _img.color = c;
        else if (_rend != null && _rend.material != null) _rend.material.color = c;
    }

    public void DIG(int[] damage)
    {
        gm.localScorn = mas.Do_Minus(gm.localScorn, damage);
        percentScale = mas.Percent(maxScorn, gm.localScorn);
        persentTxt.text = percentScale + " %";

        UpdateScornScale();
        UpdateScornColor();
    }
}
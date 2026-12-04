using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMove : MonoBehaviour
{
    [Header("Usings")]
    [SerializeField] private GameManager gm;

    [Tooltip("Множитель скорости на лестнице")]
    public float ladderSpeedMultiplier = 0.8f;

    [Header("Состояние")]
    public bool isCanMove = true;
    public bool isOnScorn;

    private Rigidbody2D _rb;
    private float _horizontalInput;
    private float _verticalInput;
    private bool _onLadder;

    private float _baseScaleX;      // исходный модуль масштаба по X
    private float _defaultGravity;  // исходная гравитация

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _baseScaleX = Mathf.Abs(transform.localScale.x);
        _defaultGravity = _rb.gravityScale;
    }

    void Update()
    {
        if (!isCanMove)
        {
            _horizontalInput = 0f;
            _verticalInput = 0f;
            return;
        }

        _horizontalInput = Input.GetAxisRaw("Horizontal");
        _verticalInput = Input.GetAxisRaw("Vertical");

        // Отзеркаливание по направлению ввода
        if (_horizontalInput > 0.01f)
            SetFacing(true);   // смотрит направо (по умолчанию)
        else if (_horizontalInput < -0.01f)
            SetFacing(false);  // смотрит налево
    }

    void FixedUpdate()
    {
        if (!isCanMove)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 velocity;
        if(isOnScorn) velocity = new Vector2(_horizontalInput * gm.speed *0.3f, _rb.linearVelocity.y);
        else velocity = new Vector2(_horizontalInput * gm.speed, _rb.linearVelocity.y);

        if (_onLadder)
        {
            // На лестнице полностью управляем Y, гравитация отключена в Enter
            velocity.y = _verticalInput * gm.speed * ladderSpeedMultiplier;
        }

        _rb.linearVelocity = velocity;
    }

    private void SetFacing(bool faceRight)
    {
        Vector3 scale = transform.localScale;
        scale.x = faceRight ? _baseScaleX : -_baseScaleX;
        transform.localScale = scale;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            _onLadder = true;
            _rb.gravityScale = 0f;   // гравитация не взаимодействует
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            _onLadder = false;
            _rb.gravityScale = _defaultGravity;
        }
    }



    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Scorn"))
        {
            isOnScorn = true;
            _rb.gravityScale = 0f;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Scorn"))
        {
            isOnScorn = false;
            _rb.gravityScale = _defaultGravity;
        }
    }
}
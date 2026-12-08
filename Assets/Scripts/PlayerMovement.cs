using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputHandler _input;
    [SerializeField] public float _moveSpeed = 2;
    private Rigidbody2D _rigidbody2D;
    [SerializeField] private float _jumpForce = 7f;
    [SerializeField] private LayerMask _groundLayer;
    private Collider2D _collider;


    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        if (_rigidbody2D == null) return;

        if (_input.TouchHeld)
        {
            float horizontalMovement = _input.HorizontalInput * _moveSpeed * Time.fixedDeltaTime;

            Vector2 offsetPos = new Vector2(horizontalMovement, 0f);

            _rigidbody2D.MovePosition(_rigidbody2D.position + offsetPos);
        }
    }

    private void OnEnable()
    {
        if (_input != null)
        {
            _input.DoubleTapped += Jump;
        }
    }

    private void OnDisable()
    {
        if (_input != null)
        {
            _input.DoubleTapped -= Jump;
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame)
        {
            Jump();
        }
    }

    private void Jump()
    {
        if (_rigidbody2D == null) return;

        _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, 10f);
    }
}


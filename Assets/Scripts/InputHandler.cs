using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    private InputSystem_Actions _inputSystemActions;
    public event Action<Vector2> TouchStarted;
    public event Action<Vector2> TouchEnded;
    public Vector2 TouchStartPosition { get; private set; }
    public Vector2 TouchCurrentPosition { get; private set; }
    public bool TouchHeld { get; private set; } = false;
    public float HorizontalInput { get; private set; }
    [SerializeField] private float _doubleTapTime = 0.35f;
    public event Action DoubleTapped;
    private float _lastTapTime = -1f;


    private void Awake()
    {
        _inputSystemActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        _inputSystemActions.Enable();
        _inputSystemActions.Player.TouchPoint.performed += OnTouchPerformed;
        _inputSystemActions.Player.TouchPoint.canceled += OnTouchCancelled;

    }

    private void OnDisable()
    {
        _inputSystemActions.Player.TouchPoint.performed -= OnTouchPerformed;
        _inputSystemActions.Player.TouchPoint.canceled -= OnTouchCancelled;

    }

    private void OnTapPerformed(InputAction.CallbackContext context)
    {
        DoubleTapped?.Invoke();
    }

    private void OnTouchPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("Touch");
        TouchHeld = true;
        Vector2 TouchPosition = context.ReadValue<Vector2>();
        TouchStartPosition = TouchPosition;
        TouchCurrentPosition = TouchPosition;
        Debug.Log("Touch Start Pos: " + TouchStartPosition);
        UpdateHorizontalInput();
        TouchStarted?.Invoke(TouchPosition);
    }

    private void OnTouchCancelled(InputAction.CallbackContext context)
    {
        Debug.Log("Release");
        TouchHeld = false;
        Debug.Log("Touch End Pos: " + TouchCurrentPosition);
        HorizontalInput = 0f;
        TouchEnded?.Invoke(TouchCurrentPosition);

        TouchStartPosition = Vector2.zero;
        TouchCurrentPosition = Vector2.zero;

    }

    private void Update()
    {
        if (TouchHeld)
        {
            TouchCurrentPosition =
                _inputSystemActions.Player.TouchPoint.ReadValue<Vector2>();
            UpdateHorizontalInput();
        }

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            DetectDoubleTap();
        }
    }

    private void UpdateHorizontalInput()
    {
        HorizontalInput =
            TouchCurrentPosition.x < Screen.width / 2f ? -1f : 1f;
    }

    private void DetectDoubleTap()
    {
        float currentTime = Time.unscaledTime;
        if (_lastTapTime >= 0f &&
            currentTime - _lastTapTime <= _doubleTapTime)
        {
            DoubleTapped?.Invoke();
            _lastTapTime = -1f;
        }
        else
        {
            _lastTapTime = currentTime;
        }
    }
}

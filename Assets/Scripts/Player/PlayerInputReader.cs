using UnityEngine;

public class PlayerInputReader : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }

    [Header("Input Settings")] private Vector2 _touchStartPos;
    private bool _isTouching;
    [SerializeField] private bool useTouchInput;

    private void Update()
    {
        HandleKeyboardInput();
        if (useTouchInput && Application.isMobilePlatform)
        {
            HandleTouchInput();
        }
    }

    private void HandleKeyboardInput()
    {
        MoveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                _touchStartPos = touch.position;
                _isTouching = true;
            }
            else if (touch.phase == TouchPhase.Moved && _isTouching)
            {
                Vector2 delta = touch.position - _touchStartPos;
                MoveInput = delta.normalized;
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                _isTouching = false;
                MoveInput = Vector2.zero;
            }
        }
        else
        {
            MoveInput = Vector2.zero;
        }
    }
}
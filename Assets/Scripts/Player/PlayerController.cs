using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerController : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    
    private const float MinMovementThreshold = 0.001f;
    private const float AnimatorDampTime = 0.05f;
    private const float GroundedGravity = -2f;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Physics")]
    [SerializeField] private float gravity = -9.81f;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private StackController stackController;

    private CharacterController _controller;
    private PlayerInputReader _inputReader;
    private Transform _transform;
    
    private Vector3 _velocity;
    private Vector3 _moveDirection;

    private void Awake()
    {
        _transform = transform;
        
        _controller = GetComponent<CharacterController>();
        _inputReader = GetComponent<PlayerInputReader>();
        
        if (animator == null)
        {
            TryGetComponent(out animator);
        }
        
        if (stackController == null)
        {
            stackController = GetComponentInChildren<StackController>();
        }
    }

    private void Update()
    {
        HandleMovement();
        ApplyGravity();
    }

    private void HandleMovement()
    {
        Vector2 moveInput = _inputReader.MoveInput;
        
        _moveDirection.x = moveInput.x;
        _moveDirection.y = 0f;
        _moveDirection.z = moveInput.y;
        float moveMagnitude = _moveDirection.magnitude;
        
        if (animator != null)
        {
            animator.SetFloat(SpeedHash, moveMagnitude, AnimatorDampTime, Time.deltaTime);
        }
        
        if (moveMagnitude > MinMovementThreshold)
        {
            Quaternion targetRot = Quaternion.LookRotation(_moveDirection);
            _transform.rotation = Quaternion.Slerp(
                _transform.rotation, 
                targetRot, 
                rotationSpeed * Time.deltaTime
            );
        }
        
        _controller.Move(_moveDirection * (moveSpeed * Time.deltaTime));
        float velocityMagnitude = moveMagnitude * moveSpeed;
        UpdateStackMovement(velocityMagnitude);
    }

    private void ApplyGravity()
    {
        if (_controller.isGrounded)
        {
            _velocity.y = GroundedGravity;
        }
        else
        {
            _velocity.y += gravity * Time.deltaTime;
        }
        
        _controller.Move(_velocity * Time.deltaTime);
    }
    private void UpdateStackMovement(float speed)
    {
        if (stackController == null) return;
        stackController.UpdateStackMovement(speed);
    }
}
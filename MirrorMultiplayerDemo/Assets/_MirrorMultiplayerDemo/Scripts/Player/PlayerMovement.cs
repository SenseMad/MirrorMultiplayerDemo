using Unity.Cinemachine;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
  [Header("Speed")]
  [SerializeField] private float _speedWalking = 2.0f;
  [SerializeField] private float _speedRunning = 5.0f;

  [Header("Boost")]
  [SerializeField] private float _acceleration = 9.0f;
  [SerializeField] private float _deceleration = 11.0f;

  [Header("Gravity")]
  [SerializeField] private float _gravity = 35.0f;

  [Header("Rotation")]
  [SerializeField, Min(0)] private float _rotationSpeed = 5;
  
  private PlayerController playerController;

  private CharacterController characterController;

  private CinemachineCamera cinemachineCamera;

  private Animator animator;

  private float animationBlend;

  private Vector3 velocity;

  public float AnimationBlend => animationBlend;

  public float MoveX { get; private set; }
  public float MoveY { get; private set; }

  private void Awake()
  {
    playerController = GetComponent<PlayerController>();

    characterController = GetComponent<CharacterController>();

    animator = GetComponent<Animator>();
  }

  public void Move(Vector2 parInputDirection)
  {
    if (cinemachineCamera == null)
      return;

    Vector2 frameInput = Vector2.ClampMagnitude(parInputDirection, 1.0f);

    Transform camTransform = cinemachineCamera.transform;

    Vector3 camForward = camTransform.forward;
    camForward.y = 0f;
    camForward.Normalize();

    Vector3 camRight = camTransform.right;
    camRight.y = 0f;
    camRight.Normalize();

    Vector3 moveDirection = camRight * frameInput.x + camForward * frameInput.y;
    moveDirection.Normalize();

    float targetSpeed = !playerController.InputHandler.IsRunning ? _speedWalking : _speedRunning;
    Vector3 desiredVelocity = moveDirection * targetSpeed;

    if (moveDirection != Vector3.zero)
      animationBlend = Mathf.Lerp(animationBlend, targetSpeed, Time.deltaTime * _acceleration);
    else
      animationBlend = Mathf.Lerp(animationBlend, 0f, Time.deltaTime * _deceleration);

    if (moveDirection.sqrMagnitude > 0.01f)
    {
      Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
      transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * _rotationSpeed);
    }

    velocity = Vector3.Lerp(
        new Vector3(velocity.x, velocity.y, velocity.z),
        new Vector3(desiredVelocity.x, 0, desiredVelocity.z),
        Time.deltaTime * (moveDirection.sqrMagnitude > 0.0f ? _acceleration : _deceleration)
    );

    if (characterController.enabled)
      characterController.Move(velocity * Time.deltaTime);

    animator.SetFloat(PlayerAnimatorParams.SPEED, animationBlend);

    Vector3 localMoveDirection = transform.InverseTransformDirection(desiredVelocity);
    Vector2 moveInput = new Vector2(localMoveDirection.x, localMoveDirection.z);
    if (moveInput.magnitude > 1f)
      moveInput.Normalize();

    animator.SetFloat(PlayerAnimatorParams.MOVE_X, moveInput.x, 0.1f, Time.deltaTime);
    animator.SetFloat(PlayerAnimatorParams.MOVE_Y, moveInput.y, 0.1f, Time.deltaTime);

    MoveX = moveInput.x;
    MoveY = moveInput.y;
  }

  public void SetCamera(CinemachineCamera parCinemachineCamera)
  {
    cinemachineCamera = parCinemachineCamera;
  }

  public void SetSpeedAnim(float value)
  {
    animationBlend = value;
    animator.SetFloat(PlayerAnimatorParams.SPEED, value);
  }

  public void SetMoveX(float x)
  {
    MoveX = x;
    animator.SetFloat(PlayerAnimatorParams.MOVE_X, x, 0.1f, Time.deltaTime);
  }

  public void SetMoveY(float y)
  {
    MoveY = y;
    animator.SetFloat(PlayerAnimatorParams.MOVE_Y, y, 0.1f, Time.deltaTime);
  }
}
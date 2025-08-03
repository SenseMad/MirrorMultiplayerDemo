using UnityEngine;

public class CameraController : MonoBehaviour
{
  [Header("Settings")]
  [SerializeField, Min(0)] private float _sensitivity = 1;
  [SerializeField] private Vector2 _angleRotation = new Vector2(-89, 89);

  private PlayerController playerController;

  private float cinemachineTargetYaw;
  private float cinemachineTargetPitch;

  private float currentPitch;

  public Camera MainCamera { get; private set; }

  private void Awake()
  {
    playerController = GetComponentInParent<PlayerController>();
  }

  private void Start()
  {
    cinemachineTargetYaw = transform.rotation.eulerAngles.y;
  }

  private void LateUpdate()
  {
    CameraRotation();
  }

  private void CameraRotation()
  {
    if (playerController.InputHandler == null)
      return;

    Vector2 look = playerController.InputHandler.Look();

    if (look.sqrMagnitude > 0.01f)
    {
      cinemachineTargetYaw += look.x * _sensitivity;
      cinemachineTargetPitch += look.y * _sensitivity;
    }

    cinemachineTargetPitch = Mathf.Clamp(cinemachineTargetPitch, _angleRotation.x, _angleRotation.y);

    currentPitch = Mathf.Lerp(currentPitch, cinemachineTargetPitch, Time.deltaTime * 999f);

    transform.rotation = Quaternion.Euler(currentPitch, cinemachineTargetYaw, 0f);
  }

  //======================================
}
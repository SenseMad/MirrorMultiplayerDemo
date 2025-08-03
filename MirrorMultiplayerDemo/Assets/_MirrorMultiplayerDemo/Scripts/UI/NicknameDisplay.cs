using TMPro;
using UnityEngine;

public class NicknameDisplay : MonoBehaviour
{
  [SerializeField] private TextMeshProUGUI _nicknameText;

  private Camera localCamera;

  private void Awake()
  {
    if (Application.isPlaying)
      localCamera = Camera.main;
  }

  private void LateUpdate()
  {
    if (localCamera == null)
      return;

    Vector3 direction = _nicknameText.transform.position - localCamera.transform.position;
    if (direction.sqrMagnitude > 0.001f)
    {
      _nicknameText.transform.rotation = Quaternion.LookRotation(direction);
    }
  }

  public void Initialize(string parNickname)
  {
    _nicknameText.text = parNickname;
  }
}
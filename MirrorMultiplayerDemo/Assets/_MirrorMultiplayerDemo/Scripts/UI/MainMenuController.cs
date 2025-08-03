using Mirror;
using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MainMenuController : MonoBehaviour
{
  [SerializeField] private TMP_InputField _nicknameInput;
  [SerializeField] private TMP_InputField _ipInput;

  [Header("Buttons")]
  [SerializeField] private Button _hostButton;
  [SerializeField] private Button _joinButton;
  [SerializeField] private Button _quitButton;

  private NetworkManager networkManager;
  private CinemachineCamera cinemachineCamera;

  [Inject]
  private void Container(NetworkManager parNetworkManager, CinemachineCamera parCinemachineCamera)
  {
    networkManager = parNetworkManager;
    cinemachineCamera = parCinemachineCamera;
  }

  private void Start()
  {
    _hostButton.onClick.AddListener(OnHostClicked);
    _joinButton.onClick.AddListener(OnJoinClicked);
    _quitButton.onClick.AddListener(OnQuitClicked);
  }

  private void OnDestroy()
  {
    _hostButton.onClick.RemoveListener(OnHostClicked);
    _joinButton.onClick.RemoveListener(OnJoinClicked);
    _quitButton.onClick.RemoveListener(OnQuitClicked);
  }

  private void OnHostClicked()
  {
    string nick = GetNickname();
    PlayerPrefs.SetString("PlayerNickname", nick);

    networkManager.StartHost();

    StartCoroutine(WaitForLocalPlayer());
  }

  private void OnJoinClicked()
  {
    string nick = GetNickname();
    PlayerPrefs.SetString("PlayerNickname", nick);

    networkManager.networkAddress = GetIP();
    networkManager.StartClient();

    StartCoroutine(WaitForLocalPlayer());
  }

  private void OnQuitClicked()
  {
    Application.Quit();
  }

  private string GetNickname()
  {
    string nick = _nicknameInput.text.Trim();
    if (string.IsNullOrEmpty(nick))
      nick = $"Player_{Random.Range(0, 99999)}";

    return nick;
  }

  private string GetIP()
  {
    string ip = _ipInput.text;
    if (string.IsNullOrEmpty(ip))
      ip = "localhost";

    return ip;
  }

  private IEnumerator WaitForLocalPlayer()
  {
    yield return new WaitUntil(() => NetworkClient.localPlayer != null);

    var player = NetworkClient.localPlayer.gameObject;

    var cameraController = player.GetComponentInChildren<CameraController>();
    cinemachineCamera.Target.TrackingTarget = cameraController.transform;

    if (player.TryGetComponent(out PlayerMovement playerMovement))
      playerMovement.SetCamera(cinemachineCamera);

    gameObject.SetActive(false);
  }
}
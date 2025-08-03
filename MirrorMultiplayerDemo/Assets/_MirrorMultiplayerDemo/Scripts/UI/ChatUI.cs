using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatUI : MonoBehaviour
{
  [SerializeField] private TMP_InputField _messageInput;

  [SerializeField] private Button _sendButton;

  [SerializeField] private Transform _messageContainer;
  [SerializeField] private TextMeshProUGUI _messageTextPrefab;
  [SerializeField] private ScrollRect _scrollRect;

  private NetworkPlayer localPlayer;

  public static ChatUI Instance { get; private set; }

  private void Awake()
  {
    if (Instance == null)
      Instance = this;
    else
      Destroy(gameObject);
  }

  private void Start()
  {
    _sendButton.onClick.AddListener(OnSendClicked);
  }

  public void SetLocalPlayer(NetworkPlayer parPlayer)
  {
    localPlayer = parPlayer;
  }

  private void OnSendClicked()
  {
    if (string.IsNullOrWhiteSpace(_messageInput.text) || localPlayer == null)
      return;

    localPlayer.CmdSendMessage(_messageInput.text);
    _messageInput.text = string.Empty;
  }

  public void ReceiveMessage(string parMessage)
  {
    TextMeshProUGUI messageGO = Instantiate(_messageTextPrefab, _messageContainer);
    messageGO.text = parMessage;

    Canvas.ForceUpdateCanvases();
    _scrollRect.verticalNormalizedPosition = 0;
  }
}
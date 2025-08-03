using Mirror;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class NetworkPlayer : NetworkBehaviour
{
  [SyncVar(hook = nameof(OnNameChanged))]
  [SerializeField] private string _playerName;

  private NicknameDisplay nicknameDisplay;

  private ChatUI chatUI;

  private void Awake()
  {
    nicknameDisplay = GetComponentInChildren<NicknameDisplay>();

    chatUI = ChatUI.Instance;
  }

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.Space))
    {
      string nick = PlayerPrefs.GetString("PlayerNickname", "");
      CmdSendHelloMessage(nick);
    }
  }

  public override void OnStartLocalPlayer()
  {
    base.OnStartLocalPlayer();

    string savedName = PlayerPrefs.GetString("PlayerNickname", "");

    CmdSetName(savedName);

    chatUI.SetLocalPlayer(this);
  }

  [Command]
  private void CmdSetName(string parNewName)
  {
    _playerName = parNewName;
  }

  private void OnNameChanged(string parOldName, string parNewName)
  {
    if (nicknameDisplay != null)
      nicknameDisplay.Initialize(parNewName);
  }

  [Command]
  public void CmdSendMessage(string parMessage)
  {
    string formattedMessage = $"{_playerName}: {parMessage}";

    RpcReceiveMessage(formattedMessage);
  }

  [Command]
  private void CmdSendHelloMessage(string nickname)
  {
    RpcReceiveHelloMessage(nickname);
  }

  [ClientRpc]
  private void RpcReceiveHelloMessage(string parNickname)
  {
    Debug.Log($"Привет от {parNickname}");
  }

  [ClientRpc]
  private void RpcReceiveMessage(string parMessage)
  {
    if (chatUI == null)
      return;

    chatUI.ReceiveMessage(parMessage);
  }
}
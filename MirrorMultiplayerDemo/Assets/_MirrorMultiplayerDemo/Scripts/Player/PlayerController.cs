using Mirror;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
  public InputHandler InputHandler { get; private set; }

  private PlayerMovement playerMovement;

  private void Awake()
  {
    InputHandler = new InputHandler();
    playerMovement = GetComponent<PlayerMovement>();
  }

  private void Update()
  {
    if (!isLocalPlayer)
      return;

    Vector2 input = InputHandler.MoveDirection;
    playerMovement.Move(input);

    CmdSetAnimationParams(
        playerMovement.AnimationBlend,
        playerMovement.MoveX,
        playerMovement.MoveY
    );
  }

  [Command]
  private void CmdSetAnimationParams(float blend, float x, float y)
  {
    RpcApplyAnimationParams(blend, x, y);
  }

  [ClientRpc(includeOwner = false)]
  private void RpcApplyAnimationParams(float blend, float x, float y)
  {
    playerMovement.SetSpeedAnim(blend);
    playerMovement.SetMoveX(x);
    playerMovement.SetMoveY(y);
  }
}

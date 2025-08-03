using Mirror;
using UnityEngine;

public class NetworkCube : NetworkBehaviour
{
  private void Start()
  {
    if (!isServer)
      GetComponent<Rigidbody>().isKinematic = true;
  }
}
using Mirror;
using UnityEngine;

public class CubeSpawner : NetworkBehaviour
{
  [SerializeField] private GameObject _cubePrefab;

  [SerializeField] private Transform _spawnPoint;

  [SerializeField] private float _spawnDistance = 2f;

  private void Update()
  {
    if (!isLocalPlayer)
      return;

    if (Input.GetKeyDown(KeyCode.F))
    {
      Vector3 forward = transform.forward;
      Vector3 spawnPosition = transform.position + forward * _spawnDistance + Vector3.up;

      CmdSpawnCube(spawnPosition, transform.rotation);
    }
  }

  [Command]
  private void CmdSpawnCube(Vector3 parPosition, Quaternion parRotation)
  {
    GameObject cube = Instantiate(_cubePrefab, parPosition, parRotation);

    NetworkServer.Spawn(cube);
  }
}
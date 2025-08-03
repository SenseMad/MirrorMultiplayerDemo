using Mirror;
using Unity.Cinemachine;
using UnityEngine;
using Zenject;

public class GameplaySceneInstaller : MonoInstaller
{
  [SerializeField] private CinemachineCamera  _cinemachineCameraPrefab;

  public override void InstallBindings()
  {
    Container.Bind<NetworkManager>().FromComponentInHierarchy().AsSingle().NonLazy();

    CreateCinemachineCamera();
  }

  private void CreateCinemachineCamera()
  {
    var cameraInstance = Container.InstantiatePrefab(_cinemachineCameraPrefab);

    if (!cameraInstance.TryGetComponent<CinemachineCamera>(out var cinemachineCamera))
    {
      Debug.LogError("CinemachineCamera component not found on prefab!");
      return;
    }

    Container.Bind<CinemachineCamera>().FromInstance(cinemachineCamera).AsSingle();
  }
}

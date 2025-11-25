using Unity.Cinemachine;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player.Behaviours
{
  public class PlayerCharacter : MonoBehaviour
  {
    [SerializeField] private Character _character;
    [SerializeField] private Locator _locator;

    [SerializeField] private CinemachineCamera _followCamera;
    [SerializeField] private CinemachineCamera _atlasCamera;
    
    public Character Character => _character;
    public Locator Locator => _locator;

    public void SetFollowCameraActive()
    {
      _followCamera.Priority.Value = 10;
      _atlasCamera.Priority.Value = 0;
    }

    public void SetAtlasCameraActive()
    {
      _followCamera.Priority.Value = 0;
      _atlasCamera.Priority.Value = 10;
    }
  }
}
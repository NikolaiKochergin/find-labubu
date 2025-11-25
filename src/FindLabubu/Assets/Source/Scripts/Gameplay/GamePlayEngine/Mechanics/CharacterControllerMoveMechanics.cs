using Source.Scripts.Common;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Mechanics
{
  public sealed class CharacterControllerMoveMechanics
  {
    private readonly CharacterController _controller;
    private readonly IObservableValue<bool> _moveEnabled;
    private readonly IObservableValue<Vector2> _moveDirection;
    private readonly IObservableValue<float> _horizontalVelocity;
    private readonly IObservableValue<float> _verticalVelocity;
    private readonly IObservableValue<Vector3> _externalMotion;

    private Vector3 _motion;

    public CharacterControllerMoveMechanics(
      CharacterController controller,
      IObservableValue<bool> moveEnabled,
      IObservableValue<Vector2> moveDirectionNormalized,
      IObservableValue<float> horizontalVelocity,
      IObservableValue<float> verticalVelocity,
      IObservableValue<Vector3> externalMotion)
    {
      _controller = controller;
      _moveEnabled = moveEnabled;
      _moveDirection = moveDirectionNormalized;
      _horizontalVelocity = horizontalVelocity;
      _verticalVelocity = verticalVelocity;
      _externalMotion = externalMotion;
    }

    public void Update()
    {
      if(!_moveEnabled.Value)
        return;
      
      _motion.x = _moveDirection.Value.x * (_horizontalVelocity.Value * Time.deltaTime);
      _motion.z = _moveDirection.Value.y * (_horizontalVelocity.Value * Time.deltaTime);
      _motion.y = _verticalVelocity.Value * Time.deltaTime;

      _controller.Move(_motion + _externalMotion.Value);
    }
  }
}
using System;
using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.Player.Service;
using Source.Scripts.Infrastructure.Services.Audio.Service;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace Source.Scripts.Gameplay.Player
{
  [Serializable]
  public class CharacterView
  {
    [SerializeField] private PlayerAnimator _animator;
    [SerializeField] private Transform _skinRoot;
    [SerializeField, Min(0)] private float _animationBlendRate = 1f;
    [SerializeField, Min(0)] private float _speedChangeRate = 10.0f;
    [SerializeField, Min(0)] private float _maxRunAnimationSpeed = 2.2f;

    [Bind(CharacterAPI.SetSkin)] 
    [SerializeField] private ObservableAction<GameObject> _setSkinAction;
    
    private CharacterCore _core;
    private float _speed;
    private float _animationBlend;

    public void Compose(CharacterCore core)
    {
      _core = core;
      _setSkinAction.Value = SetSkin;
    }

    public void Enable()
    {
      _core.IsGrounded.ValueChanged += _animator.SetGrounded;
      _core.IsJumping.ValueChanged += _animator.SetJump;
      _core.IsFalling.ValueChanged += _animator.SetFreeFall;
    }

    public void Disable()
    {
      _core.IsGrounded.ValueChanged -= _animator.SetGrounded;
      _core.IsJumping.ValueChanged -= _animator.SetJump;
      _core.IsFalling.ValueChanged -= _animator.SetFreeFall;
    }

    public void Update()
    {
      float value = _core.HorizontalVelocity.Value;
      
      _animator.SetSpeed(value);

      if (value > _maxRunAnimationSpeed)
        value /= _maxRunAnimationSpeed;
      else
        value = 1f;

      _animationBlend = Mathf.Lerp(_animationBlend, value * _animationBlendRate, Time.deltaTime * _speedChangeRate);
      
      _animator.SetMotionSpeed(_animationBlend);
    }

    private void SetSkin(GameObject characterSkin)
    {
      Cleanup();
      GameObject newSkin = Object.Instantiate(characterSkin, _skinRoot);
      Animator animator = newSkin.GetComponent<Animator>();
      _animator.Rebind(animator);
    }

    private void Cleanup()
    {
      Transform skin = _skinRoot.GetChild(0);
      
      if(skin)
        Object.Destroy(skin.gameObject);
    }
  }
}
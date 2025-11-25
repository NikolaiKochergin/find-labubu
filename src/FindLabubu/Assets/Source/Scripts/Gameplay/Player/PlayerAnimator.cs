using System;
using Cysharp.Threading.Tasks;
using Source.Scripts.Infrastructure.Services.Audio.Behaviours;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player
{
  [Serializable]
  public class PlayerAnimator
  {
    private static readonly int AnimIDGrounded = Animator.StringToHash("Grounded");
    private static readonly int AnimIDSpeed = Animator.StringToHash("Speed");
    private static readonly int AnimIDJump = Animator.StringToHash("Jump");
    private static readonly int AnimIDFreeFall = Animator.StringToHash("FreeFall");
    private static readonly int AnimIDMotionSpeed = Animator.StringToHash("MotionSpeed");
    
    [SerializeField] private Animator _animator;

    public void SetGrounded(bool value) => 
      _animator.SetBool(AnimIDGrounded, value);
    
    public void SetSpeed(float value) =>
      _animator.SetFloat(AnimIDSpeed, value);
    
    public void SetMotionSpeed(float value) =>
      _animator.SetFloat(AnimIDMotionSpeed, value);
    
    public void SetJump(bool value) => 
      _animator.SetBool(AnimIDJump, value);

    public void SetFreeFall(bool value) =>
      _animator.SetBool(AnimIDFreeFall, value);

    public void Rebind(Animator animator)
    {
      bool isGrounded = _animator.GetBool(AnimIDGrounded);
      float speed = _animator.GetFloat(AnimIDSpeed);
      float motionSpeed = _animator.GetFloat(AnimIDMotionSpeed);
      bool isJump = _animator.GetBool(AnimIDJump);
      bool isFreeFall = _animator.GetBool(AnimIDFreeFall);
      _animator = animator;
      _animator.SetBool(AnimIDGrounded, isGrounded);
      _animator.SetFloat(AnimIDSpeed, speed);
      _animator.SetFloat(AnimIDMotionSpeed, motionSpeed);
      _animator.SetBool(AnimIDJump, isJump);
      _animator.SetBool(AnimIDFreeFall, isFreeFall);
    }
  }
}
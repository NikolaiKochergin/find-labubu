using System.Collections.Generic;
using Source.Scripts.Common.Extensions;
using Source.Scripts.Infrastructure.Services.Audio.Behaviours;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player
{
  public class CharacterMoveSounds : MonoBehaviour
  {
    [SerializeField] private List<AudioClip> _footstepSounds;
    [SerializeField] private AudioClip _landingSound;
    [SerializeField, Range(0, 1)] private float _stepsVolume = 0.5f;
    [SerializeField, Range(0, 1)] private float _landingVolume = 0.5f;
    [SerializeField] private AudioClip _jumpSound;
    [SerializeField, Range(0, 2)] private float _jumpSoundVolume = 1.5f;

    public void PlayLanding() => 
      AudioPlayer.Instance.PlayOneShotFxSound(_landingSound, _landingVolume);

    public void PlayFootStep() => 
      AudioPlayer.Instance.PlayOneShotFxSound(_footstepSounds.GetRandomElement(), _stepsVolume);
    
    public void PlayJump() =>
      AudioPlayer.Instance.PlayOneShotFxSound(_jumpSound, _jumpSoundVolume);
  }
}
using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Source.Scripts.Infrastructure.Services.Audio.Behaviours;
using UnityEngine;

namespace Source.Scripts.Gameplay.Coins.Behaviours
{
  public class CoinAnimator : MonoBehaviour
  {
    [SerializeField] private Transform _animatedTransform;
    [SerializeField] private ParticleSystem _disappearParticlesPrefab;
    [SerializeField] private AudioClip _collectedCoinSound;
    [SerializeField, Range(0, 1)] private float _collectedCoinSoundVolume = 0.5f;
    [SerializeField] private AudioClip _disappearSound;
    [SerializeField, Range(0, 1)] private float _disappearSoundVolume = 0.5f;
    [SerializeField, Min(0)] private float _idleRotationSpeed = 1f;
    [SerializeField, Min(0)] private float _verticalAmplitude = 1f;
    [SerializeField, Min(0)] private float _verticalFrequency = 2f;
    [SerializeField, Min(0)] private float _disappearHeight = 2f;
    [SerializeField, Min(1)] private int _disappearRotationCount = 5; 
    [SerializeField, Min(0)] private float _disappearDuration = 0.5f;
    
    private float _currentVerticalPosition;
    private float _timeElapsed;
    private float _rotationAngle;
    
    private Sequence _animation;

    private void Update()
    {
      if(_animation != null)
        return;
      
      UpdateIdleRotation();
      UpdateIdleMove();
    }

    private void OnDisable() => 
      _animation?.Kill();

    public void PlayCollectAnimation()
    {
      _animation = DOTween.Sequence()
        .AppendCallback(() => AudioPlayer.Instance.PlayOneShotFxSound(_collectedCoinSound, _collectedCoinSoundVolume))
        .Join(_animatedTransform
          .DOLocalMoveY(_disappearHeight, _disappearDuration)
          .SetEase(Ease.OutQuart))
        .Join(_animatedTransform
          .DOScale(0f, _disappearDuration))
        .Join(_animatedTransform
          .DORotate(new Vector3(0, 360f, 0), _disappearDuration/_disappearRotationCount, RotateMode.FastBeyond360)
          .SetEase(Ease.Linear)
          .SetLoops(_disappearRotationCount))
        .AppendCallback(() =>
        {
          Instantiate(_disappearParticlesPrefab, _animatedTransform.position, Quaternion.identity);
          AudioPlayer.Instance.PlayOneShotFxSound(_disappearSound, _disappearSoundVolume);
        });
    }
    
    private void UpdateIdleRotation()
    {
      _rotationAngle += _idleRotationSpeed * Time.deltaTime;
      _animatedTransform.localRotation = Quaternion.Euler(0, _rotationAngle, 0);
    }

    private void UpdateIdleMove()
    {
      _timeElapsed += Time.deltaTime;
      _currentVerticalPosition = _verticalAmplitude + Mathf.Sin(_timeElapsed * _verticalFrequency) * _verticalAmplitude;
      _animatedTransform.localPosition = new Vector3(_animatedTransform.localPosition.x, _currentVerticalPosition, _animatedTransform.localPosition.z);
    }
  }
}
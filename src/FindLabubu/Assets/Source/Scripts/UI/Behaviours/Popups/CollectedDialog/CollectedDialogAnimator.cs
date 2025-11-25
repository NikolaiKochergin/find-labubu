using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Source.Scripts.UI.Behaviours.Popups.CollectedDialog
{
  public class CollectedDialogAnimator : MonoBehaviour
  {
    [SerializeField] private RectTransform _avatar;
    [SerializeField] private RectTransform _bubble;

    [Header("Appearance")] 
    [SerializeField] private float _startPositionOffset = 1f;
    [SerializeField, Min(0)] private float _avatarAppearDuration = 0.6f;
    [SerializeField, Min(0)] private float _bubbleAppearDuration = 0.4f;
    
    [Header("Display")] 
    [SerializeField] private float _scaleFactor = 1.05f;
    [SerializeField, Min(1)] private int _pulsationCount = 3;
    [SerializeField, Min(0)] private float _displayMessageDuration = 2f;
    
    [Header("Disappear")]
    [SerializeField, Min(0)] private float _bubbleDisappearDuration = 0.4f;
    [SerializeField, Min(0)] private float _avatarDisappearDuration = 0.4f;
    
    private Sequence _animation;
    private Vector2 _avatarAppearTargetPosition;

    private void Awake()
    {
      _avatar.localScale = Vector3.zero;
      _bubble.localScale = Vector3.zero;
      _avatarAppearTargetPosition = _avatar.anchoredPosition;
    }

    private void OnDestroy() => 
      _animation.Kill();

    public async UniTask ShowAppear(Vector3 sourcePosition)
    {
      Vector2 screenPoint = RectTransformUtility
        .WorldToScreenPoint(
          Camera.main, 
          sourcePosition + Vector3.up * _startPositionOffset);
      
      RectTransformUtility
        .ScreenPointToWorldPointInRectangle(
          (RectTransform)_avatar.parent,
          screenPoint, 
          Camera.main, 
          out Vector3 localPoint);
      
      _avatar.position = localPoint;

      _animation = DOTween.Sequence()
        .Append(_avatar
          .DOScale(1, _avatarAppearDuration)
          .SetEase(Ease.OutCubic))
        .Join(_avatar
          .DOAnchorPos(_avatarAppearTargetPosition, _avatarAppearDuration)
          .SetEase(Ease.OutCubic))
        .Append(_bubble
          .DOScale(1f, _bubbleAppearDuration)
          .SetEase(Ease.OutBack));

      await _animation.ToUniTask();
    }

    public async UniTask ShowDisplay()
    {
      _animation = DOTween.Sequence()
        .Append(_avatar
          .DOScale(_scaleFactor, _displayMessageDuration / (_pulsationCount * 2))
          .SetEase(Ease.InOutSine)
          .SetLoops(_pulsationCount * 2, LoopType.Yoyo));
      
      await _animation.ToUniTask();
    }

    public async UniTask ShowDisappear(RectTransform popupTarget)
    {
      Vector3 localPoint = _avatar.parent.InverseTransformPoint(popupTarget.position);

      _animation = DOTween.Sequence()
        .Append(_bubble
          .DOScale(0f, _bubbleDisappearDuration)
          .SetEase(Ease.OutCubic))
        .Append(_avatar
          .DOScale(0.4f, _avatarDisappearDuration)
          .SetEase(Ease.InCubic))
        .Join(_avatar
          .DOAnchorPos(localPoint, _avatarDisappearDuration)
          .SetEase(Ease.OutCubic))
        .Append(_avatar
          .DOScale(0f, 0.05f))
        .AppendInterval(0.05f)
        .Append(popupTarget
          .DOScale(1.1f, 0.08f)
          .SetEase(Ease.OutSine)
          .SetLoops(2, LoopType.Yoyo));

      await _animation.ToUniTask();
    }
  }
}
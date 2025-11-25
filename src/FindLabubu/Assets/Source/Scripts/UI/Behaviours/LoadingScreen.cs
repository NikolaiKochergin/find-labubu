using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Reflex.Attributes;
using Source.Scripts.Infrastructure.Loading;
using Source.Scripts.Infrastructure.Services.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

namespace Source.Scripts.UI.Behaviours
{
  public class LoadingScreen : MonoBehaviour
  {
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Slider _progress;
    [SerializeField] private TMP_Text _progressText;
    [SerializeField] private TMP_Text _stepDescription;
    [SerializeField] private TableReference _tableReference;
    
    private Loader _loader;
    private TweenerCore<float, float, FloatOptions> _tween;

    [Inject]
    private void Construct(Loader loader) => 
      _loader = loader;

    private void Start()
    {
      _stepDescription.text = string.Empty;
      UpdateProgress();
    }

    public async UniTask ShowAppear(float appearDuration, Action<float> report)
    {
      UpdateProgress(_loader.LoadingProgress.Value);
      UpdateDescription(_loader.StepDescription.Value);
      _loader.LoadingProgress.ValueChanged += UpdateProgress;
      _loader.StepDescription.ValueChanged += UpdateDescription;
      _tween.Kill();
      gameObject.SetActive(true);
      _tween = _canvasGroup
        .DOFade(1f, appearDuration)
        .OnUpdate(() => report.Invoke(_tween.ElapsedPercentage()));
      await _tween.ToUniTask();
    }

    public async UniTask ShowDisappear(float disappearDuration, Action<float> report)
    {
      _loader.LoadingProgress.ValueChanged -= UpdateProgress;
      _loader.StepDescription.ValueChanged -= UpdateDescription;
      _tween.Kill();
      _tween = _canvasGroup
        .DOFade(0f, disappearDuration)
        .OnUpdate(() => report.Invoke(_tween.ElapsedPercentage()))
        .OnKill(() => gameObject.SetActive(false));
      await _tween.ToUniTask();
    }

    public void ShowProgressBar() => _progress.gameObject.SetActive(true);
    public void HideProgressBar() => _progress.gameObject.SetActive(false);

    private void UpdateProgress(float progress = 0f)
    {
      _progress.value = progress;
      _progressText.text = progress.ToString("P2");
    }

    private void UpdateDescription(string descriptionKey = "") => 
      _stepDescription.LocalizeAsync(_tableReference, descriptionKey).Forget();
  }
}
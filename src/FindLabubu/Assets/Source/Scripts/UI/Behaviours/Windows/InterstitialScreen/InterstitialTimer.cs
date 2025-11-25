using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.Scripting;

namespace Source.Scripts.UI.Behaviours.Windows.InterstitialScreen
{
  public class InterstitialTimer : MonoBehaviour
  {
    [SerializeField] private LocalizeStringEvent _localizeStringEvent;
    [SerializeField] private GameObject _raycastBlocker;
    
    private CancellationTokenSource _disableCancellation;

    [Preserve]
    public int SecondsCount { get; private set; }

    public bool IsRunning { get; private set; }

    private void Awake() => 
      _raycastBlocker.SetActive(false);
    
    private void OnEnable()
    {
      _disableCancellation?.Cancel();
      _disableCancellation?.Dispose();
      _disableCancellation = new CancellationTokenSource();
    }
    
    private void OnDisable() => 
      _disableCancellation?.Cancel();

    public async UniTask ShowCountdown(int count)
    {
      if (IsRunning)
        return;

      IsRunning = true;
      _raycastBlocker.SetActive(true);

      try
      {
        for (int i = count; i > 0; --i)
        {
          SecondsCount = i;
          _localizeStringEvent.RefreshString();
          await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: _disableCancellation.Token)
            .SuppressCancellationThrow();
        }
      }
      finally
      {
        SecondsCount = 0;
        _localizeStringEvent.RefreshString();
      }
    }

    public void Disable()
    {
      IsRunning = false;
      _raycastBlocker.SetActive(false);
    }
  }
}
using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Source.Scripts.Gameplay.Input.Behaviours;
using Source.Scripts.UI.Service;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Source.Scripts.Gameplay.Input.Loaders
{
  public class UIInputLoader : IUIInputLoader
  {
    private const string UI_INPUT_KEY = "UIInput";

    private readonly EventSystem _inputRoot;
    private CancellationTokenSource _cts;
    private AsyncOperationHandle<GameObject> _inputHandle;
    private UIInput _uiInput;

    public UIInputLoader(UIService uiService)
    {
      _inputRoot = uiService.UIInputRoot;
    }

    public async UniTask<UIInput> LoadAsync()
    {
      if (_uiInput != null)
        return _uiInput;

      _cts?.Cancel();
      _cts = new CancellationTokenSource();

      _inputHandle = Addressables.InstantiateAsync(UI_INPUT_KEY, _inputRoot.transform);

      GameObject instance;

      try
      {
        instance = await _inputHandle.WithCancellation(_cts.Token);
      }
      catch (OperationCanceledException)
      {
        return null;
      }

      _uiInput = instance.GetComponent<UIInput>();
      return _uiInput;
    }

    public void Unload()
    {
      _cts?.Cancel();
      _cts?.Dispose();
      _cts = null;

      if (_uiInput != null)
        _uiInput.JumpButton.onClick.RemoveAllListeners();

      if (_inputHandle.IsValid())
        Addressables.Release(_inputHandle);

      _uiInput = null;
      _inputHandle = default;
    }
  }
}
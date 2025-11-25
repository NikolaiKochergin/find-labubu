using Cysharp.Threading.Tasks;
using Source.Scripts.Gameplay.Input.Behaviours;
using Source.Scripts.Infrastructure.AssetManagement;
using Source.Scripts.UI.Service;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Source.Scripts.Gameplay.Input.Loaders
{
  public class UIInputLoaderWithProvider : IUIInputLoader
  {
    private const string UI_INPUT_KEY = "UIInput";

    private readonly EventSystem _inputRoot;
    private readonly IAssetProvider _assetProvider;
    
    private UIInput _uiInput;

    public UIInputLoaderWithProvider(UIService uiService, IAssetProvider assetProvider)
    {
      _assetProvider = assetProvider;
      _inputRoot = uiService.UIInputRoot;
    }
    
    
    public async UniTask<UIInput> LoadAsync()
    {
      GameObject inputPrefab = await _assetProvider.LoadAsync<GameObject>(UI_INPUT_KEY);
      _uiInput = Object.Instantiate(inputPrefab, _inputRoot.transform).GetComponent<UIInput>();
      return _uiInput;
    }

    public void Unload()
    {
      if(_uiInput == null)
        return;
      
      Object.Destroy(_uiInput.gameObject);
      _uiInput = null;
    }
  }
}
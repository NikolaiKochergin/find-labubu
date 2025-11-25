using System;
using Cysharp.Threading.Tasks;
using Source.Scripts.Gameplay.Atlas.Service;
using Source.Scripts.Infrastructure.Lifecycle;
using Source.Scripts.UI.Behaviours.Popups.CollectedDialog;
using Source.Scripts.UI.Service;

namespace Source.Scripts.Gameplay.CharacterDiscoveryNotifier.Service
{
  public class CharacterDiscoveryNotifierService : IInitializable, IDisposable
  {
    private readonly AtlasService _atlas;
    private readonly UIService _ui;

    public CharacterDiscoveryNotifierService(
      AtlasService atlas,
      UIService ui)
    {
      _ui = ui;
      _atlas = atlas;
    }

    public UniTask Initialize()
    {
      _atlas.OnCollectedChanged += OnCollectedChanged;
      
      return UniTask.CompletedTask;
    }

    public void Dispose()
    {
      if(_atlas is not null)
        _atlas.OnCollectedChanged -= OnCollectedChanged;
    }

    private void OnCollectedChanged(string nameId, bool isCollected)
    {
      if(!isCollected)
        return;
      
      if(!_atlas.TryGetModel(nameId, out ILabubuModel model))
        return;

      _ui.ShowPopup<CollectedDialogPopup>(model).Forget();
    }
  }
}
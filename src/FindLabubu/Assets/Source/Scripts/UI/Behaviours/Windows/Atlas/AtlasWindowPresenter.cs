using System.Collections.Generic;
using Source.Scripts.Gameplay.Atlas.Service;
using Source.Scripts.Gameplay.Input.Service;
using Source.Scripts.Gameplay.Player.Behaviours;
using Source.Scripts.UI.Extensions;
using Source.Scripts.UI.Factories;
using Source.Scripts.UI.Service;

namespace Source.Scripts.UI.Behaviours.Windows.Atlas
{
  public class AtlasWindowPresenter
  {
    private readonly UIService _ui;
    private readonly IInputService _input;
    private readonly AtlasService _atlas;
    private readonly PresentersFactory _factory;
    private readonly List<LabubItemPresenter> _itemPresenters = new();
    
    private readonly PlayerCharacter _player;
    private AtlasWindow _atlasWindow;


    public AtlasWindowPresenter(
      UIService ui, 
      IInputService input, 
      AtlasService atlas, 
      PresentersFactory factory,
      PlayerCharacter player)
    {
      _player = player;
      _ui = ui;
      _input = input;
      _atlas = atlas;
      _factory = factory;
    }

    public void Setup(AtlasWindow atlasWindow) => 
      _atlasWindow = atlasWindow;

    public void Enable()
    {
      _player.SetAtlasCameraActive();
      _ui.InterstitialWatcher.Disable();
      _input.DisablePlayerInput();
      _atlasWindow.CloseButton.AddListener(_ui.Close<AtlasWindow>);
      _atlasWindow.CloseButton2.AddListener(_ui.Close<AtlasWindow>);
      EnableLabubuItemPresenters();
    }

    public void Disable()
    {
      DisableLabubuItemPresenters();
      _atlasWindow.CloseButton.RemoveListener(_ui.Close<AtlasWindow>);
      _atlasWindow.CloseButton2.RemoveListener(_ui.Close<AtlasWindow>);
      _input.EnablePlayerInput();
      _ui.InterstitialWatcher.Enable();
      _player.SetFollowCameraActive();
    }

    private void EnableLabubuItemPresenters()
    {
      int index = 0;
      foreach (LabubuModel model in _atlas.GetAll())
      {
        LabubuItem view = _atlasWindow.ItemList.GetItem();
        LabubItemPresenter presenter = _factory.Create<LabubItemPresenter>();
        presenter.Setup(model, view, ++index);
        _itemPresenters.Add(presenter);
        presenter.Enable();
      }
    }

    private void DisableLabubuItemPresenters()
    {
      foreach (LabubItemPresenter presenter in _itemPresenters) 
        presenter.Disable();
      
      _itemPresenters.Clear();
      _atlasWindow.ItemList.Cleanup();
    }
  }
}
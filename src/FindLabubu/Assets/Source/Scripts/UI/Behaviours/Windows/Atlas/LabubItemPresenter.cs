using Source.Scripts.Gameplay.Atlas.Service;
using Source.Scripts.Gameplay.Player.Service;
using Source.Scripts.Infrastructure.Services.SaveLoad;

namespace Source.Scripts.UI.Behaviours.Windows.Atlas
{
  public class LabubItemPresenter
  {
    private readonly PlayerCharacterService _player;
    private readonly GameSaveLoader _saveLoader;
    private LabubuModel _model;
    private LabubuItem _view;
    private int _index;

    public LabubItemPresenter(PlayerCharacterService player, GameSaveLoader saveLoader)
    {
      _player = player;
      _saveLoader = saveLoader;
    }

    public void Setup(LabubuModel model, LabubuItem view, int index)
    {
      _index = index;
      _view = view;
      _model = model;
    }

    public void Enable()
    {
      UpdateView(_player.SkinName.Value);
      if (!_model.IsCollected)
        return;
      
      _view.Clicked += OnViewClicked;
      _player.SkinName.ValueChanged += UpdateView;
    }

    public void Disable()
    {
      if (!_model.IsCollected)
        return;
      _view.Clicked -= OnViewClicked;
      _player.SkinName.ValueChanged -= UpdateView;
    }

    private void OnViewClicked()
    {
      _player.SetCharacterSkin(_model.Config.NameId).Forget();
      _saveLoader.Save();
    }

    private void UpdateView(string skinName)
    {
      _view.SetIcon(_model.Config.Icon);
      _view.SetCounterText(_index.ToString());
      _view.SetLocked(!_model.IsCollected);
      _view.SetSelected(_model.Config.NameId == skinName);
    }
  }
}
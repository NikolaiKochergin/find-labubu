using Source.Scripts.Gameplay.Coins.Service;
using Source.Scripts.UI.Behaviours.Windows.Atlas;
using Source.Scripts.UI.Behaviours.Windows.Settings;
using Source.Scripts.UI.Extensions;
using Source.Scripts.UI.Factories;
using Source.Scripts.UI.Service;

namespace Source.Scripts.UI.Behaviours.Windows.HUD
{
  public class HUDWindowPresenter
  {
    private readonly UIService _ui;
    private readonly SpeedBonusButtonPresenter _speedBonusButtonPresenter;
    private readonly LocatorBonusButtonPresenter _locatorBonusButtonPresenter;
    private readonly JumpBonusButtonPresenter _jumpBonusButtonPresenter;
    private readonly WarpToCheckPointButtonPresenter _warpToCheckPointButtonPresenter;
    private readonly AudioButtonsPresenter _audioPresenter;
    
    private HUDWindow _hudWindow;
    private readonly CoinService _coinService;

    public HUDWindowPresenter(UIService ui, CoinService coinService, PresentersFactory factory)
    {
      _coinService = coinService;
      _ui = ui;
      _warpToCheckPointButtonPresenter = factory.Create<WarpToCheckPointButtonPresenter>();
      _speedBonusButtonPresenter = factory.Create<SpeedBonusButtonPresenter>();
      _locatorBonusButtonPresenter = factory.Create<LocatorBonusButtonPresenter>();
      _jumpBonusButtonPresenter = factory.Create<JumpBonusButtonPresenter>();
      _audioPresenter = factory.Create<AudioButtonsPresenter>();
    }

    public void Setup(HUDWindow hudWindow)
    {
      _hudWindow = hudWindow;
      OnCollectedCoinsChanged();
      _speedBonusButtonPresenter.Setup(hudWindow.SpeedBonusButton);
      _locatorBonusButtonPresenter.Setup(hudWindow.LocatorBonusButton);
      _jumpBonusButtonPresenter.Setup(hudWindow.JumpBonusButton);
      _warpToCheckPointButtonPresenter.Setup(hudWindow.WarpToCheckPointButton);
      _audioPresenter.Setup(hudWindow.SoundsButton, hudWindow.MusicButton);
    }

    public void Enable()
    {
      _speedBonusButtonPresenter.Enable();
      _locatorBonusButtonPresenter.Enable();
      _jumpBonusButtonPresenter.Enable();
      _warpToCheckPointButtonPresenter.Enable();
      _audioPresenter.Enable();
      _hudWindow.AtlasButton.AddListener(OnAtlasButtonClick);
      _hudWindow.SettingsButton.AddListener(OnSettingsButtonClick);
      _coinService.OnCollectedCoinsChanged += OnCollectedCoinsChanged;
    }

    public void Disable()
    {
      _speedBonusButtonPresenter.Disable();
      _locatorBonusButtonPresenter.Disable();
      _jumpBonusButtonPresenter.Disable();
      _warpToCheckPointButtonPresenter.Disable();
      _audioPresenter.Disable();
      _hudWindow.AtlasButton.RemoveListener(OnAtlasButtonClick);
      _hudWindow.SettingsButton.RemoveListener(OnSettingsButtonClick);
      _coinService.OnCollectedCoinsChanged -= OnCollectedCoinsChanged;
    }

    private void OnAtlasButtonClick() => _ui.Open<AtlasWindow>().Forget();
    private void OnSettingsButtonClick() => _ui.Open<SettingsWindow>().Forget();

    private void OnCollectedCoinsChanged() => 
      _hudWindow.CoinWidget.Text.SetText("{0}/{1}", _coinService.CollectedCoinCount, _coinService.AllCount);
  }
}
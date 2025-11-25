using Reflex.Attributes;
using Source.Scripts.UI.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Source.Scripts.UI.Behaviours.Windows.HUD
{
  public sealed class HUDWindow : MonoWindow
  {
    [field: SerializeField] public CoinWidget CoinWidget { get; private set; }
    [field: SerializeField] public BonusButton SpeedBonusButton { get; private set; }
    [field: SerializeField] public BonusButton LocatorBonusButton { get; private set; }
    [field: SerializeField] public BonusButton JumpBonusButton { get; private set; }
    [field: SerializeField] public BonusButton WarpToCheckPointButton { get; private set; }
    [field: SerializeField] public EnableDisableButton SoundsButton { get; private set; }
    [field: SerializeField] public EnableDisableButton MusicButton { get; private set; }
    [field: SerializeField] public Button AtlasButton { get; private set; }
    [field: SerializeField] public Button SettingsButton { get; private set; }
    
    private HUDWindowPresenter _presenter;

    [Inject]
    private void Construct(HUDWindowPresenter presenter)
    {
      _presenter = presenter;
      _presenter.Setup(this);
    }

    public override void Open()
    {
      base.Open();
      _presenter.Enable();
    }

    public override void Close()
    {
      _presenter.Disable();
      base.Close();
    }
  }
}
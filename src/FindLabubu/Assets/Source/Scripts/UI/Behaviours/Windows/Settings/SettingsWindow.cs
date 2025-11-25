using Reflex.Attributes;
using UnityEngine;
using UnityEngine.UI;

namespace Source.Scripts.UI.Behaviours.Windows.Settings
{
  public class SettingsWindow : MonoWindow
  {
    [field: SerializeField] public Button CloseButton { get; private set; }

    private SettingsWindowPresenter _presenter;
    
    [Inject]
    private void Construct(SettingsWindowPresenter presenter)
    {
      _presenter = presenter;
      presenter.Setup(this);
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
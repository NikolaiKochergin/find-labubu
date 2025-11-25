using Source.Scripts.UI.Extensions;
using Source.Scripts.UI.Service;

namespace Source.Scripts.UI.Behaviours.Windows.Settings
{
  public class SettingsWindowPresenter
  {
    private readonly UIService _ui;
    private SettingsWindow _settingsWindow;

    public SettingsWindowPresenter(UIService ui) => 
      _ui = ui;

    public void Setup(SettingsWindow settingsWindow) => 
      _settingsWindow = settingsWindow;

    public void Enable()
    {
      _settingsWindow.CloseButton.AddListener(_ui.Close<SettingsWindow>);
    }

    public void Disable()
    {
      _settingsWindow.CloseButton.RemoveListener(_ui.Close<SettingsWindow>);
    }
  }
}
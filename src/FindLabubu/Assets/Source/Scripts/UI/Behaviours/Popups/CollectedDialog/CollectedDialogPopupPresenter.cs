using Cysharp.Threading.Tasks;
using Source.Scripts.Gameplay.Atlas.Service;
using Source.Scripts.Infrastructure.Services.Localization;
using Source.Scripts.UI.Behaviours.Windows.HUD;
using Source.Scripts.UI.Service;
using UnityEngine;

namespace Source.Scripts.UI.Behaviours.Popups.CollectedDialog
{
  public class CollectedDialogPopupPresenter
  {
    private readonly UIService _ui;
    private CollectedDialogPopup _popup;

    public CollectedDialogPopupPresenter(UIService ui) => 
      _ui = ui;

    public void Setup(CollectedDialogPopup popup) => 
      _popup = popup;

    public async UniTaskVoid Display(ILabubuModel model)
    {
      _popup.IconImage.sprite = model.Config.Icon;
      await _popup.MessageText.LocalizeAsync(_popup.MessageTableReference, model.Config.Description);
      await _popup.Animator.ShowAppear(model.Position);
      await _popup.Animator.ShowDisplay();

      if (_ui.TryGet(out HUDWindow window)) 
        await _popup.Animator.ShowDisappear((RectTransform)window.AtlasButton.transform);
      
      _popup.Close();
    }
  }
}
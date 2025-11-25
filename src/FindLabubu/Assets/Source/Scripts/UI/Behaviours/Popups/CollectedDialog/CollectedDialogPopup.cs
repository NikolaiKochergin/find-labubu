using Reflex.Attributes;
using Source.Scripts.Gameplay.Atlas.Service;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

namespace Source.Scripts.UI.Behaviours.Popups.CollectedDialog
{
  public class CollectedDialogPopup : MonoPopup
  {
    [field: SerializeField] public Image IconImage { get; private set; }
    [field: SerializeField] public TMP_Text MessageText { get; private set; }
    [field: SerializeField] public CollectedDialogAnimator Animator { get; private set; }
    [field: SerializeField] public TableReference MessageTableReference { get; private set; }
    
    private CollectedDialogPopupPresenter _presenter;

    [Inject]
    private void Construct(CollectedDialogPopupPresenter presenter)
    {
      _presenter = presenter;
      _presenter.Setup(this);
    }

    public override void Open(params object[] args)
    {
      if (args[0] is not ILabubuModel model)
      {
        Debug.Log($"Collected Dialog Popup opened with wrong type: {args[0].GetType()}");
        Close();
        return;
      }
      
      base.Open(args);
      _presenter.Display(model).Forget();
    }
  }
}
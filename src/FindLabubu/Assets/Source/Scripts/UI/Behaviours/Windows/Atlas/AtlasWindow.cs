using Reflex.Attributes;
using UnityEngine;
using UnityEngine.UI;

namespace Source.Scripts.UI.Behaviours.Windows.Atlas
{
  public class AtlasWindow : MonoWindow
  {
    [field: SerializeField] public Button CloseButton { get; private set; }
    [field: SerializeField] public Button CloseButton2 { get; private set; }
    [field: SerializeField] public LabubuItemList ItemList { get; private set; }
    
    private AtlasWindowPresenter _presenter;

    [Inject]
    private void Construct(AtlasWindowPresenter presenter)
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
using Source.Scripts.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Source.Scripts.UI.Common
{
  public class EnableDisableButton : RayCastTarget
  {
    [field: SerializeField] public Button Button { get; private set; }
    [SerializeField] private GameObject _enabledView;
    [SerializeField] private GameObject _disabledView;

    public void SetEnabledView(bool value)
    {
      _enabledView.gameObject.SetActive(value);
      _disabledView.gameObject.SetActive(!value);
    }

#if UNITY_EDITOR
    protected override void Reset()
    {
      base.Reset();
      Button = GetComponent<Button>();
    }
#endif
  }
}
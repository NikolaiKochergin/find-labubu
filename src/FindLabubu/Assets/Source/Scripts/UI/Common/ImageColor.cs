using UnityEngine;
using UnityEngine.UI;

namespace Source.Scripts.UI.Common
{
  [RequireComponent(typeof(Image))]
  public class ImageColor : MonoBehaviour
  {
    [SerializeField] private Image _image;
    [SerializeField]  private Color _trueColor;
    [SerializeField]  private Color _falseColor;
    
    public void SetColor(bool isTrueColor) =>
      _image.color = isTrueColor 
        ? _trueColor 
        : _falseColor;

#if UNITY_EDITOR
    private void Reset() => _image = GetComponent<Image>();
#endif
  }
}
using System;
using Source.Scripts.Infrastructure.Services.Audio.Behaviours;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Source.Scripts.UI.Behaviours.Windows.Atlas
{
  public class LabubuItem : MonoBehaviour, IPointerClickHandler
  {
    [SerializeField] private AudioClip _clickSound;
    [SerializeField] private TMP_Text _counterText;
    [SerializeField] private Image _icon;
    [SerializeField] private UnityEvent<bool> _onSelected;
    [SerializeField] private UnityEvent<bool> _onLocked;
    
    public event Action Clicked;
    
    public void OnPointerClick(PointerEventData eventData)
    {
      AudioPlayer.Instance.PlayOneShotUISound(_clickSound);
      Clicked?.Invoke();
    }

    public void SetIcon(Sprite sprite) => 
      _icon.sprite = sprite;

    public void SetCounterText(string text) => 
      _counterText.text = text;

    public void SetSelected(bool isSelected) => 
      _onSelected?.Invoke(isSelected);
    
    public void SetLocked(bool isLocked) => 
      _onLocked?.Invoke(isLocked);
  }
}
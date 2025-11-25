using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Source.Scripts.Common
{
  [Serializable]
  public class ObservableValue<T> : IObservableValue<T>
  {
#if UNITY_EDITOR
    [OnValueChanged(nameof(OnValueChanged))] 
#endif
    [SerializeField] private T _value;

    private IEqualityComparer<T> _comparer;
    
    public ObservableValue() : this(default) { }

    public ObservableValue(T initialValue) : this(initialValue, EqualityComparer<T>.Default) { }

    public ObservableValue(T initialValue, IEqualityComparer<T> comparer)
    {
      _value = initialValue;
      _comparer = comparer;
    }

    public T Value
    {
      get => _value;
      set => SetValue(value);
    }

    public event Action<T> ValueChanged;

    private void SetValue(T newValue)
    {
      if (_comparer.Equals(_value, newValue))
        return;

      _value = newValue;
      NotifyValueChanged(newValue);
    }

    private void NotifyValueChanged(T value) =>
      ValueChanged?.Invoke(value);

#if UNITY_EDITOR
    private void OnValueChanged(T value) => NotifyValueChanged(value);
#endif
  }
}
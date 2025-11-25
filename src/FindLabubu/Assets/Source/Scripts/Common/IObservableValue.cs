using System;

namespace Source.Scripts.Common
{
  public interface IObservableValue<out T>
  {
    T Value { get; }
    event Action<T> ValueChanged;
  }
}
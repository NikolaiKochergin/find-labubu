using System;
using System.Collections.Generic;

namespace Source.Scripts.Common
{
  public interface IObservableList<out T>
  {
    IReadOnlyList<T> Elements { get; }
    event Action<T> Added;
    event Action<T> Removed;
  }

  public class ObservableList<T> : IObservableList<T>
  {
    private readonly List<T> _elements = new();
    
    public IReadOnlyList<T> Elements =>  _elements;

    public event Action<T> Added;
    public event Action<T> Removed;

    public virtual void Add(T element)
    {
      _elements.Add(element);
      Added?.Invoke(element);
    }

    public virtual void Remove(T element)
    {
      _elements.Remove(element);
      Removed?.Invoke(element);
    }
  }
}
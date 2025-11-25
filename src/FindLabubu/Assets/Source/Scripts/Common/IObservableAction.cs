using System;

namespace Source.Scripts.Common
{
  public interface IObservableAction
  {
    void Subscribe(Action action);
    void Unsubscribe(Action action);
  }
  
  public interface IObservableAction<out T>
  {
    void Subscribe(Action<T> action);
    void Unsubscribe(Action<T> action);
  }
  
  public interface IObservableAction<out T1, out T2>
  {
    void Subscribe(Action<T1, T2> action);
    void Unsubscribe(Action<T1, T2> action);
  }
  
  public interface IObservableAction<out T1, out T2, out T3>
  {
    void Subscribe(Action<T1, T2, T3> action);
    void Unsubscribe(Action<T1, T2, T3> action);
  }
}
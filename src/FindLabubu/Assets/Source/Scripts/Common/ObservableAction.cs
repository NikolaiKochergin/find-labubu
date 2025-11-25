using System;
using Sirenix.OdinInspector;

namespace Source.Scripts.Common
{
  [Serializable]
  public class ObservableAction : ObservableValue<Action>, IObservableAction
  {
    public void Subscribe(Action action) =>
      Value += action;

    public void Unsubscribe(Action action) =>
      Value -= action;

    [Button]
    public void Invoke() =>
      Value?.Invoke();
  }

  [Serializable]
  public class ObservableAction<T> : ObservableValue<Action<T>>, IObservableAction<T>
  {
    public void Subscribe(Action<T> action) =>
      Value += action;

    public void Unsubscribe(Action<T> action) =>
      Value -= action;

    [Button]
    public void Invoke(T arg) =>
      Value?.Invoke(arg);
  }

  [Serializable]
  public class ObservableAction<T1, T2> : ObservableValue<Action<T1, T2>>, IObservableAction<T1, T2>
  {
    public void Subscribe(Action<T1, T2> action) =>
      Value += action;

    public void Unsubscribe(Action<T1, T2> action) =>
      Value -= action;

    [Button]
    public void Invoke(T1 arg1, T2 arg2) =>
      Value?.Invoke(arg1, arg2);
  }

  [Serializable]
  public class ObservableAction<T1, T2, T3> : ObservableValue<Action<T1, T2, T3>>, IObservableAction<T1, T2, T3>
  {
    public void Subscribe(Action<T1, T2, T3> action) =>
      Value += action;

    public void Unsubscribe(Action<T1, T2, T3> action) =>
      Value -= action;

    [Button]
    public void Invoke(T1 arg1, T2 arg2, T3 arg3) =>
      Value?.Invoke(arg1, arg2, arg3);
  }
}
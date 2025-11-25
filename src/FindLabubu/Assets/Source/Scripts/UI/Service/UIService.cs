using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Source.Scripts.UI.Behaviours;
using Source.Scripts.UI.Behaviours.Popups;
using Source.Scripts.UI.Behaviours.Windows;
using Source.Scripts.UI.Behaviours.Windows.InterstitialScreen;
using Source.Scripts.UI.Factories;
using UnityEngine.EventSystems;

namespace Source.Scripts.UI.Service
{
  public class UIService
  {
    private readonly Dictionary<Type, MonoWindow> _openedWindows = new();
    private readonly WindowFactory _windowFactory;
    private readonly PopupFactory _popupFactory;

    public UIService(WindowFactory windowFactory, PopupFactory popupFactory, UIRoot root)
    {
      _popupFactory = popupFactory;
      _windowFactory = windowFactory;
      UIRoot = root;
    }

    private UIRoot UIRoot { get; }
    public InterstitialWatcher InterstitialWatcher => UIRoot.InterstitialWatcher;
    public LoadingScreen LoadingScreen => UIRoot.LoadingScreen;
    public EventSystem UIInputRoot => UIRoot.UIInputRoot;

    public async UniTaskVoid Open<TWindow>() where TWindow : MonoWindow
    {
      Type type = typeof(TWindow);

      if (_openedWindows.TryGetValue(type, out MonoWindow window) && window is not null)
        return;
      window = await _windowFactory.Create<TWindow>(UIRoot.WindowsRoot);
      _openedWindows[type] = window;
      window.Open();
    }

    public void Close<TWindow>() where TWindow : MonoWindow
    {
      if (_openedWindows.Remove(typeof(TWindow), out MonoWindow window))
        window.Close();
    }

    public void CloseAllWindows()
    {
      foreach (MonoWindow window in _openedWindows.Values) 
        window.Close();
      
      _openedWindows.Clear();
    }

    public bool TryGet<TWindow>(out TWindow window) where TWindow : MonoWindow
    {
      if (_openedWindows.TryGetValue(typeof(TWindow), out MonoWindow windowBase) && windowBase is TWindow tWindow)
      {
        window = tWindow;
        return true;
      }
      window = null;
      return false;
    }

    public async UniTask ShowPopup<TPopup>(params object[] args) where TPopup : MonoPopup
    {
      TPopup popup = await _popupFactory.Create<TPopup>(UIRoot.PopupsRoot);
      popup.Open(args);
    }
  }
}
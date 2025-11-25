using Source.Scripts.Infrastructure.Services.Audio.Behaviours;
using Source.Scripts.Infrastructure.Services.Audio.Service;
using Source.Scripts.UI.Common;
using Source.Scripts.UI.Extensions;
using UnityEngine;
using UnityEngine.Scripting;

namespace Source.Scripts.UI.Behaviours.Windows.HUD
{
  [Preserve]
  public class AudioButtonsPresenter
  {
    private const string MUSIC_ON_KEY = "MUSIC_ON";
    private const string FX_ON_KEY = "FX_ON";

    private readonly AudioPlayer _audioPlayer;

    private EnableDisableButton _soundsButton;
    private EnableDisableButton _musicButton;

    public AudioButtonsPresenter(AudioService audio) =>
      _audioPlayer = audio.Player;

    public void Setup(EnableDisableButton soundsButton, EnableDisableButton musicButton)
    {
      _musicButton = musicButton;
      _soundsButton = soundsButton;

      int mus = PlayerPrefs.GetInt(MUSIC_ON_KEY, 1);
      int fx = PlayerPrefs.GetInt(FX_ON_KEY, 1);

      if (mus == 1)
        _audioPlayer.PlayTheme();

      _audioPlayer.SetFxVolume(fx);
      _audioPlayer.SetUIVolume(fx);

      _musicButton.SetEnabledView(_audioPlayer.IsThemePlaying);
      _soundsButton.SetEnabledView(_audioPlayer.IsFxPlaying);
    }

    public void Enable()
    {
      _soundsButton.Button.AddListener(OnSoundButtonClicked);
      _musicButton.Button.AddListener(OnMusicButtonClicked);
    }

    public void Disable()
    {
      _soundsButton.Button.RemoveListener(OnSoundButtonClicked);
      _musicButton.Button.RemoveListener(OnMusicButtonClicked);
    }

    private void OnSoundButtonClicked()
    {
      if (_audioPlayer.IsFxPlaying)
      {
        PlayerPrefs.SetInt(FX_ON_KEY, 0);
        _audioPlayer.SetFxVolume(0);
        _audioPlayer.SetUIVolume(0);
        _soundsButton.SetEnabledView(false);
      }
      else
      {
        PlayerPrefs.SetInt(FX_ON_KEY, 1);
        _audioPlayer.SetFxVolume(1);
        _audioPlayer.SetUIVolume(1);
        _soundsButton.SetEnabledView(true);
      }
      PlayerPrefs.Save();
    }

    private void OnMusicButtonClicked()
    {
      if (_audioPlayer.IsThemePlaying)
        _audioPlayer.StopTheme();
      else
        _audioPlayer.PlayTheme();
      
      _musicButton.SetEnabledView(_audioPlayer.IsThemePlaying);
      PlayerPrefs.SetInt(MUSIC_ON_KEY, _audioPlayer.IsThemePlaying ? 1 : 0);
      PlayerPrefs.Save();
    }
  }
}
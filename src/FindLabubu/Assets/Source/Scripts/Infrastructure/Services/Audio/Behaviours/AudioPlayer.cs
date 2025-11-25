using UnityEngine;
using UnityEngine.Audio;

namespace Source.Scripts.Infrastructure.Services.Audio.Behaviours
{
  public class AudioPlayer : MonoBehaviour
  {
    private const string Master = "MasterVolume";
    private const string Theme = "ThemeVolume";
    private const string Fx = "FxVolume";
    private const string UI = "UIVolume";
    private const float SliderMinimalThreshold = 0.0001f;
    private const float Multiplier = 20f;
    
    [SerializeField] private AudioMixer _mixer;
    [SerializeField] private AudioSource _themeSource;
    [SerializeField] private AudioSource _fxSource;
    [SerializeField] private AudioSource _uiSource;
    
    public static AudioPlayer Instance { get; private set; }
    public bool IsThemePlaying => _themeSource.isPlaying;
    public bool IsFxPlaying => _mixer.GetFloat(Fx, out float value) && value > -80;
    public bool IsUiPlaying => _mixer.GetFloat(UI, out float value) && value > -80;

    private void Awake()
    {
      if (Instance != null)
      {
        Destroy(gameObject);
        return;
      }
      Instance = this;
    }

    public void SetMasterVolume(float value) => SetVolume(Master, value);
    public void SetThemeVolume(float value) => SetVolume(Theme, value);
    public void SetFxVolume(float value) => SetVolume(Fx, value);
    public void SetUIVolume(float value) => SetVolume(UI, value);
    public void PlayOneShotFxSound(AudioClip clip, float volume = 0.5f) => _fxSource.PlayOneShot(clip, volume);
    public void PlayOneShotUISound(AudioClip clip, float volume = 0.5f) => _uiSource.PlayOneShot(clip, volume);
    public void SetTheme(AudioClip clip) => _themeSource.clip = clip;
    
    public void PlayTheme() => _themeSource.Play();
    public void PauseTheme() => _themeSource.Pause();
    public void UnpauseTheme() => _themeSource.UnPause();
    public void StopTheme() => _themeSource.Stop();

    private void SetVolume(string mixerParameter, float value) => 
      _mixer.SetFloat(mixerParameter, Mathf.Log10(Mathf.Max(value, SliderMinimalThreshold)) * Multiplier);
  }
}
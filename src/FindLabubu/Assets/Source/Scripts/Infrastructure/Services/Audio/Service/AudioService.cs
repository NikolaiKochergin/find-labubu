using Source.Scripts.Infrastructure.Lifecycle;
using Source.Scripts.Infrastructure.Services.Audio.Behaviours;

namespace Source.Scripts.Infrastructure.Services.Audio.Service
{
  public class AudioService : IPausable
  {
    private const float MutedVolume = 0.0f;
    private const float UnMutedVolume = 1.0f;

    public AudioService(AudioPlayer audioPlayer) => 
      Player = audioPlayer;

    public AudioPlayer Player { get; }

    public void OnPause()
    {
      Player.PauseTheme();
      Player.SetMasterVolume(MutedVolume);
    }

    public void OnResume()
    {
      Player.UnpauseTheme();
      Player.SetMasterVolume(UnMutedVolume);
    }
  }
}
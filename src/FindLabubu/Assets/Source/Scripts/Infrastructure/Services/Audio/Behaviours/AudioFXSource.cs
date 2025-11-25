using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.Audio.Behaviours
{
  public class AudioFXSource : MonoBehaviour
  {
    [SerializeField] private AudioClip _audioClip;
    [SerializeField, Range(0, 1)] private float _volume = 0.5f;

    public void PlayOneShot() => 
      PlayOneShot(_audioClip);

    public void PlayOneShot(AudioClip audioClip) => 
      AudioPlayer.Instance.PlayOneShotFxSound(audioClip, _volume);
  }
}
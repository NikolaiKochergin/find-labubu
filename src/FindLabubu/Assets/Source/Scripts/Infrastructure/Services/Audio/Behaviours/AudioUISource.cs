using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.Audio.Behaviours
{
  public class AudioUISource : MonoBehaviour
  {
    [SerializeField] private AudioClip _audioClip;
    [SerializeField, Range(0, 1)] private float _volume = 1f;

    public void PlayOneShot() => 
      PlayOneShot(_audioClip);

    public void PlayOneShot(AudioClip audioClip) => 
      AudioPlayer.Instance.PlayOneShotUISound(audioClip, _volume);
  }
}
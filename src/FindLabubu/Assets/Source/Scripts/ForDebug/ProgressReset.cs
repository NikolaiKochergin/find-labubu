using UnityEngine;
using VervePlace.YandexGames;

namespace Source.Scripts.ForDebug
{
  public class ProgressReset : MonoBehaviour
  {
    private void Update()
    {
      if (Input.GetKeyDown(KeyCode.Backspace) && YandexGamesSDK.Environment.payload == "degug15651")
      {
        PlayerAccount.SetCloudSaveData("", true);
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
      }
    }
  }
}
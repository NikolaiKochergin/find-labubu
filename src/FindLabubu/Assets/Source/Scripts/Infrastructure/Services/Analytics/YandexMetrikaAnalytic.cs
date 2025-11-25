using VervePlace.YandexGames;

namespace Source.Scripts.Infrastructure.Services.Analytics
{
  public class YandexMetrikaAnalytic : IAnalytic
  {
    public void OnSendEvent(string message) => 
      YandexMetrica.Send(message);
  }
}
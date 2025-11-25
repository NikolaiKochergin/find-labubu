namespace Source.Scripts.Infrastructure.Services.Analytics
{
  public interface IAnalytic
  {
    void OnSendEvent(string message);
  }
}
namespace Source.Scripts.Infrastructure.Services.Analytics
{
  public interface IAnalyticService
  {
    void SendEvent(string message);
  }
}
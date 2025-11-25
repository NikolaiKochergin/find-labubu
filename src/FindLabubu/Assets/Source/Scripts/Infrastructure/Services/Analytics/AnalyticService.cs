using System.Collections.Generic;

namespace Source.Scripts.Infrastructure.Services.Analytics
{
  public class AnalyticService : IAnalyticService
  {
    private readonly List<IAnalytic> _analytics = new();
    
    public AnalyticService(IEnumerable<IAnalytic> analytics) => 
      _analytics.AddRange(analytics);

    public void SendEvent(string message)
    {
      foreach (IAnalytic analytic in _analytics) 
        analytic.OnSendEvent(message);
    }
  }
}
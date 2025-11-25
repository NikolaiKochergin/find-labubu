namespace Source.Scripts.Infrastructure.Lifecycle
{
  public interface IPausable
  {
    void OnPause();
    void OnResume();
  }
}
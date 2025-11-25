namespace Source.Scripts.Gameplay.Meta.Service
{
  public class MetaDataService
  {
    public string CurrentLevelName { get; private set; }

    public void Setup(string currentLevelName) => 
      CurrentLevelName = currentLevelName;

    public void SetCurrentLevelName(string currentLevelName) => 
      CurrentLevelName = currentLevelName;
  }
}
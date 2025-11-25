using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Source.Scripts.Gameplay.Atlas.StaticData
{
  [CreateAssetMenu(
    menuName = "FindAMeme/Create LabubuDatabase", 
    fileName = "LabubuDatabase")]
  public class LabubuDatabase : ScriptableObject
  {
    [SerializeField] private List<LabubuConfig> _labubuConfigs;
    
    public IReadOnlyDictionary<string, LabubuConfig> LabubuConfigs => 
      _labubuConfigs
        .Where(x => x.NameId != string.Empty)
        .ToDictionary(x => x.NameId, x => x);
  }
}
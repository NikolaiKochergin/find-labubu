using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace Source.Scripts.Infrastructure.Services.Localization
{
  public static class LocalizationExtensions
  {
    public static async UniTask LocalizeAsync(
      this TMP_Text target, 
      TableReference tableKey, 
      string entryKey, 
      Locale locale = null,
      string fallback = "") =>
      target.text = (await LocalizationSettings.StringDatabase
          .GetTableEntryAsync(tableKey, entryKey, locale)
          .ToUniTask()).Entry?
        .GetLocalizedString() ?? fallback;
  }
}
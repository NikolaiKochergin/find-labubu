using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;

namespace Source.Scripts.Tools.Editor
{
  public static class AddressablesLoggingFix
  {
    [MenuItem("Tools/Addressables/🛠 Включить подробный лог билда")]
    public static void EnableDetailedLog()
    {
      var settings = AddressableAssetSettingsDefaultObject.Settings;
      if (settings == null)
      {
        Debug.LogError("❌ AddressableAssetSettings не найдены.");
        return;
      }

      SerializedObject so = new SerializedObject(settings);
      var logProp = so.FindProperty("m_BuildSettings.m_LogLevel");

      if (logProp == null)
      {
        Debug.LogWarning("⚠️ Поле логирования не найдено. Возможно, структура поменялась.");
        return;
      }

      logProp.intValue = 2; // 0 = None, 1 = Minimal, 2 = Detailed
      so.ApplyModifiedProperties();

      Debug.Log("✅ Подробный лог Addressables включён.");
    }
  }
}
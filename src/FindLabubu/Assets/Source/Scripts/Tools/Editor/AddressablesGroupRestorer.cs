using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace Source.Scripts.Tools.Editor
{
  public static class AddressablesGroupRestorer
  {
    [MenuItem("Tools/Addressables/Restore All Groups")]
    public static void Restore()
    {
      var settings = AddressableAssetSettingsDefaultObject.Settings;
      string[] guids = AssetDatabase.FindAssets("t:AddressableAssetGroup", new[] { "Assets/AddressableAssetsData/AssetGroups" });

      int restoredCount = 0;

      foreach (var guid in guids)
      {
        string path = AssetDatabase.GUIDToAssetPath(guid);
        var group = AssetDatabase.LoadAssetAtPath<AddressableAssetGroup>(path);

        if (group == null)
          continue;

        if (!settings.groups.Contains(group))
        {
          // Привязываем вручную
          SerializedObject so = new SerializedObject(group);
          var prop = so.FindProperty("m_Settings");
          prop.objectReferenceValue = settings;
          so.ApplyModifiedPropertiesWithoutUndo();

          settings.groups.Add(group);
          EditorUtility.SetDirty(group);
          restoredCount++;
          Debug.Log($"✅ Group restored: {group.Name}");
        }
      }

      if (restoredCount == 0)
        Debug.Log("Все группы уже подключены.");
      else
        Debug.Log($"Восстановлено групп: {restoredCount}");

      EditorUtility.SetDirty(settings);
      AssetDatabase.SaveAssets();
    }
  }
}
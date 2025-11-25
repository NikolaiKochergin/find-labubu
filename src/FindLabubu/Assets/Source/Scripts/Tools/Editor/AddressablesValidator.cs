using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;

namespace Source.Scripts.Tools.Editor
{
    public static class AddressablesValidator
    {
        [MenuItem("Tools/Addressables/🩺 Check for Broken Groups and Entries")]
        public static void ValidateGroups()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;

            if (settings == null)
            {
                Debug.LogError("❌ AddressableAssetSettings не найден.");
                return;
            }

            Debug.Log("🔍 Начинаем проверку Addressables...");

            for (int i = 0; i < settings.groups.Count; i++)
            {
                var group = settings.groups[i];

                if (group == null)
                {
                    Debug.LogError($"❗ [Group #{i}] Null group в списке settings.groups");
                    continue;
                }

                // Проверка привязки к Settings
                SerializedObject so = new SerializedObject(group);
                var settingsProp = so.FindProperty("m_Settings");
                if (settingsProp == null || settingsProp.objectReferenceValue == null)
                {
                    Debug.LogError($"❗ Group '{group.name}' не привязана к Settings (m_Settings is null)");
                }

                // Проверка записей
                if (group.entries == null)
                {
                    Debug.LogError($"❗ Group '{group.name}' → group.entries == null");
                    continue;
                }

                foreach (var entry in group.entries)
                {
                    if (entry == null)
                    {
                        Debug.LogError($"❗ Group '{group.name}' содержит null entry");
                        continue;
                    }

                    if (string.IsNullOrEmpty(entry.address))
                    {
                        Debug.LogWarning($"⚠️ Entry без address в группе '{group.name}'");
                    }

                    if (string.IsNullOrEmpty(entry.AssetPath))
                    {
                        Debug.LogWarning($"⚠️ Entry '{entry.address}' в группе '{group.name}' → AssetPath пуст");
                    }

                    var asset = AssetDatabase.LoadMainAssetAtPath(entry.AssetPath);
                    if (asset == null)
                    {
                        Debug.LogError($"❗ Entry '{entry.address}' → Asset не найден по пути: {entry.AssetPath}");
                    }
                }
            }

            Debug.Log("✅ Проверка завершена.");
        }
    }
}

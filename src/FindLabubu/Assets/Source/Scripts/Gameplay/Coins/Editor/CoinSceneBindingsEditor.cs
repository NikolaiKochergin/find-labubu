using System.Collections.Generic;
using System.Linq;
using Source.Scripts.Gameplay.Coins.Behaviours;
using UnityEditor;
using UnityEngine;

namespace Source.Scripts.Gameplay.Coins.Editor
{
    [CustomEditor(typeof(CoinSceneBindings))]
    public class CoinSceneBindingsEditor : UnityEditor.Editor
    {
        private CoinSceneBindings _bindings;

        private void OnEnable()
        {
            _bindings = (CoinSceneBindings)target;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();  // Обновляем только один раз в начале

            EditorGUILayout.LabelField("🎯 Coin Spawn Points", EditorStyles.boldLabel);

            var idToCount = new Dictionary<string, int>();
            foreach (var point in _bindings.SpawnPoints.Where(p => p.Value != null).Select(p => p.Value))
            {
                string id = point.Id;
                if (!string.IsNullOrEmpty(id))
                {
                    if (!idToCount.ContainsKey(id))
                        idToCount[id] = 1;
                    else
                        idToCount[id]++;
                }
            }

            // Отображаем все spawn points с проверкой на дубликаты
            foreach (var point in _bindings.SpawnPoints.Values)
            {
                if (point == null)
                {
                    EditorGUILayout.HelpBox("⚠️ Null в списке SpawnPoints", MessageType.Warning);
                    continue;
                }

                string id = point.Id;
                Color color = GUI.color;

                if (string.IsNullOrEmpty(id))
                    GUI.color = Color.yellow;
                else if (idToCount[id] > 1)
                    GUI.color = Color.red;
                else
                    GUI.color = Color.white;

                EditorGUILayout.ObjectField($"ID: {id}", point, typeof(CoinSpawnPoint), allowSceneObjects: true);
                GUI.color = color;
            }

            EditorGUILayout.Space(10);

            // Кнопки для сканирования, автоматического присвоения и проверки валидности Id
            if (GUILayout.Button("🔄 Сканировать сцену и собрать Spawn Points"))
            {
                CollectSpawnPoints();
            }

            if (GUILayout.Button("🧩 Auto-Assign уникальные Id"))
            {
                AssignIds();
            }

            if (GUILayout.Button("🧪 Проверить валидность Id"))
            {
                ValidateIds();
            }

            // Применяем изменения только после того, как пользователь явно инициировал действие
            serializedObject.ApplyModifiedProperties();
        }

        // Метод для сбора всех CoinSpawnPoints в сцене
        private void CollectSpawnPoints()
        {
            var allPoints = FindObjectsByType<CoinSpawnPoint>(FindObjectsSortMode.None)
                .OrderBy(x => x.gameObject.name)
                .ToList();

            Undo.RecordObject(_bindings, "Collect Coin SpawnPoints");

            SerializedObject so = new SerializedObject(_bindings);
            var listProp = so.FindProperty("_spawnPoints");

            listProp.ClearArray(); // Очистка текущих точек спауна
            for (int i = 0; i < allPoints.Count; i++)
            {
                listProp.InsertArrayElementAtIndex(i);
                listProp.GetArrayElementAtIndex(i).objectReferenceValue = allPoints[i];
            }

            // Применяем изменения только после сбора точек
            so.ApplyModifiedProperties();
            Debug.Log($"✅ Найдено и добавлено: {allPoints.Count} CoinSpawnPoints");
        }

        // Метод для автоматического присвоения уникальных Id
        private void AssignIds()
        {
            var spawnPoints = FindObjectsByType<CoinSpawnPoint>(FindObjectsSortMode.None);
            Undo.RecordObjects(spawnPoints, "Assign IDs");

            for (int i = 0; i < spawnPoints.Length; i++)
            {
                var so = new SerializedObject(spawnPoints[i]);
                var idProp = so.FindProperty("<Id>k__BackingField");
                idProp.stringValue = $"coin_{i}";
                so.ApplyModifiedProperties();
            }

            Debug.Log("🧩 Уникальные Id присвоены всем CoinSpawnPoint");
        }

        // Метод для проверки валидности Id (пустых или дубликатов)
        private void ValidateIds()
        {
            var spawnPoints = FindObjectsByType<CoinSpawnPoint>(FindObjectsSortMode.None);
            var duplicateCheck = new HashSet<string>();
            var issues = new List<string>();

            foreach (var point in spawnPoints)
            {
                string id = point.Id;
                if (string.IsNullOrEmpty(id))
                    issues.Add($"❌ Пустой Id у {point.name}");
                else if (!duplicateCheck.Add(id))
                    issues.Add($"❌ Дубликат Id \"{id}\" у {point.name}");
            }

            if (issues.Count == 0)
                Debug.Log("✅ Все Id уникальны и заданы.");
            else
                Debug.LogWarning(string.Join("\n", issues));
        }
    }
}

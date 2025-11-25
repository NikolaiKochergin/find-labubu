using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Source.Scripts.Gameplay.Coins.Editor
{
    // Это класс для создания окна в редакторе
    public class SpriteCollectorFromPrefabsWindow : EditorWindow
    {
        private List<Object> selectedPrefabs = new List<Object>();  // Список выбранных префабов

        // Окно для выбора префабов
        [MenuItem("Tools/Collect Sprites from Prefabs to Atlas")]
        public static void ShowWindow()
        {
            // Создание окна в редакторе
            GetWindow<SpriteCollectorFromPrefabsWindow>("Sprite Collector");
        }

        // Рисуем окно для выбора префабов
        private void OnGUI()
        {
            GUILayout.Label("Select Prefabs to Collect Sprites", EditorStyles.boldLabel);

            // Выбор префабов
            EditorGUILayout.BeginVertical();
            foreach (var prefab in selectedPrefabs)
            {
                if (prefab != null && GUILayout.Button(prefab.name))
                {
                    selectedPrefabs.Remove(prefab);
                    break;
                }
            }
            
            // Кнопка для добавления нового префаба
            if (GUILayout.Button("Add Prefab"))
            {
                selectedPrefabs.Add(null);  // Добавляем пустой элемент для выбора
            }
            
            EditorGUILayout.EndVertical();

            // Кнопка для сбора спрайтов
            if (GUILayout.Button("Collect Sprites and Add to Atlas"))
            {
                // Собираем спрайты из выбранных префабов
                CollectSpritesAndAddToAtlas(selectedPrefabs);
            }
        }

        // Основной метод для сбора спрайтов и добавления их в атлас
        public static void CollectSpritesAndAddToAtlas(List<Object> prefabs)
        {
            // Создаем или находим атлас, в который будем собирать спрайты
            string atlasPath = "Assets/Atlases/MySpritesAtlas.spriteatlas";
            SpriteAtlas spriteAtlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);

            if (spriteAtlas == null)
            {
                spriteAtlas = new SpriteAtlas();
                AssetDatabase.CreateAsset(spriteAtlas, atlasPath);
            }

            HashSet<Sprite> collectedSprites = new HashSet<Sprite>(); // Множество для хранения уникальных спрайтов

            // Процесс сбора спрайтов из выбранных префабов
            foreach (var prefab in prefabs)
            {
                if (prefab == null) continue;
                GameObject prefabObject = (GameObject)prefab;
                CollectSpritesFromPrefab(prefabObject, collectedSprites);
            }

            // Добавляем спрайты в атлас
            AddSpritesToAtlas(spriteAtlas, collectedSprites);
        }

        // Метод для сбора спрайтов из выбранного префаба
        private static void CollectSpritesFromPrefab(GameObject prefab, HashSet<Sprite> collectedSprites)
        {
            // Проверяем компоненты Image
            var imageComponents = prefab.GetComponentsInChildren<Image>(true);
            foreach (var image in imageComponents)
            {
                if (image.sprite != null)
                {
                    collectedSprites.Add(image.sprite);
                }
            }

            // Проверяем компоненты SpriteRenderer
            var spriteRendererComponents = prefab.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var spriteRenderer in spriteRendererComponents)
            {
                if (spriteRenderer.sprite != null)
                {
                    collectedSprites.Add(spriteRenderer.sprite);
                }
            }

            // Проверяем компоненты RawImage (если есть)
            var rawImageComponents = prefab.GetComponentsInChildren<RawImage>(true);
            foreach (var rawImage in rawImageComponents)
            {
                if (rawImage.texture is Texture2D texture)
                {
                    var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                    collectedSprites.Add(sprite);
                }
            }
        }

        // Метод для добавления спрайтов в атлас
        private static void AddSpritesToAtlas(SpriteAtlas spriteAtlas, HashSet<Sprite> sprites)
        {
            List<Sprite> spriteList = new List<Sprite>(sprites);

            // Получаем SerializedObject для работы с атласом
            SerializedObject serializedAtlas = new SerializedObject(spriteAtlas);
            var packedSprites = serializedAtlas.FindProperty("m_PackedSprites");

            // Добавляем спрайты в атлас
            foreach (var sprite in spriteList)
            {
                packedSprites.InsertArrayElementAtIndex(packedSprites.arraySize);
                packedSprites.GetArrayElementAtIndex(packedSprites.arraySize - 1).objectReferenceValue = sprite;
            }

            // Сохраняем изменения в атласе
            serializedAtlas.ApplyModifiedProperties();

            // Сохраняем атлас в проекте
            EditorUtility.SetDirty(spriteAtlas);
            AssetDatabase.SaveAssets();

            Debug.Log("Sprites have been added to the Atlas successfully.");
        }
    }
}

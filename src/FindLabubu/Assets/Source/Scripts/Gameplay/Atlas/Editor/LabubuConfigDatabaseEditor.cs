using System.Collections.Generic;
using Source.Scripts.Gameplay.Atlas.StaticData;
using UnityEditor;
using UnityEngine;

namespace Source.Scripts.Gameplay.Atlas.Editor
{
    [CustomEditor(typeof(LabubuDatabase))]
    public class LabubuConfigDatabaseEditor : UnityEditor.Editor
    {
        private SerializedProperty _labubuConfigsProp;
        private HashSet<string> _nameIdSet;
        private List<int> _duplicateIndices;
        private List<int> _emptyIndices;

        private void OnEnable()
        {
            _labubuConfigsProp = serializedObject.FindProperty("_labubuConfigs");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("Labubu Configs", EditorStyles.boldLabel);

            CollectValidation();

            for (int i = 0; i < _labubuConfigsProp.arraySize; i++)
            {
                SerializedProperty element = _labubuConfigsProp.GetArrayElementAtIndex(i);
                SerializedProperty nameIdProp = element.FindPropertyRelative("<NameId>k__BackingField");
                SerializedProperty iconProp = element.FindPropertyRelative("<Icon>k__BackingField");
                SerializedProperty referenceProp = element.FindPropertyRelative("<Reference>k__BackingField");
                SerializedProperty descriptionProp = element.FindPropertyRelative("<Description>k__BackingField");

                Color originalColor = GUI.backgroundColor;
                if (_duplicateIndices.Contains(i))
                    GUI.backgroundColor = new Color(1f, 0.1f, 0.1f); // red
                else if (_emptyIndices.Contains(i))
                    GUI.backgroundColor = new Color(1f, 1f, 0.1f); // yellow

                EditorGUILayout.BeginVertical("box");

                GUI.backgroundColor = originalColor;
                EditorGUILayout.LabelField($"Config {i + 1}", EditorStyles.boldLabel);

                EditorGUILayout.BeginHorizontal();
                DrawPreview(iconProp.objectReferenceValue as Sprite);
                EditorGUILayout.BeginVertical();
                EditorGUILayout.PropertyField(iconProp);
                EditorGUILayout.EndVertical();
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                DrawPreview(GetPreviewTextureFromReference(referenceProp));
                EditorGUILayout.BeginVertical();
                EditorGUILayout.PropertyField(referenceProp);
                EditorGUILayout.EndVertical();
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.PropertyField(nameIdProp);
                EditorGUILayout.PropertyField(descriptionProp);

                if (GUILayout.Button("Remove"))
                {
                    _labubuConfigsProp.DeleteArrayElementAtIndex(i);
                    break;
                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(5);
            }

            if (GUILayout.Button("Add New Config"))
            {
                _labubuConfigsProp.InsertArrayElementAtIndex(_labubuConfigsProp.arraySize);
            }

            EditorGUILayout.Space();
            DrawValidationMessages();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawPreview(Object obj)
        {
            Texture2D tex = obj ? AssetPreview.GetAssetPreview(obj) : Texture2D.grayTexture;
            GUILayout.Box(tex, GUILayout.Width(48), GUILayout.Height(48));
        }

        private Texture2D GetPreviewTextureFromReference(SerializedProperty referenceProp)
        {
            if (referenceProp == null) return null;

            SerializedProperty guidProp = referenceProp.FindPropertyRelative("m_AssetGUID");
            if (guidProp == null || string.IsNullOrEmpty(guidProp.stringValue))
                return null;

            string assetPath = AssetDatabase.GUIDToAssetPath(guidProp.stringValue);
            GameObject obj = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            return obj ? AssetPreview.GetAssetPreview(obj) : null;
        }

        private void CollectValidation()
        {
            _nameIdSet = new HashSet<string>();
            _duplicateIndices = new List<int>();
            _emptyIndices = new List<int>();

            for (int i = 0; i < _labubuConfigsProp.arraySize; i++)
            {
                SerializedProperty element = _labubuConfigsProp.GetArrayElementAtIndex(i);
                SerializedProperty nameIdProp = element.FindPropertyRelative("<NameId>k__BackingField");
                string nameId = nameIdProp.stringValue;

                if (string.IsNullOrEmpty(nameId))
                {
                    _emptyIndices.Add(i);
                }
                else if (!_nameIdSet.Add(nameId))
                {
                    _duplicateIndices.Add(i);
                }
            }
        }

        private void DrawValidationMessages()
        {
            if (_emptyIndices.Count > 0)
            {
                EditorGUILayout.HelpBox(
                    $"{_emptyIndices.Count} config(s) have empty NameId.",
                    MessageType.Warning);
            }

            if (_duplicateIndices.Count > 0)
            {
                EditorGUILayout.HelpBox(
                    $"Duplicate NameId(s) found at indices: {string.Join(", ", _duplicateIndices)}",
                    MessageType.Error);
            }
        }
    }
}
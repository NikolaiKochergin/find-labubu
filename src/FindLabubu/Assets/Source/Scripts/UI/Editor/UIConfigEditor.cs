#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Source.Scripts.UI.Behaviours.Windows;
using Source.Scripts.UI.Behaviours.Popups;
using Source.Scripts.UI.Configs;
using UnityEditor;
using UnityEngine;

namespace Source.Scripts.UI.Editor
{
    [CustomEditor(typeof(UIConfig))]
    public class UIConfigEditor : UnityEditor.Editor
    {
        private SerializedProperty _windowEntries;
        private SerializedProperty _popupEntries;
        private readonly HashSet<string> _duplicates = new();

        private void OnEnable()
        {
            _windowEntries = serializedObject.FindProperty("_windowEntries");
            _popupEntries = serializedObject.FindProperty("_popupEntries");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            _duplicates.Clear();

            DetectDuplicates(_windowEntries);
            DetectDuplicates(_popupEntries);

            EditorGUILayout.LabelField("🪟 UI Window Map", EditorStyles.boldLabel);
            DrawEntries(_windowEntries, typeof(MonoWindow), "WindowReference", "TypeName");

            EditorGUILayout.Space(20);

            EditorGUILayout.LabelField("📦 UI Popup Map", EditorStyles.boldLabel);
            DrawEntries(_popupEntries, typeof(MonoPopup), "PopupReference", "TypeName");

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawEntries(SerializedProperty listProp, Type baseType, string referenceName, string typeNameName)
        {
            for (int i = 0; i < listProp.arraySize; i++)
            {
                SerializedProperty entry = listProp.GetArrayElementAtIndex(i);
                SerializedProperty reference = entry.FindPropertyRelative(referenceName);
                SerializedProperty typeName = entry.FindPropertyRelative(typeNameName);

                EditorGUILayout.BeginVertical(GUI.skin.box);
                EditorGUILayout.PropertyField(reference, new GUIContent($"Entry [{i}]"));

                SerializedProperty guidProp = reference.FindPropertyRelative("m_AssetGUID");
                if (guidProp == null || string.IsNullOrEmpty(guidProp.stringValue))
                {
                    EditorGUILayout.HelpBox($"Missing reference to {baseType.Name} asset!", MessageType.Error);
                }

                AutoUpdateTypeNameFromGuid(reference, typeName, baseType);

                string displayName = GetTypeNameLabel(typeName.stringValue);
                EditorGUILayout.LabelField("Type:", displayName);

                if (_duplicates.Contains(typeName.stringValue))
                {
                    EditorGUILayout.HelpBox("A duplicate of this type already exists!", MessageType.Warning);
                }

                if (GUILayout.Button("Delete", GUILayout.Width(80)))
                {
                    listProp.DeleteArrayElementAtIndex(i);
                    break;
                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
            }

            if (GUILayout.Button("Add a new entry"))
            {
                listProp.InsertArrayElementAtIndex(listProp.arraySize);
            }
        }

        private static void AutoUpdateTypeNameFromGuid(SerializedProperty referenceProp, SerializedProperty typeNameProp, Type expectedType)
        {
            SerializedProperty guidProp = referenceProp.FindPropertyRelative("m_AssetGUID");

            if (guidProp == null || string.IsNullOrEmpty(guidProp.stringValue))
                return;

            string path = AssetDatabase.GUIDToAssetPath(guidProp.stringValue);
            UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath(path, expectedType);

            if (asset == null || asset.GetType() == null)
            {
                typeNameProp.stringValue = "";
                return;
            }

            string newType = asset.GetType().AssemblyQualifiedName;

            if (typeNameProp.stringValue == newType)
                return;

            typeNameProp.stringValue = newType;
            referenceProp.serializedObject.ApplyModifiedProperties();
        }

        private void DetectDuplicates(SerializedProperty listProp)
        {
            HashSet<string> seen = new();

            for (int i = 0; i < listProp.arraySize; i++)
            {
                string typeName = listProp.GetArrayElementAtIndex(i)
                    .FindPropertyRelative("TypeName")
                    .stringValue;

                if (string.IsNullOrEmpty(typeName))
                    continue;

                if (!seen.Add(typeName))
                    _duplicates.Add(typeName);
            }
        }

        private static string GetTypeNameLabel(string typeName)
        {
            if (string.IsNullOrEmpty(typeName))
                return "<not defined>";

            Type type = Type.GetType(typeName);
            return type?.Name ?? "<not found>";
        }
    }
}
#endif

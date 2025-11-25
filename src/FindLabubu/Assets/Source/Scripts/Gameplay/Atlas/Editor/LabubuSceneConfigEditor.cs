using System.Collections.Generic;
using System.Linq;
using Source.Scripts.Gameplay.Atlas.Behaviours;
using Source.Scripts.Utils.SmartDebug;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Source.Scripts.Gameplay.Atlas.Editor
{
  [CustomEditor(typeof(LabubuSceneBindings))]
  public class LabubuSceneConfigEditor : UnityEditor.Editor
  {
    private SerializedProperty _bindingsProp;

    private static readonly Color EmptyIdColor = new(1f, 1f, 0.1f);
    private static readonly Color DuplicateIdColor = new(1f, 0.3f, 0.3f);
    private static readonly Color ValidIdColor = new(0.3f, 1f, 0.3f);
    private static readonly Color NullReferenceColor = Color.gray;

    private void OnEnable()
    {
      _bindingsProp = serializedObject.FindProperty("_labubus");
    }

    public override void OnInspectorGUI()
    {
      serializedObject.Update();

      EditorGUILayout.LabelField("⚙ Labubu Bindings", EditorStyles.boldLabel);
      EditorGUILayout.Space(5);

      DrawLabubuListWithValidation();

      EditorGUILayout.Space();
      if (GUILayout.Button("🧩 Auto-fill bindings from scene"))
      {
        AutoFillBindings();
      }

      if (GUILayout.Button("🗑 Clear all bindings"))
      {
        _bindingsProp.ClearArray();
        serializedObject.ApplyModifiedProperties();
      }

      if (GUILayout.Button("🔤 Sort by NameId"))
      {
        SortBindingsByNameId();
      }

      serializedObject.ApplyModifiedProperties();
    }

    private void DrawLabubuListWithValidation()
    {
      List<int> emptyIndexes = new();
      Dictionary<string, List<int>> idToIndexes = new();

      for (int i = 0; i < _bindingsProp.arraySize; i++)
      {
        SerializedProperty element = _bindingsProp.GetArrayElementAtIndex(i);
        Labubu labubu = element.objectReferenceValue as Labubu;

        if (labubu != null && !string.IsNullOrWhiteSpace(labubu.NameId))
        {
          if (!idToIndexes.ContainsKey(labubu.NameId))
            idToIndexes[labubu.NameId] = new List<int>();
          idToIndexes[labubu.NameId].Add(i);
        }
      }

      HashSet<int> duplicateIndexes = idToIndexes
        .Where(pair => pair.Value.Count > 1)
        .SelectMany(pair => pair.Value)
        .ToHashSet();

      for (int i = 0; i < _bindingsProp.arraySize; i++)
      {
        SerializedProperty element = _bindingsProp.GetArrayElementAtIndex(i);
        Labubu labubu = element.objectReferenceValue as Labubu;

        Color originalColor = GUI.backgroundColor;

        if (labubu == null)
        {
          GUI.backgroundColor = NullReferenceColor;
        }
        else if (string.IsNullOrWhiteSpace(labubu.NameId))
        {
          emptyIndexes.Add(i);
          GUI.backgroundColor = EmptyIdColor;
        }
        else if (duplicateIndexes.Contains(i))
        {
          GUI.backgroundColor = DuplicateIdColor;
        }
        else
        {
          GUI.backgroundColor = ValidIdColor;
        }

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.PropertyField(element, new GUIContent($"Labubu {i + 1}"));

        if (labubu != null)
        {
          if (GUILayout.Button("Select", GUILayout.Width(60)))
          {
            Selection.activeObject = labubu.gameObject;
            EditorGUIUtility.PingObject(labubu.gameObject);

            if (SceneView.lastActiveSceneView != null)
            {
              SceneView.lastActiveSceneView.FrameSelected();
            }
          }
        }

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        GUI.backgroundColor = originalColor;
      }

      if (emptyIndexes.Count > 0)
      {
        EditorGUILayout.HelpBox(
          $"The following entries have empty NameId: {string.Join(", ", emptyIndexes.Select(i => i + 1))}",
          MessageType.Warning);
      }

      if (duplicateIndexes.Count > 0)
      {
        EditorGUILayout.HelpBox(
          $"Duplicate NameId(s) found at entries: {string.Join(", ", duplicateIndexes.Select(i => i + 1))}",
          MessageType.Error);
      }
    }

    private void AutoFillBindings()
    {
      LabubuSceneBindings config = (LabubuSceneBindings)target;
      List<Labubu> allLabubus = Resources.FindObjectsOfTypeAll<Labubu>()
        .Where(go => go.gameObject.scene.IsValid() && go.gameObject.scene == SceneManager.GetActiveScene())
        .ToList();

      _bindingsProp.ClearArray();
      for (int i = 0; i < allLabubus.Count; i++)
      {
        _bindingsProp.InsertArrayElementAtIndex(i);
        SerializedProperty element = _bindingsProp.GetArrayElementAtIndex(i);
        element.objectReferenceValue = allLabubus[i];
      }

      serializedObject.ApplyModifiedProperties();
      EditorUtility.SetDirty(config);
      Debug.Log("[LabubuEditor]".Orange() + $" Bindings updated: {allLabubus.Count} item(s) in scene: {SceneManager.GetActiveScene().name}");
    }

    private void SortBindingsByNameId()
    {
      List<Labubu> sorted = new List<Labubu>();
      for (int i = 0; i < _bindingsProp.arraySize; i++)
      {
        Labubu labubu = _bindingsProp.GetArrayElementAtIndex(i).objectReferenceValue as Labubu;
        if (labubu != null)
          sorted.Add(labubu);
      }

      sorted = sorted.OrderBy(l => l.NameId).ToList();

      _bindingsProp.ClearArray();
      for (int i = 0; i < sorted.Count; i++)
      {
        _bindingsProp.InsertArrayElementAtIndex(i);
        _bindingsProp.GetArrayElementAtIndex(i).objectReferenceValue = sorted[i];
      }

      serializedObject.ApplyModifiedProperties();
    }
  }
}
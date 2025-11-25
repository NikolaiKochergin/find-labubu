using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Source.Scripts.Gameplay.Respawn.Editor
{
  [CustomEditor(typeof(CheckPointSceneBindings))]
  public class CheckPointsSceneConfigEditor : UnityEditor.Editor
  {
    private SerializedProperty _checkPointsProp;

    private static readonly Color DuplicateIdColor = new(1f, 0.3f, 0.3f);
    private static readonly Color ValidIdColor = new(0.3f, 1f, 0.3f);
    private static readonly Color NullReferenceColor = Color.gray;

    private void OnEnable()
    {
      _checkPointsProp = serializedObject.FindProperty("_checkPoints");
    }

    public override void OnInspectorGUI()
    {
      serializedObject.Update();

      EditorGUILayout.LabelField("🚩 CheckPoint Bindings", EditorStyles.boldLabel);
      EditorGUILayout.Space(5);

      DrawCheckPointListWithValidation();

      EditorGUILayout.Space();
      if (GUILayout.Button("🧩 Auto-fill from scene"))
        AutoFillBindings();

      if (GUILayout.Button("🗑 Clear all"))
      {
        _checkPointsProp.ClearArray();
        serializedObject.ApplyModifiedProperties();
      }

      if (GUILayout.Button("🔢 Sort by Id"))
        SortBindingsById();

      serializedObject.ApplyModifiedProperties();
    }

    private void DrawCheckPointListWithValidation()
    {
      Dictionary<int, List<int>> idToIndexes = new();

      for (int i = 0; i < _checkPointsProp.arraySize; i++)
      {
        SerializedProperty element = _checkPointsProp.GetArrayElementAtIndex(i);
        CheckPoint checkpoint = element.objectReferenceValue as CheckPoint;

        if (checkpoint != null)
        {
          RenameCheckPointObject(checkpoint);
          if (!idToIndexes.ContainsKey(checkpoint.Id))
            idToIndexes[checkpoint.Id] = new List<int>();

          idToIndexes[checkpoint.Id].Add(i);
        }
      }

      HashSet<int> duplicateIndexes = idToIndexes
        .Where(pair => pair.Value.Count > 1)
        .SelectMany(pair => pair.Value)
        .ToHashSet();

      for (int i = 0; i < _checkPointsProp.arraySize; i++)
      {
        SerializedProperty element = _checkPointsProp.GetArrayElementAtIndex(i);
        CheckPoint checkpoint = element.objectReferenceValue as CheckPoint;

        Color originalColor = GUI.backgroundColor;

        if (checkpoint == null)
          GUI.backgroundColor = NullReferenceColor;
        else if (duplicateIndexes.Contains(i))
          GUI.backgroundColor = DuplicateIdColor;
        else
          GUI.backgroundColor = ValidIdColor;

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.PropertyField(element, new GUIContent($"CheckPoint {i + 1}"));

        if (checkpoint != null)
        {
          if (GUILayout.Button("Select", GUILayout.Width(60)))
          {
            Selection.activeObject = checkpoint.gameObject;
            EditorGUIUtility.PingObject(checkpoint.gameObject);
            SceneView.lastActiveSceneView?.FrameSelected();
          }
        }

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        GUI.backgroundColor = originalColor;
      }

      if (duplicateIndexes.Count > 0)
      {
        EditorGUILayout.HelpBox(
          $"Duplicate IDs found at: {string.Join(", ", duplicateIndexes.Select(i => i + 1))}",
          MessageType.Error);
      }
    }

    private void AutoFillBindings()
    {
      CheckPointSceneBindings binding = (CheckPointSceneBindings)target;
      List<CheckPoint> all = Resources.FindObjectsOfTypeAll<CheckPoint>()
        .Where(go => go.gameObject.scene.IsValid() && go.gameObject.scene == SceneManager.GetActiveScene())
        .ToList();

      _checkPointsProp.ClearArray();
      for (int i = 0; i < all.Count; i++)
      {
        _checkPointsProp.InsertArrayElementAtIndex(i);
        var element = _checkPointsProp.GetArrayElementAtIndex(i);
        element.objectReferenceValue = all[i];

        RenameCheckPointObject(all[i]);
      }

      serializedObject.ApplyModifiedProperties();
      EditorUtility.SetDirty(binding);
      Debug.Log($"[CheckPointEditor] Auto-filled {all.Count} CheckPoints.");
    }

    private void SortBindingsById()
    {
      List<CheckPoint> sorted = new();
      for (int i = 0; i < _checkPointsProp.arraySize; i++)
      {
        CheckPoint cp = _checkPointsProp.GetArrayElementAtIndex(i).objectReferenceValue as CheckPoint;
        if (cp != null)
          sorted.Add(cp);
      }

      sorted = sorted.OrderBy(c => c.Id).ToList();

      _checkPointsProp.ClearArray();
      for (int i = 0; i < sorted.Count; i++)
      {
        _checkPointsProp.InsertArrayElementAtIndex(i);
        _checkPointsProp.GetArrayElementAtIndex(i).objectReferenceValue = sorted[i];

        RenameCheckPointObject(sorted[i]);
      }

      serializedObject.ApplyModifiedProperties();
    }

    private void RenameCheckPointObject(CheckPoint cp)
    {
      if (cp != null && cp.gameObject.name != $"CheckPoint: {cp.Id}")
      {
        Undo.RecordObject(cp.gameObject, "Rename CheckPoint");
        cp.gameObject.name = $"CheckPoint: {cp.Id}";
        EditorUtility.SetDirty(cp.gameObject);
      }
    }
  }
}

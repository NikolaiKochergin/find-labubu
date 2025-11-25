using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Source.Scripts.Gameplay.Atlas.Behaviours;
using Source.Scripts.Gameplay.Atlas.StaticData;
using Source.Scripts.Utils.SmartDebug;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Source.Scripts.Gameplay.Atlas.Editor
{
  [CustomEditor(typeof(Labubu))]
  public class LabubuEditor : UnityEditor.Editor
  {
    private const string DATABASE_PATH = "Assets/Source/Configs/LabubuDatabase.asset";

    private Labubu _labubu;
    private LabubuDatabase _database;
    private string[] _allIdsWithEmpty;
    private int _selectedIndex = -1;

    private void OnEnable()
    {
      _labubu = (Labubu)target;

      _database = AssetDatabase.LoadAssetAtPath<LabubuDatabase>(DATABASE_PATH);

      if (_database == null)
      {
        Debug.LogError("[LabubuEditor]".Red() + $" LabubuDatabase not found at path: {DATABASE_PATH}");
        return;
      }

      List<string> allIds = _database.LabubuConfigs.Keys.ToList();
      allIds.Insert(0, "");
      _allIdsWithEmpty = allIds.ToArray();

      _selectedIndex = Mathf.Max(0, System.Array.IndexOf(_allIdsWithEmpty, _labubu.NameId));
    }

    public override void OnInspectorGUI()
    {
      if (_database == null)
      {
        EditorGUILayout.HelpBox($"LabubuDatabase not found at path: {DATABASE_PATH}", MessageType.Error);
        return;
      }

      serializedObject.Update();

      using (new EditorGUI.DisabledScope(true))
      {
        EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
      }

      SerializedProperty containerProp = serializedObject.FindProperty("_labubuContainer");
      Transform container = containerProp.objectReferenceValue as Transform;

      bool isContainerMissing = container == null;

      EditorGUILayout.PropertyField(containerProp);

      if (isContainerMissing)
      {
        EditorGUILayout.HelpBox("Please assign a Labubu Container to enable NameId selection.", MessageType.Warning);
      }
      else
      {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Name Id", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        _selectedIndex = EditorGUILayout.Popup(_selectedIndex, GetDisplayIds());
        if (EditorGUI.EndChangeCheck())
        {
          Undo.RecordObject(_labubu, "Change Labubu ID");

          SerializedProperty nameIdProp = serializedObject.FindProperty("<NameId>k__BackingField");
          string selectedId = _allIdsWithEmpty[_selectedIndex];
          nameIdProp.stringValue = selectedId;
          
          serializedObject.ApplyModifiedProperties();

          _labubu.gameObject.name = string.IsNullOrEmpty(selectedId)
            ? "Labubu"
            : $"Labubu: {selectedId}";

          EditorUtility.SetDirty(_labubu);

          if (string.IsNullOrEmpty(selectedId))
            ClearContainer(container);
          else
            SpawnModelForCurrentId();
        }

      }

      DrawPropertiesExcluding(serializedObject, "<NameId>k__BackingField", "m_Script", "_labubuContainer");

      serializedObject.ApplyModifiedProperties();
    }

    private string[] GetDisplayIds()
    {
      return _allIdsWithEmpty
        .Select(id => string.IsNullOrEmpty(id) ? "[None]" : id)
        .ToArray();
    }

    private void ClearContainer(Transform container)
    {
      if (container == null)
        return;
      
      serializedObject.FindProperty("_animator").objectReferenceValue = null;
      serializedObject.ApplyModifiedProperties();

      while (container.childCount > 0)
        DestroyImmediate(container.GetChild(0).gameObject);

      Debug.Log("[LabubuEditor]".Yellow() + " Cleared model from container (NameId set to empty)");
    }

    private void SpawnModelForCurrentId()
    {
      if (!_database.LabubuConfigs.TryGetValue(_labubu.NameId, out LabubuConfig config))
      {
        Debug.LogError("[LabubuEditor]".Red() + $" Config not found for NameId: {_labubu.NameId}");
        return;
      }

      AssetReferenceT<GameObject> reference = config.Reference;

      if (reference == null || string.IsNullOrEmpty(reference.AssetGUID))
      {
        Debug.LogError("[LabubuEditor]".Red() + $" Missing prefab reference for NameId: {_labubu.NameId}");
        return;
      }

      FieldInfo containerField = typeof(Labubu).GetField("_labubuContainer", BindingFlags.NonPublic | BindingFlags.Instance);
      Transform container = (Transform)containerField?.GetValue(_labubu);

      if (container == null)
      {
        Debug.LogError("[LabubuEditor]".Red() + " _labubuContainer is not assigned.");
        return;
      }

      while (container.childCount > 0)
        DestroyImmediate(container.GetChild(0).gameObject);

      string assetPath = AssetDatabase.GUIDToAssetPath(reference.AssetGUID);
      GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

      if (prefab == null)
      {
        Debug.LogError("[LabubuEditor]".Red() + $" Failed to load prefab from path: {assetPath}");
        return;
      }

      GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container);
      instance.transform.localPosition = Vector3.zero;
      instance.transform.localRotation = Quaternion.identity;
      instance.transform.localScale = Vector3.one;

      if (instance.TryGetComponent(out Animator animator))
      {
        serializedObject.FindProperty("_animator").objectReferenceValue = animator;
        serializedObject.ApplyModifiedProperties();
      }
      else
      {
        Debug.LogError("[LabubuEditor]".Red() + $"Animator for Labubu '{config.NameId}' not found.");
      }

      Debug.Log("[LabubuEditor]".Green() + $" Labubu '{config.NameId}' instantiated from {assetPath}");
    }
  }
}

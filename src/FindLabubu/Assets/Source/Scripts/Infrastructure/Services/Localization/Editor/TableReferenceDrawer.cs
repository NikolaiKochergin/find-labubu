#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace Source.Scripts.Infrastructure.Services.Localization.Editor
{
  [CustomPropertyDrawer(typeof(TableReference))]
  public class TableReferenceDrawer : PropertyDrawer
  {
    private static List<string> _tableNames;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
      if (_tableNames == null || _tableNames.Count == 0)
      {
        _tableNames = LocalizationEditorSettings.GetStringTableCollections()
          .Select(t => t.name)
          .OrderBy(name => name)
          .ToList();
      }

      SerializedProperty tableNameProp = property.FindPropertyRelative("m_TableCollectionName");

      if (tableNameProp == null)
      {
        EditorGUI.LabelField(position, label.text, "Invalid TableReference");
        return;
      }

      string currentValue = tableNameProp.stringValue;
      int selectedIndex = Mathf.Max(0, _tableNames.IndexOf(currentValue));

      EditorGUI.BeginProperty(position, label, property);
      int newIndex = EditorGUI.Popup(position, label.text, selectedIndex, _tableNames.ToArray());

      if (newIndex != selectedIndex)
      {
        tableNameProp.stringValue = _tableNames[newIndex];
      }

      EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
      return EditorGUIUtility.singleLineHeight;
    }
  }
}
#endif
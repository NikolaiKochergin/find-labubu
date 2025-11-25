using UnityEditor;
using UnityEngine;

namespace Source.Scripts.Common.Editor
{
  [CustomPropertyDrawer(typeof(ObservableValue<>))]
  public class ObservableValueDrawer : PropertyDrawer
  {
    private static GUIStyle _labelStyle;
    private static GUIStyle _boxStyle;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
      SerializedProperty valueProp = property.FindPropertyRelative("_value");
      if (valueProp == null)
      {
        EditorGUI.LabelField(position, label.text, "Unsupported type");
        return;
      }

      // Стили
      _labelStyle ??= new GUIStyle(EditorStyles.label)
      {
        normal = { textColor = new Color(1f, 0.65f, 0f) }
      };

      _boxStyle ??= new GUIStyle("helpBox")
      {
        padding = new RectOffset(6, 6, 4, 4)
      };

      // Фон
      // Rect boxRect = new Rect(position.x, position.y, position.width, position.height);
      // GUI.Box(boxRect, GUIContent.none, _boxStyle);

      // Тип значения
      string valueType = valueProp.propertyType switch
      {
        SerializedPropertyType.Float => "float",
        SerializedPropertyType.Integer => "int",
        SerializedPropertyType.Boolean => "bool",
        SerializedPropertyType.String => "string",
        SerializedPropertyType.Vector2 => "Vector2",
        SerializedPropertyType.Vector3 => "Vector3",
        _ => valueProp.type
      };

      // Подпись: Horizontal Velocity (float)
      string finalLabel = $"{label.text} ({valueType})";
      GUIContent styledLabel = new(finalLabel);

      // Внутренний прямоугольник
      Rect innerRect = new Rect(position.x + 6, position.y + 2, position.width - 12, position.height - 4);

      // Получаем область под лейбл
      Rect prefixRect = EditorGUI.PrefixLabel(innerRect, styledLabel, _labelStyle);

      // Рисуем поле значения справа от лейбла
      EditorGUI.PropertyField(prefixRect, valueProp, GUIContent.none, true);
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
      SerializedProperty valueProp = property.FindPropertyRelative("_value");
      float baseHeight = valueProp != null
        ? EditorGUI.GetPropertyHeight(valueProp, true)
        : base.GetPropertyHeight(property, label);
      return baseHeight + 4;
    }
  }
}
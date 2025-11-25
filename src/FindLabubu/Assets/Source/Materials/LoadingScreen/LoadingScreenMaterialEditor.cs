using UnityEditor;

public class LoadingScreenMaterialEditor : ShaderGUI
{
  public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] props)
  {
    MaterialProperty useOverlay = FindProperty("_UseOverlay", props);
    MaterialProperty overlayTex = FindProperty("_OverlayTex", props);
    MaterialProperty overlayParams = FindProperty("_OverlayParams", props);
    MaterialProperty overlayTint = FindProperty("_OverlayTint", props);
    MaterialProperty overlaySaturation = FindProperty("_OverlaySaturation", props);

    EditorGUI.BeginChangeCheck();

    foreach (MaterialProperty prop in props)
    {
      if (prop.name == "_MainTex" || prop.name == "_Color" || prop.name.StartsWith("_Overlay"))
        continue;

      materialEditor.ShaderProperty(prop, prop.displayName);
    }

    EditorGUILayout.Space(10);
    EditorGUILayout.LabelField("Overlay Settings", EditorStyles.boldLabel);

    if (useOverlay.floatValue > 0.5f)
    {
      materialEditor.ShaderProperty(overlayTex, overlayTex.displayName);
      materialEditor.ShaderProperty(overlayParams, overlayParams.displayName);
      materialEditor.ShaderProperty(overlayTint, overlayTint.displayName);
      materialEditor.ShaderProperty(overlaySaturation, overlaySaturation.displayName);
    }

    EditorGUI.EndChangeCheck();
  }
}
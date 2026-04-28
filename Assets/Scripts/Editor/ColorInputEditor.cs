using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ColorInput))]
public class ColorInputEditor : Editor
{
    private ColorInput ci;

    private void OnEnable()
    {
        ci = (ColorInput)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (ci.IsInitialized())
        {
            EditorGUILayout.Space(5);
            EditorGUILayout.BeginHorizontal();

            GUILayout.Label($"Black: {ci.GetCelectedColor("black")}");
            GUILayout.Label($"Red: {ci.GetCelectedColor("red")}");

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();

            GUILayout.Label($"Green: {ci.GetCelectedColor("green")}");
            GUILayout.Label($"Yellow: {ci.GetCelectedColor("yellow")}");

            EditorGUILayout.EndHorizontal();
        }
    }
}

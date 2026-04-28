using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ColorCharge))]
public class ColorChargeEditor : Editor
{
    private ColorCharge cc;
    private int addedRedValue;
    private int addedGreenValue;
    private int addedYellowValue;

    private void OnEnable()
    {
        cc = (ColorCharge)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        // -= Red Value =- 
        EditorGUILayout.Space(5);
        EditorGUILayout.BeginHorizontal();

        GUILayout.Label($"Current Red Value: {cc.GetCurrentRedCol()}");
        GUILayout.Label($"Max Red Value: {cc.GetMaxRedCol()}");

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.BeginHorizontal();

        addedRedValue = EditorGUILayout.IntField($"Enter value: ", addedRedValue);
        if (GUILayout.Button("SetValue"))
        {
            cc.StartCoroutine(cc.SetColorValue("red", addedRedValue));
        }
        EditorGUILayout.EndHorizontal();

        // -= Green Value =-
        EditorGUILayout.Space(5);
        EditorGUILayout.BeginHorizontal();

        GUILayout.Label($"Current Green Value: {cc.GetCurrentGreenCol()}");
        GUILayout.Label($"Max Green Value: {cc.GetMaxGreenCol()}");

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.BeginHorizontal();

        addedGreenValue = EditorGUILayout.IntField($"Enter value: ", addedGreenValue);
        if (GUILayout.Button("SetValue"))
        {
            cc.StartCoroutine(cc.SetColorValue("green", addedGreenValue));
        }
        EditorGUILayout.EndHorizontal();

        // -= Yellow Value =-
        EditorGUILayout.Space(5);
        EditorGUILayout.BeginHorizontal();

        GUILayout.Label($"Current Yellow Value: {cc.GetCurrentYellowCol()}");
        GUILayout.Label($"Max Yellow Value: {cc.GetMaxYellowCol()}");

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.BeginHorizontal();

        addedYellowValue = EditorGUILayout.IntField($"Enter value: ", addedYellowValue);
        if (GUILayout.Button("SetValue"))
        {
            cc.StartCoroutine(cc.SetColorValue("yellow", addedYellowValue));
        }
        EditorGUILayout.EndHorizontal();
    }
}

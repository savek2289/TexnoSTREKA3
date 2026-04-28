using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[CustomEditor(typeof(PlayerHp))]
public class PlayerHpEditor : Editor
{
    private PlayerHp hp;
    int addedValue = 0;

    private void OnEnable()
    {
        hp = (PlayerHp)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EditorGUILayout.Space(5);
        EditorGUILayout.BeginHorizontal();

        GUILayout.Label($"Current Hp: {hp.GetCurrentHp()}");
        GUILayout.Label($"Max Hp: {hp.GetMaxHp()}");

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.BeginHorizontal();

        addedValue = EditorGUILayout.IntField($"Enter value: ", addedValue);
        if (GUILayout.Button("SetHp"))
        {
            hp.StartCoroutine(hp.SetUIValue(addedValue));
        }
        EditorGUILayout.EndHorizontal();
    }
}

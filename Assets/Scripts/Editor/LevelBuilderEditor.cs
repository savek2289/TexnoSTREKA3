using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LevelBuilder))]
public class LevelBuilderEditor : Editor
{
    private SerializedProperty firstRoomProp;
    private SerializedProperty roomsToCreateProp;
    private SerializedProperty roomsProp;
    private SerializedProperty corridorProp;
    private SerializedProperty maxAttemptsProp;
    private SerializedProperty stopGenerationOnFailProp;
    private SerializedProperty enableDebugLogsProp;

    private LevelBuilder lb;

    private void OnEnable()
    {
        lb = (LevelBuilder)target;

        firstRoomProp = serializedObject.FindProperty("firstRoom");
        roomsToCreateProp = serializedObject.FindProperty("roomsToCreate");
        roomsProp = serializedObject.FindProperty("rooms");
        corridorProp = serializedObject.FindProperty("corridorPrefab");
        maxAttemptsProp = serializedObject.FindProperty("maxAttempts");
        stopGenerationOnFailProp = serializedObject.FindProperty("stopGenerationOnFail");
        enableDebugLogsProp = serializedObject.FindProperty("enableDebugLogs");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(firstRoomProp);
        EditorGUILayout.Space(5);
        EditorGUILayout.PropertyField(roomsToCreateProp);
        EditorGUILayout.PropertyField(roomsProp);
        EditorGUILayout.PropertyField(corridorProp);
        EditorGUILayout.PropertyField(maxAttemptsProp);

        serializedObject.ApplyModifiedProperties();

        EditorGUILayout.Space(10);

        // Кнопка Debug Logs
        EditorGUILayout.BeginHorizontal();
        bool debugEnabled = enableDebugLogsProp.boolValue;
        GUI.backgroundColor = debugEnabled ? Color.green : Color.gray;
        if (GUILayout.Button($"Debug Logs: {(debugEnabled ? "ON" : "OFF")}", GUILayout.Height(25)))
        {
            enableDebugLogsProp.boolValue = !debugEnabled;
            serializedObject.ApplyModifiedProperties();
            lb.SetDebugLogsEnabled(enableDebugLogsProp.boolValue);
        }
        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndHorizontal();

        // Кнопка Stop On Fail
        EditorGUILayout.BeginHorizontal();
        bool stopOnFail = stopGenerationOnFailProp.boolValue;
        GUI.backgroundColor = stopOnFail ? Color.red : Color.gray;
        if (GUILayout.Button($"Stop On Fail: {(stopOnFail ? "ON" : "OFF")}", GUILayout.Height(25)))
        {
            stopGenerationOnFailProp.boolValue = !stopOnFail;
            serializedObject.ApplyModifiedProperties();
        }
        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(5);

        // Кнопка регенерации
        bool canRegenerate = Application.isPlaying && lb.IsInitialized();
        GUI.enabled = canRegenerate;
        if (GUILayout.Button("ReGenerate Level", GUILayout.Height(30)))
        {
            lb.RegenerateLevel(true);
        }
        GUI.enabled = true;
        if (!canRegenerate)
        {
            EditorGUILayout.HelpBox("Regenerate available only in Play Mode after initialization.", MessageType.Info);
        }
    }
}
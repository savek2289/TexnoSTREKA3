using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
    [SerializeField] private GameObject firstRoom;

    [Space(5)]

    [SerializeField] private int roomsToCreate;
    [SerializeField] private List<GameObject> rooms;
    [SerializeField] private GameObject corridorPrefab;
    [SerializeField] private int maxAttempts = 100;
    [SerializeField] private bool stopGenerationOnFail = true;
    [SerializeField] private bool enableDebugLogs = true;

    private readonly List<GameObject> createdCorridors = new();
    private readonly List<GameObject> createdRooms = new();

    private GameObject previousRoom;
    private bool initialized;

    private const int maxClassicGenerationAttemps = 40;

    private void Start()
    {
        RegenerateLevel(false);
    }

    public void SetDebugLogsEnabled(bool enabled)
    {
        enableDebugLogs = enabled;
        #if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
        #endif
    }

    public void RegenerateLevel(bool needToClean)
    {
        if (needToClean) ClearLevel();

        GenerateLevel();
    }

    private void ClearLevel()
    {
        foreach (var zone in createdRooms)
        {
            if (zone != null) Destroy(zone);
        }

        foreach (var corridor in createdCorridors)
        {
            if (corridor != null) Destroy(corridor);
        }

        createdRooms.Clear();
    }

    private void GenerateLevel()
    {
        int currentGenerationAttempt = 0;

        for (int i = 0; i < roomsToCreate; i++)
        {
            bool success = GenerateRoom(i);

            if (!success)
            {
                if (stopGenerationOnFail)
                {
                    if (enableDebugLogs) Debug.LogWarning($"Can't place room {i + 1}, stop generation");
                    initialized = true;
                    break;
                }
                else
                {
                    currentGenerationAttempt++;

                    if (enableDebugLogs) Debug.LogWarning($"Can't place room {i + 1}, trying next...");
                    if (currentGenerationAttempt >= maxClassicGenerationAttemps) break;
                    continue;
                }
            }
        }

        if (enableDebugLogs) Debug.Log($"Total rooms created: {createdRooms.Count}");

        initialized = true;
    }

    private bool GenerateRoom(int index)
    {
        for (int i = 0; i <= maxAttempts; i++)
        {
            if (createdRooms.Count != 0)
                previousRoom = createdRooms[Random.Range(0, createdRooms.Count)];
            else
                previousRoom = firstRoom;

            GameObject corridor = Instantiate(corridorPrefab, previousRoom.transform);
            corridor.TryGetComponent(out Corridor corridorScript);

            if (corridorScript == null)
                continue;

            corridor.transform.position = previousRoom.transform.position + new Vector3(0.0015f, 0, 0);
            corridor.transform.localRotation = Quaternion.Euler(0, 0, corridorScript.GetRandomAngle());
            createdCorridors.Add(corridor);

            Transform exitPoint = corridorScript.GetExitPoint();

            //GameObject newRoom = Instantiate(rooms[Random.Range()])
            return true;
        }

        return false;
    }

    public bool IsInitialized() => initialized;
}

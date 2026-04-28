using System.Collections.Generic;
using UnityEngine;

public class Corridor : MonoBehaviour
{
    [SerializeField] private Transform enterPoint;
    [SerializeField] private Transform exitPoint;

    private List<int> freeRotationAngle = new();
    private bool initialized = false;

    private void Start()
    {
        if(!initialized)
            for (int i = 0; i < 4; i++)
                freeRotationAngle.Add(i * 90);
        initialized = true;
    }

    public int GetRandomAngle()
    {
        if (!initialized)
            for (int i = 0; i < 4; i++)
                freeRotationAngle.Add(i * 90);
        initialized = true;

        int rot = freeRotationAngle[Random.Range(0, freeRotationAngle.Count)];
        freeRotationAngle.Remove(rot);
        return rot;
    }

    public Transform GetEnterPoint() => enterPoint;

    public Transform GetExitPoint() => exitPoint;
}

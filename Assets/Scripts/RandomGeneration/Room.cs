using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    [SerializeField] private List<Transform> enterPoints;

    public List<Transform> GetEnterPoints() => enterPoints;

    public Transform GetRandomEnterPoint()
    {
        if (enterPoints != null && enterPoints.Count > 0)
            return enterPoints[Random.Range(0, enterPoints.Count)];

        return null;
    }

    public void RemoveEnterPoint(Transform point)
    {
        if (enterPoints.Contains(point))
        {
            enterPoints.Remove(point);
            Destroy(point.gameObject);
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waypoints : MonoBehaviour
{
    public static Waypoints instance;


    public List<Transform> waypoints;

    public int currentPointIndex = 0;

    private void Awake()
    {
        instance = this;
    }
    public Transform GetNextPoint()
    {
        currentPointIndex = (currentPointIndex + 1) % waypoints.Count;
        return waypoints[currentPointIndex];
    }

    public Transform FindNearestPoint(Vector3 targetPos)
    {
        float maxDistance = Mathf.Infinity;
        Transform foundWaypoint = null;
        foreach(var pos in waypoints)
        {
            float distance = Vector3.Distance(targetPos, pos.position);
            if (Mathf.Abs(distance) < maxDistance)
            {
                maxDistance = distance;
                foundWaypoint = pos;
            }
        }
        currentPointIndex = waypoints.IndexOf(foundWaypoint);
        return foundWaypoint;
    }
}

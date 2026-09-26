using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Хранит список вейпоинтов пути для врагов.
/// В Editor скрипте точки создаются автоматически.
/// Можно двигать точки в сцене прямо во время работы.
/// </summary>
public class PathManager : MonoBehaviour
{
    public static PathManager Instance { get; private set; }

    [Header("Path Points")]
    public List<Transform> waypoints = new List<Transform>();

    [Header("Gizmos")]
    public Color pathColor     = new Color(1f, 0.5f, 0f, 0.8f);
    public float waypointSize  = 0.3f;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Count == 0) return;

        Gizmos.color = pathColor;
        for (int i = 0; i < waypoints.Count - 1; i++)
        {
            if (waypoints[i] == null || waypoints[i + 1] == null) continue;
            Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            Gizmos.DrawSphere(waypoints[i].position, waypointSize);
        }
        if (waypoints[waypoints.Count - 1] != null)
            Gizmos.DrawSphere(waypoints[waypoints.Count - 1].position, waypointSize);
    }
}

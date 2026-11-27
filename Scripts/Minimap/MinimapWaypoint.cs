using UnityEngine;

public class MinimapWaypoint : MonoBehaviour
{
    [Header("Waypoint Display")]
    public Color waypointColor = Color.yellow;
    public float waypointSize = 0.5f;

    private void OnDrawGizmos()
    {
        // Draw waypoints in editor
        Gizmos.color = waypointColor;
        Gizmos.DrawWireCube(transform.position, Vector3.one * waypointSize);
    }
}
using UnityEngine;

public class WaypointPath : MonoBehaviour
{
    [Header("Path Points (In Order)")]
    public Transform[] waypoints;

    // Draws the path in the Scene view for reference
    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
        }
    }
}

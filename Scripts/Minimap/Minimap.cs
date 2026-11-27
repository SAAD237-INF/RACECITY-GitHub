using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Minimap : MonoBehaviour
{
    [Header("Minimap Settings")]
    public Camera minimapCamera;
    public Transform playerCar;
    public Transform playerCar1;
    public Transform playerCar2;
    public float mapHeight = 100f;
    public Vector2 mapSize = new Vector2(200f, 200f);
    public bool showMinimap = true;

    [Header("Minimap Display")]
    public RenderTexture minimapTexture;
    public RawImage minimapDisplay;

    [Header("Route Line Settings")]
    public Waypoint routeStartPoint;     // First waypoint of waypointOrigin
    public Waypoint routeStartPoint1;    // First waypoint of waypointOrigin 1
    public Color routeColor = Color.green;
    public Color routeColor1 = Color.red;
    public float lineWidth = 3f;

    private LineRenderer _lineRenderer1;
    private LineRenderer _lineRenderer2;

    private void Start()
    {
        if (minimapCamera == null)
            minimapCamera = GetComponent<Camera>();

        if (playerCar == null)
            playerCar = GameObject.FindGameObjectWithTag("Player").transform;

        SetupMinimapCamera();
        SetupRouteLines();
    }

    private void SetupMinimapCamera()
    {
        // FIX: Must be orthographic for proper top-down minimap
        minimapCamera.orthographic = true;
        minimapCamera.orthographicSize = mapHeight / 2f;
        minimapCamera.clearFlags = CameraClearFlags.SolidColor;
        minimapCamera.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 1f);
        minimapCamera.cullingMask = ~0; // Render everything

        // FIX: Always create a fresh render texture
        minimapTexture = new RenderTexture(512, 512, 16);
        minimapCamera.targetTexture = minimapTexture;

        if (minimapDisplay != null)
            minimapDisplay.texture = minimapTexture;
    }

    private void SetupRouteLines()
    {
        // Draw route 1 — green
        if (routeStartPoint != null)
        {
            GameObject lineObj1 = new GameObject("RouteLine1");
            lineObj1.transform.SetParent(transform);
            _lineRenderer1 = lineObj1.AddComponent<LineRenderer>();
            ConfigureLineRenderer(_lineRenderer1, routeColor);
            DrawRoute(_lineRenderer1, routeStartPoint);
        }

        // Draw route 2 — red
        if (routeStartPoint1 != null)
        {
            GameObject lineObj2 = new GameObject("RouteLine2");
            lineObj2.transform.SetParent(transform);
            _lineRenderer2 = lineObj2.AddComponent<LineRenderer>();
            ConfigureLineRenderer(_lineRenderer2, routeColor1);
            DrawRoute(_lineRenderer2, routeStartPoint1);
        }
    }

    private void ConfigureLineRenderer(LineRenderer lr, Color color)
    {
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = color;
        lr.endColor = color;
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.useWorldSpace = true;
        lr.sortingOrder = 10;
    }

    private void DrawRoute(LineRenderer lr, Waypoint startWaypoint)
    {
        List<Vector3> positions = new List<Vector3>();
        Waypoint current = startWaypoint;
        int maxWaypoints = 500;
        int count = 0;

        while (current != null && count < maxWaypoints)
        {
            // Place line slightly above ground so minimap camera sees it
            Vector3 pos = current.transform.position;
            pos.y = mapHeight - 5f;
            positions.Add(pos);

            if (current.nextWaypoint == null || current.nextWaypoint == startWaypoint)
            {
                if (current.nextWaypoint == startWaypoint)
                    positions.Add(positions[0]);
                break;
            }

            current = current.nextWaypoint;
            count++;
        }

        lr.positionCount = positions.Count;
        lr.SetPositions(positions.ToArray());
    }

    private void LateUpdate()
    {
        if (minimapCamera != null && playerCar != null && showMinimap)
        {
            // Follow player car from above
            Vector3 camPos = playerCar.position;
            camPos.y = mapHeight;
            minimapCamera.transform.position = camPos;

            // Always look straight down
            minimapCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
    }

    public void ToggleMinimap()
    {
        showMinimap = !showMinimap;
        if (minimapDisplay != null)
            minimapDisplay.enabled = showMinimap;
    }
}
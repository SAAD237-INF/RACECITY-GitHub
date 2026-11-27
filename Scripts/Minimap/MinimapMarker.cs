using UnityEngine;
using UnityEngine.UI;

public class MinimapMarker : MonoBehaviour
{
    [Header("Marker Settings")]
    public RectTransform markerUI;  // UI element showing on minimap
    public Transform targetObject;  // Object to track
    public Color markerColor = Color.red;
    public float mapScale = 1f;  // Scale relative to minimap

    [Header("Minimap Reference")]
    public RectTransform minimapRect;
    public Camera minimapCamera;

    private void Update()
    {
        if (targetObject == null || minimapCamera == null || markerUI == null) return;

        // Convert world position to minimap position
        Vector3 targetPos = targetObject.position;
        Vector3 camPos = minimapCamera.transform.position;

        // Calculate relative position
        Vector3 relativePos = targetPos - camPos;

        // Convert to minimap coordinates
        float mapX = (relativePos.x / 100f) * (minimapRect.rect.width / 2f);
        float mapY = (relativePos.z / 100f) * (minimapRect.rect.height / 2f);

        // Update marker position
        markerUI.anchoredPosition = new Vector2(mapX, mapY);
    }
}
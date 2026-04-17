using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 8f, -8f);
    [SerializeField] private float smoothSpeed = 5f;
    
    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minZoom = 5f;
    [SerializeField] private float maxZoom = 20f;
    [SerializeField] private float currentZoom = 8f;
    
    private Vector3 normalizedOffset;
    private float initialOffsetMagnitude;
    
    private void Start()
    {
        // Store the normalized offset and its initial magnitude
        initialOffsetMagnitude = offset.magnitude;
        normalizedOffset = offset.normalized;
        // Set initial zoom
        currentZoom = offset.magnitude;
    }
    
    private void LateUpdate()
    {
        if (target == null)
            return;
        
        // Handle zoom with mouse scroll wheel
        HandleZoom();
        
        // Calculate the desired position based on target and offset
        Vector3 scaledOffset = normalizedOffset * currentZoom;
        transform.position = target.position + scaledOffset;
    }
    
    private void HandleZoom()
    {
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        
        if (scrollInput != 0)
        {
            // Adjust zoom level based on scroll input
            currentZoom -= scrollInput * zoomSpeed;
            
            // Clamp zoom to min/max values
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        }
    }
} 
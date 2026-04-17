using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody rb;
    
    [Header("Detection Zone")]
    [SerializeField] private Vector3 detectionSize = new Vector3(10f, 2f, 10f);
    [SerializeField] private bool showDebugZone = true;
    [SerializeField] private Color debugZoneColor = new Color(0.2f, 0.8f, 0.2f, 0.3f);
    
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    
    [Header("Hit Effect")]
    [SerializeField] private Material defaultMaterial;
    [SerializeField] private Material hitMaterial;
    [SerializeField] private float hitEffectDuration = 0.2f;
    [SerializeField] private Renderer enemyRenderer;
    
    private bool playerDetected = false;
    private bool recovering = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckForPlayerInDetectionZone();
        
        if (playerDetected)
        {
            LookAtPlayer();
        }
    }

    private void CheckForPlayerInDetectionZone()
    {
        // Check if player is within the detection zone
        Collider[] colliders = Physics.OverlapBox(transform.position, detectionSize / 2, transform.rotation, LayerMask.GetMask("Player"));
        
        playerDetected = colliders.Length > 0;
        
        // Optional: Debug visualization in game view
        if (playerDetected && showDebugZone && playerTransform != null)
        {
            Debug.DrawLine(transform.position, playerTransform.position, Color.red);
        }
    }
    
    private void LookAtPlayer()
    {
        if (playerTransform != null)
        {
            // Get direction to player (ignore Y axis for flat rotation)
            Vector3 direction = playerTransform.position - transform.position;
            direction.y = 0;
            
            // Only rotate if we have a valid direction
            if (direction != Vector3.zero)
            {
                transform.forward = direction.normalized;
            }
        }
    }

    public void TakeDamage(Vector3 knockback)
    {
        animator.SetTrigger("dayagiYedi");
        rb.AddForce(knockback, ForceMode.Impulse);
        
        // Apply hit effect
        StartCoroutine(ShowHitEffect());
    }
    
    private IEnumerator ShowHitEffect()
    {
        // Apply hit material
        if (enemyRenderer != null && hitMaterial != null)
        {
            enemyRenderer.material = hitMaterial;
            
            // Wait for effect duration
            yield return new WaitForSeconds(hitEffectDuration);
            
            // Restore default material
            enemyRenderer.material = defaultMaterial;
        }
    }
    
    // Visualize detection zone in editor
    private void OnDrawGizmos()
    {
        if (showDebugZone)
        {
            // Store the original matrix
            Matrix4x4 originalMatrix = Gizmos.matrix;
            Color originalColor = Gizmos.color;
            
            // Set the gizmo matrix to match the transform's rotation
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
            
            // Draw the detection zone
            Gizmos.color = debugZoneColor;
            Gizmos.DrawCube(Vector3.zero, detectionSize);
            
            // Draw wireframe for better visibility
            Gizmos.color = new Color(debugZoneColor.r, debugZoneColor.g, debugZoneColor.b, 1f);
            Gizmos.DrawWireCube(Vector3.zero, detectionSize);
            
            // Restore the original matrix and color
            Gizmos.matrix = originalMatrix;
            Gizmos.color = originalColor;
        }
    }
}

using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    [Header("Light Attack Settings")]
    [SerializeField] private float lightAttackDuration; // Set this to match your punch animation length
    [SerializeField] private float lightAttackSphereRadius = 0.7f;
    [SerializeField] private Vector3 lightAttackSphereOffset = new Vector3(0, 0, 0.8f); // Forward offset
    [SerializeField] private float lightAttackKnockbackForce = 10f;
    [SerializeField] private float lightAttackKnockbackUpwardForce = 2f; // Optional upward component
    [SerializeField] private bool showDebugSphere = true;
    [SerializeField] private int lightAttackDamage = 10;

    [Header("Big Punch Settings")]
    [SerializeField] private float bigPunchDuration; // Set this to match your big punch animation length
    [SerializeField] private float bigPunchSphereRadius = 1.5f;
    [SerializeField] private Vector3 bigPunchSphereOffset = new Vector3(0, 0, 1.5f); // Forward offset
    [SerializeField] private float bigPunchKnockbackForce = 10f;
    [SerializeField] private float bigPunchKnockbackUpwardForce = 2f; // Optional upward component
    [SerializeField] private int bigPunchDamage = 20;


    [Header("Hurricane Kick Settings")]
    [SerializeField] private int hurricaneKickDamage = 5;
    [SerializeField] private float hurricaneSphereRadius = 1.0f;
    [SerializeField] private Vector3 hurricaneSphereOffset = new Vector3(0, 0, 1.0f);


    [Header("Charged Kick Settings")]
    [SerializeField] private int chargedKickDamage = 30;
    [SerializeField] private float chargedKickDuration = 2f;
    [SerializeField] private float chargedKickSphereRadius = 1.5f;
    [SerializeField] private Vector3 chargedKickSphereOffset = new Vector3(0, 1.5f, 1.5f);
    [SerializeField] private float chargedKickKnockbackForce = 10f;
    [SerializeField] private float chargedKickKnockbackUpwardForce = 2f; 



    [Header("References")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameObject lightAttackEffectPrefab; // Reference to the effect prefab
    [SerializeField] private GameObject enemyHitEffectPrefab; // Reference to the hit effect prefab
    
    private Animator animator;
    private bool isAttacking = false;
    private Rigidbody rb;

    [SerializeField] private int debugSphereType = 0;
    
    public bool IsAttacking { get { return isAttacking; } }
    
    private void Start()
    {
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
    }
    
    private void Update()
    {
        if (playerController.IsRolling())
        {
            return;
        }   
        // Check for left mouse button press for light attack
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            StartCoroutine(PerformLightAttack());
        }
        
        // Check for E key press for big punch
        if (Input.GetKeyDown(KeyCode.E) && !isAttacking)
        {
            StartCoroutine(PerformBigPunch());
        }
        
        // Check for F key hold/release for hurricane kick
        if (Input.GetKeyDown(KeyCode.F))
        {
            // When F is pressed, set hurrKick to true
            animator.SetBool("hurrKick", true);
            playerController.setMoveSpeed(3);
            // Face the mouse cursor direction
            FaceMouseCursor();
        }
        
        if (Input.GetKeyUp(KeyCode.F))
        {
            playerController.setMoveSpeed(5);
            // When F is released, set hurrKick to false
            animator.SetBool("hurrKick", false);
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            isAttacking = true;
            rb.linearVelocity = Vector3.zero;
            animator.SetBool("chargingKick", true);
        }

        if (Input.GetKeyUp(KeyCode.G))
        {
            StartCoroutine(PerformChargedKick());
        }
    }
    
    private IEnumerator PerformLightAttack()
    {
        audioManager.PlaySFX(audioManager.lightAttack);
        isAttacking = true;
        
        // Stop the character's movement
        rb.linearVelocity = Vector3.zero;
        
        // Face the mouse cursor direction
        FaceMouseCursor();
        
        // Trigger punch animation
        animator.SetTrigger("punch");
        
        // Wait for animation to complete (adjust time based on your animation length)
        yield return new WaitForSeconds(lightAttackDuration);
        
        isAttacking = false;
    }
    
    private IEnumerator PerformBigPunch()
    {
        audioManager.PlaySFX(audioManager.bigPunch); // You might want to create a specific big punch sound
        isAttacking = true;
        
        // Stop the character's movement
        rb.linearVelocity = Vector3.zero;
        
        // Face the mouse cursor direction
        FaceMouseCursor();
        
        // Trigger big punch animation
        animator.SetTrigger("bigPunch");
        
        // Wait for animation to complete
        yield return new WaitForSeconds(bigPunchDuration);
        
        isAttacking = false;
    }

    private IEnumerator PerformChargedKick()
    {
        animator.SetBool("chargingKick", false);
        yield return new WaitForSeconds(chargedKickDuration);
        isAttacking = false;
    }
    

    private void LightHitCheck()
    {
        CheckForEnemyHit(lightAttackSphereRadius, lightAttackSphereOffset, lightAttackKnockbackForce, lightAttackKnockbackUpwardForce, lightAttackDamage);
    }

    private void BigPunchHitCheck()
    {
        CheckForEnemyHit(bigPunchSphereRadius, bigPunchSphereOffset, bigPunchKnockbackForce, bigPunchKnockbackUpwardForce, bigPunchDamage);
    }

    private void HurricaneKickHitCheck()
    {
        audioManager.PlaySFX(audioManager.hurricaneKick);
        CheckForEnemyHit(hurricaneSphereRadius, hurricaneSphereOffset, lightAttackKnockbackForce, lightAttackKnockbackUpwardForce, hurricaneKickDamage);
    }

    private void ChargedKickHitCheck()
    {
        CheckForEnemyHit(chargedKickSphereRadius, chargedKickSphereOffset, chargedKickKnockbackForce, chargedKickKnockbackUpwardForce, chargedKickDamage);
    }

    public void CheckForEnemyHit(float sphereRadius, Vector3 sphereOffset, float knockbackForce, float knockbackUpwardForce, int damage)
    {
        // Calculate the world position of the attack sphere
        Vector3 spherePosition = transform.position + transform.TransformDirection(sphereOffset);
        
        // Check for collisions with enemies
        Collider[] hitColliders = Physics.OverlapSphere(spherePosition, sphereRadius, enemyLayer);
        
        foreach (var enemyCollider in hitColliders)
        {
            if (damage > 15)
            {
                audioManager.PlaySFX(audioManager.bigHit);
            }
            else
            {
                audioManager.PlaySFX(audioManager.enemyHit);
            }
            
            // Calculate direction from player to enemy
            Vector3 knockbackDirection = (enemyCollider.transform.position - transform.position).normalized;
            
            // Add slight upward force for more satisfying knockback
            knockbackDirection.y = knockbackUpwardForce;

            // Calculate the hit position - closest point on the enemy collider to our attack sphere
            Vector3 hitPosition = enemyCollider.ClosestPoint(spherePosition);
            
            // Play hit effect at the collision point
            if (enemyHitEffectPrefab != null)
            {
                // Create the hit effect facing away from the player (impact direction)
                Quaternion hitRotation = Quaternion.LookRotation(knockbackDirection);
                GameObject hitEffect = Instantiate(enemyHitEffectPrefab, hitPosition, hitRotation);
                
                // Auto-destroy the hit effect
                ParticleSystem hitParticleSystem = hitEffect.GetComponent<ParticleSystem>();
                if (hitParticleSystem != null)
                {
                    Destroy(hitEffect, hitParticleSystem.main.duration + hitParticleSystem.main.startLifetime.constantMax);
                }
                else
                {
                    Destroy(hitEffect, 2f);
                }
            }

            Enemy enemy = enemyCollider.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(knockbackDirection * knockbackForce);
            }
        }
    }
    
    private void FaceMouseCursor()
    {
        // Cast a ray from the camera to the mouse position
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit))
        {
            // Get direction to the hit point (ignore Y axis for flat rotation)
            Vector3 direction = hit.point - transform.position;
            direction.y = 0;
            
            // Only rotate if we have a valid direction
            if (direction != Vector3.zero)
            {
                transform.forward = direction.normalized;
            }
        }
    }
    
    // Visualize attack sphere in editor
    private void OnDrawGizmos()
    {
        if (showDebugSphere){
            switch (debugSphereType){
                case 0:
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireSphere(transform.position + transform.TransformDirection(bigPunchSphereOffset), bigPunchSphereRadius);
                    break;
                case 1:
                    Gizmos.color = Color.blue;
                    Gizmos.DrawWireSphere(transform.position + transform.TransformDirection(lightAttackSphereOffset), lightAttackSphereRadius);
                    break;
                case 2:
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawWireSphere(transform.position + transform.TransformDirection(hurricaneSphereOffset), hurricaneSphereRadius);
                    break;
                case 3:
                    Gizmos.color = Color.green;
                    Gizmos.DrawWireSphere(transform.position + transform.TransformDirection(chargedKickSphereOffset), chargedKickSphereRadius);
                    break;
            }
        }
    }
} 
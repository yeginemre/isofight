using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float stoppingDistance;
    
    [Header("Roll Settings")]
    [SerializeField] private float rollSpeed = 12f;

    [Header("References")]
    [SerializeField] private PlayerCombat playerCombat;
    
    private Rigidbody rb;
    private Animator animator;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private bool isRolling = false;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        targetPosition = transform.position;
    }
    
    private void Update()
    {
        // Only process input if not rolling or attacking
        if (!isRolling && !playerCombat.IsAttacking)
        {
            if (Input.GetMouseButton(1))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                
                if (Physics.Raycast(ray, out hit))
                {
                    targetPosition = hit.point;
                    isMoving = true;
                }
            }
            if (isMoving)
            {
                MoveTowardsTarget();
            }
        }

        // Handle roll input - only if not already rolling or attacking
        if (Input.GetKeyDown(KeyCode.Space) && !isRolling)
        {
            StartCoroutine(Roll());
        }
        animator.SetFloat("velocity", rb.linearVelocity.magnitude);
    }
    
    private IEnumerator Roll()
    {
        isRolling = true;
        Vector3 rollDirection;
        

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit))
        {
            rollDirection = (hit.point - transform.position).normalized;
            rollDirection.y = 0; // Keep on ground plane
        }
        else
        {
            // If no hit, use forward direction
            rollDirection = transform.forward;
        }
        
        
        // Face the roll direction
        if (rollDirection != Vector3.zero)
        {
            transform.forward = rollDirection;
        }
        
        // Set animator bool to trigger roll animation
        animator.SetTrigger("roll");

        // Apply roll speed in the direction we're facing
        rb.linearVelocity = transform.forward * rollSpeed;
        
        yield return new WaitForSeconds(0.63f);

        
        // Animation is complete, end roll
        rb.linearVelocity = Vector3.zero;
        isRolling = false;
        
        // Update target position to current position
        targetPosition = transform.position;
    }
    
    private void MoveTowardsTarget()
    {
        // Calculate direction to the target
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0; // Keep movement on the horizontal plane
        
        float distanceToTarget = direction.magnitude;
        
        // Check if we've reached the target (or close enough)
        if (distanceToTarget <= stoppingDistance)
        {
            // Stop moving
            rb.linearVelocity = Vector3.zero;
            isMoving = false;
            return;
        }
        
        // Normalize direction and move
        direction.Normalize();
        
        // Move towards the target
        rb.linearVelocity = direction * moveSpeed;
        
        // Face the direction of movement
        if (direction != Vector3.zero)
        {
            transform.forward = direction;
        }
    }

    public bool IsRolling()
    {
        return isRolling;
    }
    public void setMoveSpeed(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;
    }
} 
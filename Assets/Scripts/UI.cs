using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UIController : MonoBehaviour
{
    [Header("Number Randomizer Parameters")]
    [SerializeField] private float randomizeDuration = 1.5f;
    [SerializeField] private float numberChangeSpeed = 0.05f;
    [SerializeField] private int targetNumber = 1;
    [SerializeField] private int minRandomValue = 0;
    [SerializeField] private int maxRandomValue = 100;
    [SerializeField] private TMP_Text numberText;
    
    [Header("Additional Text")]
    [SerializeField] private TMP_Text secondaryText;
    
    [Header("Scale Effect")]
    [SerializeField] private float maxScale = 1.5f;
    [SerializeField] private float scaleTransitionDuration = 0.3f;

    [SerializeField] private AudioManager audioManager;
    
    private bool isRandomizing = false;
    private Vector3 originalScale;
    
    private void Start()
    {
        audioManager.PlayMusic(audioManager.arif);
        // Initialize text if not set in inspector
        if (numberText == null)
        {
            numberText = GetComponentInChildren<TMP_Text>();
            if (numberText == null)
            {
                Debug.LogError("No TMP_Text component found! Please assign one in the inspector.");
            }
        }
        
        // Store original scale
        originalScale = numberText.transform.localScale;
        
        // Initialize with empty string
        numberText.text = "";
        
        // Setup secondary text - hide initially
        if (secondaryText != null)
        {
            secondaryText.gameObject.SetActive(false);
        }
    }
    
    private void Update()
    {
        // Start randomizing when Tab is pressed
        if (Input.GetKeyDown(KeyCode.Tab) && !isRandomizing)
        {
            audioManager.PlaySFX(audioManager.numberChange);
            StartCoroutine(RandomizeNumber());
        }
        
        // Reset when Backspace is pressed
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            ResetTexts();
            
            // Stop the current music before playing it again
            audioManager.StopMusic();
            audioManager.PlayMusic(audioManager.arif);
        }
    }
    
    public void SetTargetNumber(int newTarget)
    {
        targetNumber = newTarget;
    }
    
    private IEnumerator RandomizeNumber()
    {
        isRandomizing = true;
        
        // Set scale to normal at the start
        numberText.transform.localScale = originalScale;
        
        // Show secondary text immediately when space is pressed
        if (secondaryText != null)
        {
            secondaryText.gameObject.SetActive(true);
        }
        
        // Phase 1: Rapid random number changes
        float elapsedTime = 0f;
        float nextChangeTime = 0f;
        
        while (elapsedTime < randomizeDuration)
        {
            elapsedTime += Time.deltaTime;
            
            // Change the number at the specified rate
            if (Time.time >= nextChangeTime)
            {
                // Generate a random number
                int randomNumber = Random.Range(minRandomValue, maxRandomValue + 1);
                numberText.text = randomNumber.ToString();
                
                // Calculate when to show the next number
                // Speed up as we approach the end for a nice effect
                float progress = elapsedTime / randomizeDuration;
                float currentChangeSpeed = numberChangeSpeed * (1f + progress);
                nextChangeTime = Time.time + currentChangeSpeed;
            }
            
            yield return null;
        }
        
        // Phase 2: Show the target number
        numberText.text = targetNumber.ToString();
        
        // Phase 3: Scale up when reaching the target number
        float scaleTime = 0f;
        while (scaleTime < scaleTransitionDuration)
        {
            scaleTime += Time.deltaTime;
            float t = scaleTime / scaleTransitionDuration;
            float smoothT = Mathf.SmoothStep(0, 1, t);
            
            // Scale up
            numberText.transform.localScale = Vector3.Lerp(originalScale, originalScale * maxScale, smoothT);
            
            yield return null;
        }
        
        // Hold at max scale briefly
        yield return new WaitForSeconds(0.2f);
        
        // Phase 4: Scale back to normal
        scaleTime = 0f;
        while (scaleTime < scaleTransitionDuration)
        {
            scaleTime += Time.deltaTime;
            float t = scaleTime / scaleTransitionDuration;
            float smoothT = Mathf.SmoothStep(0, 1, t);
            
            // Scale down to original
            numberText.transform.localScale = Vector3.Lerp(originalScale * maxScale, originalScale, smoothT);
            
            yield return null;
        }
        
        // Ensure we're exactly at the original scale
        numberText.transform.localScale = originalScale;
        
        isRandomizing = false;
    }
    
    // Public method to trigger the effect from other scripts
    public void TriggerRandomEffect(int finalNumber)
    {
        if (!isRandomizing)
        {
            targetNumber = finalNumber;
            StartCoroutine(RandomizeNumber());
        }
    }
    
    // Public method to reset both texts
    public void ResetTexts()
    {
        numberText.text = "";
        if (secondaryText != null)
        {
            secondaryText.gameObject.SetActive(false);
        }
        isRandomizing = false;
    }
}

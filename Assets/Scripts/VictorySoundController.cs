using UnityEngine;

public class VictorySoundController : MonoBehaviour
{
    [Header("Settings")]
    public float maxDistance = 2f; // Stop sound when camera is this far
    public float checkInterval = 0.5f; // How often to check distance
    
    private Camera arCamera;
    private float checkTimer = 0f;
    private bool wasInRange = false;
    
    void Start()
    {
        // Find AR Camera
        arCamera = Camera.main;
        if (arCamera == null)
        {
            Debug.LogError("No main camera found!");
            enabled = false;
        }
    }
    
    void Update()
    {
        // Only check periodically for performance
        checkTimer += Time.deltaTime;
        if (checkTimer >= checkInterval)
        {
            checkTimer = 0f;
            
            // Check distance from camera to this Pokemon
            float distance = Vector3.Distance(arCamera.transform.position, transform.position);
            bool isInRange = distance <= maxDistance;
            
            // If we were in range but now we're out of range, stop victory sound
            if (wasInRange && !isInRange)
            {
                StopVictorySound();
            }
            
            wasInRange = isInRange;
        }
    }
    
    private void StopVictorySound()
    {
        if (GlobalAudioManager.Instance != null)
        {
            GlobalAudioManager.Instance.StopVictorySound();
            Debug.Log($"🎵 Stopped victory sound - camera moved away from {gameObject.name}");
        }
    }
    
    // Optional: Visualize detection range in Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, maxDistance);
    }
}

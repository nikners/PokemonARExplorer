using UnityEngine;

public class GlobalAudioManager : MonoBehaviour
{
    public static GlobalAudioManager Instance;
    
    // Public fields
    public AudioClip attackSound;
    public AudioClip shuffleSound;
    public AudioClip damageSound;
    public AudioClip victorySound;
    
    public float volume = 0.7f;
    
    private AudioSource audioSource;
    private Coroutine victorySoundCoroutine;
    private bool isVictorySoundPlaying = false;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }
    }
    
    // Regular sounds (instant)
    public void PlayAttack()
    {
        PlayOneShot(attackSound, volume);
    }
    
    public void PlayShuffle()
    {
        PlayOneShot(shuffleSound, volume * 0.5f); // Shuffle is quieter
    }
    
    public void PlayDamage()
    {
        PlayOneShot(damageSound, volume * 0.8f);
    }
    
    // NEW: Special victory sound that can be stopped
    public void PlayVictory()
    {
        // Stop any existing victory sound
        StopVictorySound();
        
        // Play victory sound as one-shot
        PlayOneShot(victorySound, volume);
        
        // Optional: Or play it as a looping sound that can be stopped
        // StartVictoryLoop();
    }
    
    // NEW: Stop victory sound
    public void StopVictorySound()
    {
        if (victorySoundCoroutine != null)
        {
            StopCoroutine(victorySoundCoroutine);
            victorySoundCoroutine = null;
        }
        
        if (isVictorySoundPlaying && audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            isVictorySoundPlaying = false;
        }
    }
    
    // NEW: Alternative - play victory as a loop that can be stopped
    private void StartVictoryLoop()
    {
        if (victorySound != null && audioSource != null)
        {
            audioSource.clip = victorySound;
            audioSource.loop = true;
            audioSource.volume = volume;
            audioSource.Play();
            isVictorySoundPlaying = true;
            
            // Auto-stop after 5 seconds (safety)
            victorySoundCoroutine = StartCoroutine(StopVictoryAfterDelay(5f));
        }
    }
    
    private System.Collections.IEnumerator StopVictoryAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        StopVictorySound();
    }
    
    // Helper method
    private void PlayOneShot(AudioClip clip, float vol)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip, vol);
            Debug.Log($"Playing: {clip.name}");
        }
    }
}

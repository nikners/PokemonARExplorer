using UnityEngine;
using System.Collections;

public class TurnAttackAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    public float shuffleSpeed = 1.5f;
    public float shuffleDistance = 0.2f;
    public float attackShakeAmount = 0.3f;
    public float attackShakeDuration = 0.3f;
    public float anticipationDuration = 0.5f;
    public float attackLungeAmount = 0.3f;
    
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Coroutine currentAnimation;
    
    void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }
    
    public void StartTurnAnticipation()
    {
        // Play global shuffle sound
        if (GlobalAudioManager.Instance != null)
        {
            GlobalAudioManager.Instance.PlayShuffle(); // OR PlayShuffleSound() depending on your GlobalAudioManager
        }
        
        // Stop any existing animation
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }
        
        currentAnimation = StartCoroutine(TurnAnticipationAnimation());
    }
    
    public void PerformAttackAnimation()
    {
        // Play global attack sound
        if (GlobalAudioManager.Instance != null)
        {
            GlobalAudioManager.Instance.PlayAttack(); // OR PlayAttackSound() depending on your GlobalAudioManager
        }
        
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }
        
        currentAnimation = StartCoroutine(AttackAnimation());
    }
    
    public void PlayVictoryAnimation()
    {
        // Play global victory sound
        if (GlobalAudioManager.Instance != null)
        {
            GlobalAudioManager.Instance.PlayVictory(); // OR PlayVictorySound() depending on your GlobalAudioManager
        }
        
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }
        
        currentAnimation = StartCoroutine(VictoryAnimation());
    }
    
    public void PlayDamageAnimation()
    {
        // Play global damage sound
        if (GlobalAudioManager.Instance != null)
        {
            GlobalAudioManager.Instance.PlayDamage(); // OR PlayDamageSound() depending on your GlobalAudioManager
        }
        
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }
        
        currentAnimation = StartCoroutine(DamageReactionAnimation());
    }
    
    public void StopAllAnimations()
    {
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
            currentAnimation = null;
        }
        
        // Return to original position
        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;
    }
    
    // Animation coroutines remain exactly the same...
    private IEnumerator TurnAnticipationAnimation()
    {
        float timer = 0f;
        
        while (timer < anticipationDuration)
        {
            timer += Time.deltaTime;
            
            // Rapid side-to-side shuffle with multiple frequencies
            float fastShuffle = Mathf.Sin(timer * shuffleSpeed * 15f) * shuffleDistance * 0.8f;
            float mediumShuffle = Mathf.Sin(timer * shuffleSpeed * 8f) * shuffleDistance * 0.4f;
            float slowShuffle = Mathf.Sin(timer * shuffleSpeed * 3f) * shuffleDistance * 0.2f;
            
            float totalShuffleX = fastShuffle + mediumShuffle + slowShuffle;
            
            // Vertical bounce
            float bounce = Mathf.Abs(Mathf.Sin(timer * shuffleSpeed * 10f)) * 0.05f;
            
            // Rotation wobble
            float rotationX = Mathf.Sin(timer * shuffleSpeed * 7f) * 2f;
            float rotationY = Mathf.Sin(timer * shuffleSpeed * 5f) * 5f;
            float rotationZ = Mathf.Sin(timer * shuffleSpeed * 3f) * 1f;
            
            // Apply transformations
            transform.localPosition = originalPosition + 
                                     new Vector3(totalShuffleX, bounce, 0);
            
            transform.localRotation = originalRotation * 
                                     Quaternion.Euler(rotationX, rotationY, rotationZ);
            
            yield return null;
        }
        
        // Snap back to original position
        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;
        
        currentAnimation = null;
    }
    
    private IEnumerator AttackAnimation()
    {
        // Step 1: Quick wind-up (pull back slightly)
        float windupDuration = 0.1f;
        Vector3 windupPosition = originalPosition + new Vector3(0, 0, attackLungeAmount * 0.3f);
        
        float timer = 0f;
        while (timer < windupDuration)
        {
            timer += Time.deltaTime;
            float t = timer / windupDuration;
            transform.localPosition = Vector3.Lerp(originalPosition, windupPosition, t);
            yield return null;
        }
        
        // Step 2: Fast lunge forward
        float lungeDuration = 0.15f;
        Vector3 lungePosition = originalPosition + new Vector3(0, 0, -attackLungeAmount);
        
        timer = 0f;
        while (timer < lungeDuration)
        {
            timer += Time.deltaTime;
            float t = timer / lungeDuration;
            transform.localPosition = Vector3.Lerp(windupPosition, lungePosition, t);
            
            // Add rotation during lunge
            float rotation = Mathf.Sin(t * Mathf.PI) * 10f;
            transform.localRotation = originalRotation * Quaternion.Euler(0, rotation, 0);
            yield return null;
        }
        
        // Step 3: Attack impact shake
        Vector3 shakeStartPos = transform.localPosition;
        timer = 0f;
        
        while (timer < attackShakeDuration)
        {
            timer += Time.deltaTime;
            
            // Intense, rapid shaking
            float shakeX = Random.Range(-attackShakeAmount, attackShakeAmount);
            float shakeY = Random.Range(-attackShakeAmount * 0.5f, attackShakeAmount * 0.5f);
            float shakeZ = Random.Range(-attackShakeAmount * 0.2f, attackShakeAmount * 0.2f);
            
            // Add some rotation shake
            float rotShakeX = Random.Range(-5f, 5f);
            float rotShakeY = Random.Range(-10f, 10f);
            
            transform.localPosition = shakeStartPos + new Vector3(shakeX, shakeY, shakeZ);
            transform.localRotation = originalRotation * Quaternion.Euler(rotShakeX, rotShakeY, 0);
            
            yield return null;
        }
        
        // Step 4: Return to position
        timer = 0f;
        float returnDuration = 0.2f;
        Vector3 returnStartPos = transform.localPosition;
        
        while (timer < returnDuration)
        {
            timer += Time.deltaTime;
            float t = timer / returnDuration;
            
            // Smooth return with easing
            float easedT = 1 - Mathf.Pow(1 - t, 3); // Cubic ease out
            
            transform.localPosition = Vector3.Lerp(returnStartPos, originalPosition, easedT);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, originalRotation, easedT);
            
            yield return null;
        }
        
        // Ensure exact position
        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;
        
        currentAnimation = null;
    }
    
    private IEnumerator VictoryAnimation()
    {
        float duration = 4f;
        float timer = 0f;
        
        while (timer < duration)
        {
            timer += Time.deltaTime;
            
            // Big victory jumps with excitement
            float jumpSpeed = 3f;
            float jumpHeight = 0.4f;
            
            // Parabolic jump
            float jumpPhase = (timer * jumpSpeed) % 1;
            float height = 4 * jumpHeight * jumpPhase * (1 - jumpPhase);
            
            // Excited rotation
            float rotation = Mathf.Sin(timer * jumpSpeed * 3f) * 30f;
            
            // Side-to-side wiggle
            float wiggle = Mathf.Sin(timer * jumpSpeed * 8f) * 0.1f;
            
            transform.localPosition = originalPosition + 
                                     new Vector3(wiggle, height, 0);
            
            transform.localRotation = originalRotation * 
                                     Quaternion.Euler(0, rotation, Mathf.Sin(timer * 10f) * 5f);
            
            yield return null;
        }
        
        // Return to original
        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;
        
        currentAnimation = null;
    }
    
    private IEnumerator DamageReactionAnimation()
    {
        float duration = 0.5f;
        float timer = 0f;
        
        // Store original material color if available
        Renderer renderer = GetComponent<Renderer>();
        Color originalColor = Color.white;
        if (renderer != null)
        {
            originalColor = renderer.material.color;
            renderer.material.color = Color.red; // Flash red on damage
        }
        
        // Violent shake reaction
        while (timer < duration)
        {
            timer += Time.deltaTime;
            
            // Intense, random shaking
            float shakeX = Random.Range(-0.4f, 0.4f);
            float shakeY = Random.Range(-0.2f, 0.2f);
            float shakeZ = Random.Range(-0.1f, 0.1f);
            
            // Rotation shake
            float rotShakeX = Random.Range(-15f, 15f);
            float rotShakeY = Random.Range(-20f, 20f);
            
            transform.localPosition = originalPosition + 
                                     new Vector3(shakeX, shakeY, shakeZ);
            
            transform.localRotation = originalRotation * 
                                     Quaternion.Euler(rotShakeX, rotShakeY, 0);
            
            // Flash effect - alternate between red and original
            if (renderer != null)
            {
                float flashSpeed = 20f;
                float flash = Mathf.Sin(timer * flashSpeed);
                if (flash > 0)
                {
                    renderer.material.color = Color.red;
                }
                else
                {
                    renderer.material.color = originalColor;
                }
            }
            
            yield return null;
        }
        
        // Restore original state
        if (renderer != null)
        {
            renderer.material.color = originalColor;
        }
        
        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;
        
        currentAnimation = null;
    }
    
    // Quick method for simple shuffle
    public void QuickShuffle(float duration = 0.3f)
    {
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }
        
        currentAnimation = StartCoroutine(QuickShuffleAnimation(duration));
    }
    
    private IEnumerator QuickShuffleAnimation(float duration)
    {
        float timer = 0f;
        
        while (timer < duration)
        {
            timer += Time.deltaTime;
            
            // Fast, simple side-to-side
            float t = timer / duration;
            float shuffle = Mathf.Sin(t * 20f) * shuffleDistance;
            
            transform.localPosition = originalPosition + new Vector3(shuffle, 0, 0);
            
            yield return null;
        }
        
        transform.localPosition = originalPosition;
        currentAnimation = null;
    }
}

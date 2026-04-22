using UnityEngine;
using System.Collections;

public class PokemonAnimator : MonoBehaviour
{
    [Header("Knockback Settings")]
    public float knockbackDistance = 0.5f;
    public float knockbackDuration = 0.3f;
    public float returnDuration = 0.2f;
    
    [Header("Knockback Axis")]
    [Tooltip("Which axis to use for knockback movement")]
    public KnockbackAxis knockbackAxis = KnockbackAxis.NegativeZ;
    
    [Header("Random Variation")]
    [Tooltip("Adds random variation to knockback direction")]
    public float randomVariation = 0.1f;
    
    public enum KnockbackAxis
    {
        NegativeZ,      // Backwards (default Pokemon style)
        PositiveZ,      // Forwards
        NegativeX,      // Left
        PositiveX,      // Right
        NegativeY,      // Downwards (for ground slams)
        PositiveY       // Upwards (for launches)
    }
    
    private Vector3 originalPosition;
    private Coroutine knockbackCoroutine;
    private bool isKnockingBack = false;
    
    void Start()
    {
        // Store the original position
        originalPosition = transform.localPosition;
    }
    
    public void ApplyKnockback()
    {
        if (isKnockingBack) return;
        
        if (knockbackCoroutine != null)
            StopCoroutine(knockbackCoroutine);
            
        knockbackCoroutine = StartCoroutine(KnockbackRoutine());
    }
    
    public void ApplyKnockback(float customDistance, float customKnockbackTime, float customReturnTime)
    {
        if (isKnockingBack) return;
        
        knockbackDistance = customDistance;
        knockbackDuration = customKnockbackTime;
        returnDuration = customReturnTime;
        
        ApplyKnockback();
    }
    
    private Vector3 GetKnockbackDirection()
    {
        Vector3 direction = Vector3.zero;
        
        switch (knockbackAxis)
        {
            case KnockbackAxis.NegativeZ:
                direction = -transform.forward; // Backwards
                break;
            case KnockbackAxis.PositiveZ:
                direction = transform.forward; // Forwards
                break;
            case KnockbackAxis.NegativeX:
                direction = -transform.right; // Left
                break;
            case KnockbackAxis.PositiveX:
                direction = transform.right; // Right
                break;
            case KnockbackAxis.NegativeY:
                direction = -transform.up; // Down
                break;
            case KnockbackAxis.PositiveY:
                direction = transform.up; // Up
                break;
        }
        
        // Add some random variation for more natural look
        if (randomVariation > 0)
        {
            direction += new Vector3(
                Random.Range(-randomVariation, randomVariation),
                Random.Range(-randomVariation, randomVariation),
                Random.Range(-randomVariation, randomVariation)
            );
            direction.Normalize();
        }
        
        return direction;
    }
    
    private IEnumerator KnockbackRoutine()
    {
        isKnockingBack = true;
        
        // Get knockback direction based on selected axis
        Vector3 knockbackDirection = GetKnockbackDirection();
        Vector3 targetPosition = originalPosition + (knockbackDirection * knockbackDistance);
        
        // KNOCKBACK PHASE
        float elapsed = 0f;
        while (elapsed < knockbackDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / knockbackDuration;
            t = 1f - Mathf.Pow(1f - t, 3); // Ease out for more dramatic effect
            transform.localPosition = Vector3.Lerp(originalPosition, targetPosition, t);
            yield return null;
        }
        
        // RETURN PHASE
        elapsed = 0f;
        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / returnDuration;
            t = Mathf.SmoothStep(0f, 1f, t);
            transform.localPosition = Vector3.Lerp(targetPosition, originalPosition, t);
            yield return null;
        }
        
        // Ensure we're back exactly
        transform.localPosition = originalPosition;
        isKnockingBack = false;
    }
    
    // Alternative: Apply knockback with custom axis
    public void ApplyKnockbackWithAxis(KnockbackAxis axis, float customDistance)
    {
        if (isKnockingBack) return;
        
        knockbackAxis = axis;
        knockbackDistance = customDistance;
        
        ApplyKnockback();
    }
    
    // Alternative: Apply knockback with world-space direction
    public void ApplyKnockbackWithDirection(Vector3 worldDirection, float customDistance)
    {
        if (isKnockingBack) return;
        
        if (knockbackCoroutine != null)
            StopCoroutine(knockbackCoroutine);
            
        knockbackCoroutine = StartCoroutine(KnockbackRoutineWithDirection(worldDirection, customDistance));
    }
    
    private IEnumerator KnockbackRoutineWithDirection(Vector3 worldDirection, float customDistance)
    {
        isKnockingBack = true;
        
        Vector3 targetPosition = originalPosition + (worldDirection * customDistance);
        
        // KNOCKBACK PHASE
        float elapsed = 0f;
        while (elapsed < knockbackDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / knockbackDuration;
            t = 1f - Mathf.Pow(1f - t, 3);
            transform.localPosition = Vector3.Lerp(originalPosition, targetPosition, t);
            yield return null;
        }
        
        // RETURN PHASE
        elapsed = 0f;
        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / returnDuration;
            t = Mathf.SmoothStep(0f, 1f, t);
            transform.localPosition = Vector3.Lerp(targetPosition, originalPosition, t);
            yield return null;
        }
        
        transform.localPosition = originalPosition;
        isKnockingBack = false;
    }
    
    // Quick shake effect for variety
    public void ApplyHitShake()
    {
        if (isKnockingBack) return;
        StartCoroutine(HitShakeRoutine());
    }
    
    private IEnumerator HitShakeRoutine()
    {
        isKnockingBack = true;
        Vector3 startPos = transform.localPosition;
        
        // Small random shake
        for (int i = 0; i < 3; i++)
        {
            Vector3 shakeOffset = new Vector3(
                Random.Range(-0.1f, 0.1f),
                Random.Range(-0.05f, 0.05f),
                Random.Range(-0.05f, 0.05f)
            );
            
            transform.localPosition = startPos + shakeOffset;
            yield return new WaitForSeconds(0.05f);
        }
        
        transform.localPosition = startPos;
        isKnockingBack = false;
    }
    
    void OnDestroy()
    {
        if (knockbackCoroutine != null)
            StopCoroutine(knockbackCoroutine);
    }
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FloatingHPBar : MonoBehaviour
{
    [Header("HP Bar References")]
    public TMP_Text hpText; // Should be HPText in your hierarchy
    public Image hpFill;    // Should be HPFill in your hierarchy
    public Image hpBackground; // Should be HPBackground in your hierarchy
    
    [Header("Pokemon Data")]
    public PokemonData pokemonData;
    
    [Header("HP Bar Settings")]
    public int maxHP = 100;
    public int currentHP = 100;
    public float fillSmoothSpeed = 5f;
    
    [Header("Size Settings")]
    public Vector2 barSize = new Vector2(300, 85); // Increased height to 85
    public float textPadding = 15f; // Space between text and edge of bar
    public bool autoFitText = true; // Automatically adjust text to fit
    
    [Header("Color Settings")]
    [Tooltip("Color when HP is high (>60%)")]
    public Color highHPColor = new Color(0.2f, 0.8f, 0.2f); // Green
    [Tooltip("Color when HP is medium (30-60%)")]
    public Color mediumHPColor = new Color(1f, 0.8f, 0.2f); // Yellow/Orange
    [Tooltip("Color when HP is low (<30%)")]
    public Color lowHPColor = new Color(0.8f, 0.2f, 0.2f); // Red
    
    [Header("Text Settings")]
    public Color textColor = Color.white;
    public int maxTextSize = 22;
    public int minTextSize = 14;
    public bool useTwoLines = true; // Pokemon name on top, HP on bottom
    
    [Header("Animation Settings")]
    public bool useSmoothFill = true;
    public bool flashOnDamage = true;
    public bool pulseOnHeal = true;
    public float flashDuration = 0.1f;
    
    [Header("Background Settings")]
    public Color backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.5f); // More transparent
    public float backgroundPadding = 2f; // Add this for less border
    
    private RectTransform rectTransform;
    private RectTransform backgroundRT;
    private RectTransform fillRT;
    private RectTransform textRT;
    private float targetFillAmount = 1f;
    private Coroutine flashCoroutine;
    private Shadow textShadow;
    
    void Start()
    {
        Debug.Log($"🎯 Initializing HP Bar for: {gameObject.name}");
        
        // Get references
        rectTransform = GetComponent<RectTransform>();
        
        // Find children if not assigned
        FindChildReferences();
        
        // Get RectTransforms
        if (hpBackground != null) backgroundRT = hpBackground.GetComponent<RectTransform>();
        if (hpFill != null) fillRT = hpFill.GetComponent<RectTransform>();
        if (hpText != null) textRT = hpText.GetComponent<RectTransform>();
        
        // Setup size and visuals
        SetupSize();
        SetupVisuals();
        
        // Initialize
        InitializeHPBar();
        
        Debug.Log($"✅ HP Bar ready for {pokemonData?.pokemonName ?? "Unknown"}");
    }
    
    void LateUpdate()
    {
        // Auto-fit text if enabled
        if (autoFitText && hpText != null)
        {
            AutoFitText();
        }
    }
    
    private void FindChildReferences()
    {
        if (hpText == null)
        {
            Transform textTransform = transform.Find("HPText");
            if (textTransform != null) hpText = textTransform.GetComponent<TMP_Text>();
        }
        
        if (hpFill == null)
        {
            Transform fillTransform = transform.Find("HPFill");
            if (fillTransform != null) hpFill = fillTransform.GetComponent<Image>();
        }
        
        if (hpBackground == null)
        {
            Transform bgTransform = transform.Find("HPBackground");
            if (bgTransform != null) hpBackground = bgTransform.GetComponent<Image>();
        }
    }
    
    private void SetupSize()
    {
        // Set main bar size
        if (rectTransform != null)
        {
            rectTransform.sizeDelta = barSize;
        }
        
        // Set background to fill entire bar
        if (backgroundRT != null)
        {
            backgroundRT.anchorMin = Vector2.zero;
            backgroundRT.anchorMax = Vector2.one;
            backgroundRT.offsetMin = new Vector2(backgroundPadding, backgroundPadding);
            backgroundRT.offsetMax = new Vector2(-backgroundPadding, -backgroundPadding);
        }
        
        // Set fill to fit inside with MORE space for text
        if (fillRT != null)
        {
            fillRT.anchorMin = new Vector2(0, 0.15f); // Less fill height for more text space
            fillRT.anchorMax = new Vector2(1, 0.85f);
            fillRT.offsetMin = new Vector2(backgroundPadding + 2, backgroundPadding + 2);
            fillRT.offsetMax = new Vector2(-backgroundPadding - 2, -backgroundPadding - 2);
        }
        
        // Set text to fit inside with MORE padding
        if (textRT != null)
        {
            textRT.anchorMin = Vector2.zero;
            textRT.anchorMax = Vector2.one;
            textRT.offsetMin = new Vector2(textPadding + 5, textPadding + 5); // More padding
            textRT.offsetMax = new Vector2(-textPadding - 5, -textPadding - 5);
        }
    }
    
    private void SetupVisuals()
    {
        // Setup background
        if (hpBackground != null)
        {
            hpBackground.color = backgroundColor;
            hpBackground.transform.SetAsFirstSibling();
        }
        
        // Setup fill
        if (hpFill != null)
        {
            hpFill.type = Image.Type.Filled;
            hpFill.fillMethod = Image.FillMethod.Horizontal;
            hpFill.fillAmount = 1f;
            hpFill.color = highHPColor;
        }
        
        // Setup text
        if (hpText != null)
        {
            hpText.color = textColor;
            hpText.fontSize = maxTextSize;
            hpText.alignment = TextAlignmentOptions.Center;
            hpText.enableAutoSizing = true;
            hpText.fontSizeMin = minTextSize;
            hpText.fontSizeMax = maxTextSize;
            
            // Word wrapping
            hpText.enableWordWrapping = true;
            hpText.overflowMode = TextOverflowModes.Truncate;
            
            // Vertical alignment for multi-line text
            if (useTwoLines)
            {
                hpText.verticalAlignment = VerticalAlignmentOptions.Middle;
            }
            
            // Add text shadow for better readability
            textShadow = hpText.GetComponent<Shadow>();
            if (textShadow == null)
            {
                textShadow = hpText.gameObject.AddComponent<Shadow>();
                textShadow.effectColor = new Color(0, 0, 0, 0.5f);
                textShadow.effectDistance = new Vector2(1, -1);
            }
        }
    }
    
    private void AutoFitText()
    {
        if (hpText == null || textRT == null) return;
        
        // Force text mesh to update
        hpText.ForceMeshUpdate();
        
        // Get the bounds of the text
        Bounds textBounds = hpText.textBounds;
        float textWidth = textBounds.size.x;
        float textHeight = textBounds.size.y;
        
        // Get the container bounds (with padding)
        float containerWidth = textRT.rect.width - (textPadding * 2);
        float containerHeight = textRT.rect.height - (textPadding * 2);
        
        // Check if text is too wide
        if (textWidth > containerWidth || textHeight > containerHeight)
        {
            // Reduce font size incrementally
            if (hpText.fontSize > minTextSize)
            {
                hpText.fontSize--;
                hpText.ForceMeshUpdate();
            }
        }
        else if (hpText.fontSize < maxTextSize)
        {
            // Text fits, try to increase font size
            // FIXED: Explicit cast to avoid float-to-int error
            int newSize = (int)Mathf.Min((float)hpText.fontSize + 1, (float)maxTextSize);
            
            hpText.fontSize = newSize;
            hpText.ForceMeshUpdate();
            
            // Check if new size still fits
            Bounds newBounds = hpText.textBounds;
            if (newBounds.size.x > containerWidth || newBounds.size.y > containerHeight)
            {
                // Too big, revert
                hpText.fontSize--;
                hpText.ForceMeshUpdate();
            }
        }
    }

    
    void Update()
    {
        // Smooth fill animation
        if (useSmoothFill && hpFill != null)
        {
            float currentFill = hpFill.fillAmount;
            float newFill = Mathf.Lerp(currentFill, targetFillAmount, Time.deltaTime * fillSmoothSpeed);
            hpFill.fillAmount = newFill;
            
            // Update color based on current fill
            UpdateFillColor(newFill);
        }
    }
    
    public void InitializeHPBar()
    {
        if (pokemonData != null)
        {
            maxHP = pokemonData.baseHP;
            currentHP = maxHP;
            targetFillAmount = 1f;
            
            // Update visuals
            UpdateHPBarInstant();
            
            // Make sure it's visible
            gameObject.SetActive(true);
            
            Debug.Log($"📊 HP Bar initialized: {pokemonData.pokemonName} - {currentHP}/{maxHP}");
        }
    }
    
    public void UpdateHP(int newHP)
    {
        int oldHP = currentHP;
        currentHP = Mathf.Clamp(newHP, 0, maxHP);
        targetFillAmount = (float)currentHP / maxHP;
        
        // Update text immediately
        UpdateHPText();
        
        // If not using smooth fill, update instantly
        if (!useSmoothFill && hpFill != null)
        {
            hpFill.fillAmount = targetFillAmount;
            UpdateFillColor(targetFillAmount);
        }
        
        // Trigger effects
        if (oldHP > currentHP)
        {
            OnDamageTaken(oldHP - currentHP);
        }
        else if (oldHP < currentHP)
        {
            OnHealed(currentHP - oldHP);
        }
    }
    
    private void UpdateHPBarInstant()
    {
        targetFillAmount = (float)currentHP / maxHP;
        
        if (hpFill != null)
        {
            hpFill.fillAmount = targetFillAmount;
            UpdateFillColor(targetFillAmount);
        }
        
        UpdateHPText();
    }
    
    private void UpdateFillColor(float fillAmount)
    {
        if (hpFill == null) return;
        
        if (fillAmount > 0.6f)
            hpFill.color = Color.Lerp(mediumHPColor, highHPColor, (fillAmount - 0.6f) / 0.4f);
        else if (fillAmount > 0.3f)
            hpFill.color = Color.Lerp(lowHPColor, mediumHPColor, (fillAmount - 0.3f) / 0.3f);
        else
            hpFill.color = lowHPColor;
    }
    
    private void UpdateHPText()
    {
        if (hpText != null && pokemonData != null)
        {
            // Use single line - more reliable
            hpText.text = $"{pokemonData.pokemonName} {currentHP}/{maxHP}";
            Debug.Log($"HP Text: {hpText.text}");
        }
    }
    
    private void OnDamageTaken(int damage)
    {
        Debug.Log($"💥 {pokemonData.pokemonName} took {damage} damage! HP: {currentHP}/{maxHP}");
        
        // Flash effect
        if (flashOnDamage && hpFill != null)
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);
            
            flashCoroutine = StartCoroutine(FlashDamage());
        }
    }
    
    private void OnHealed(int healAmount)
    {
        Debug.Log($"❤️ {pokemonData.pokemonName} healed {healAmount}! HP: {currentHP}/{maxHP}");
        
        // Pulse effect
        if (pulseOnHeal)
        {
            StartCoroutine(PulseHeal());
        }
    }
    
    private IEnumerator FlashDamage()
    {
        if (hpFill == null) yield break;
        
        Color originalColor = hpFill.color;
        hpFill.color = Color.white;
        
        yield return new WaitForSeconds(flashDuration);
        
        hpFill.color = originalColor;
        flashCoroutine = null;
    }
    
    private IEnumerator PulseHeal()
    {
        Vector3 originalScale = transform.localScale;
        float pulseTime = 0.2f;
        
        // Scale up
        float timer = 0f;
        while (timer < pulseTime)
        {
            timer += Time.deltaTime;
            float t = timer / pulseTime;
            transform.localScale = Vector3.Lerp(originalScale, originalScale * 1.05f, t);
            yield return null;
        }
        
        // Scale down
        timer = 0f;
        while (timer < pulseTime)
        {
            timer += Time.deltaTime;
            float t = timer / pulseTime;
            transform.localScale = Vector3.Lerp(originalScale * 1.05f, originalScale, t);
            yield return null;
        }
        
        transform.localScale = originalScale;
    }
    
    // Public methods for external calls
    public void TakeDamage(int damage)
    {
        UpdateHP(currentHP - damage);
    }
    
    public void Heal(int healAmount)
    {
        UpdateHP(currentHP + healAmount);
    }
    
    public void ShowHPBar()
    {
        gameObject.SetActive(true);
        
        // Fade in animation
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        StartCoroutine(FadeIn(canvasGroup));
    }
    
    private IEnumerator FadeIn(CanvasGroup canvasGroup)
    {
        float fadeTime = 0.3f;
        float timer = 0f;
        
        canvasGroup.alpha = 0;
        
        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0, 1, timer / fadeTime);
            yield return null;
        }
        
        canvasGroup.alpha = 1;
    }
    
    public void HideHPBar()
    {
        gameObject.SetActive(false);
    }
    
    public void SetBarSize(Vector2 newSize)
    {
        barSize = newSize;
        SetupSize();
    }
    
    public void SetTextPadding(float padding)
    {
        textPadding = padding;
        SetupSize();
    }
    
    public void DebugHPBar()
    {
        Debug.Log($"=== HP BAR DEBUG ===");
        Debug.Log($"Name: {gameObject.name}");
        Debug.Log($"Active: {gameObject.activeSelf}");
        Debug.Log($"Pokemon: {pokemonData?.pokemonName ?? "None"}");
        Debug.Log($"HP: {currentHP}/{maxHP}");
        Debug.Log($"Fill: {hpFill?.fillAmount ?? 0}");
        Debug.Log($"Text: {hpText?.text ?? "None"}");
        if (hpText != null)
        {
            hpText.ForceMeshUpdate();
            Debug.Log($"Text Size: {hpText.fontSize}");
            Debug.Log($"Text Bounds: {hpText.textBounds.size}");
        }
        if (textRT != null)
        {
            Debug.Log($"Text Container Size: {textRT.rect.size}");
        }
    }
}
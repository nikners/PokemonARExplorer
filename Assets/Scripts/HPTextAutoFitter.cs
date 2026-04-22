using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class HPTextAutoFitter : MonoBehaviour
{
    [Header("Auto-Fit Settings")]
    public float padding = 10f;
    public int maxFontSize = 22;
    public int minFontSize = 14;
    
    private TMP_Text textComponent;
    private RectTransform rectTransform;
    
    void Start()
    {
        textComponent = GetComponent<TMP_Text>();
        rectTransform = GetComponent<RectTransform>();
        
        if (textComponent != null)
        {
            textComponent.enableAutoSizing = true;
            textComponent.fontSizeMin = minFontSize;
            textComponent.fontSizeMax = maxFontSize;
            FitText();
        }
    }
    
    void Update()
    {
        // Simple auto-fit - TextMeshPro will handle it automatically
        if (textComponent != null && textComponent.enableAutoSizing)
        {
            // TextMeshPro's auto-sizing should handle it
            // We just need to make sure it updates
            textComponent.ForceMeshUpdate();
        }
    }
    
    public void FitText()
    {
        if (textComponent == null || rectTransform == null) return;
        
        // Let TextMeshPro's built-in auto-sizing do the work
        textComponent.ForceMeshUpdate();
    }
    
    public void OnTextChanged()
    {
        FitText();
    }
}
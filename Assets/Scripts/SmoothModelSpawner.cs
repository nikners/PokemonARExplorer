using UnityEngine;
using System.Collections;

public class SmoothModelSpawner : MonoBehaviour
{
    [Header("Scale Settings")]
    public float scaleDuration = 1f;
    public Vector3 targetScale = new Vector3(1f, 1f, 1f);
    
    void Start()
    {
        // Set target scale based on Pokemon name
        string objectName = gameObject.name.ToUpper();
        
        if (objectName.Contains("SCYTHER"))
        {
            targetScale = new Vector3(0.1f, 0.1f, 0.1f);
            scaleDuration = 0.7f;
        }
        else if (objectName.Contains("SNORLAX"))
        {
            targetScale = new Vector3(0.4f, 0.4f, 0.4f);
            scaleDuration = 1f;
        }
        else if (objectName.Contains("MEWTWO"))
        {
            targetScale = new Vector3(0.18f, 0.18f, 0.18f); // Adjust this scale as needed
            scaleDuration = 0.8f;
        }
        
        // Start with tiny scale
        transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        
        // Start the smooth scaling
        StartCoroutine(SmoothScale());
    }
    
    IEnumerator SmoothScale()
    {
        float timer = 0f;
        Vector3 startScale = transform.localScale;
        
        while (timer < scaleDuration)
        {
            timer += Time.deltaTime;
            float t = timer / scaleDuration;
            
            // Smooth scaling
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            
            yield return null;
        }
        
        // Ensure exact target scale
        transform.localScale = targetScale;
        
        Debug.Log($"✅ {gameObject.name} scaled to {targetScale}");
    }
}
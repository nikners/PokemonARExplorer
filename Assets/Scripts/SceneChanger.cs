using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [Header("Scene Names")]
    public string targetSceneName = "ARScene"; // Default to ARScene
    
    [Header("Transition Settings")]
    public float fadeDuration = 0.5f;
    public bool useFadeEffect = true;
    
    // Reference to UI fade panel (optional)
    public CanvasGroup fadePanel;
    
    public void ChangeToTargetScene()
    {
        Debug.Log($"🔄 Changing scene to: {targetSceneName}");
        
        if (useFadeEffect && fadePanel != null)
        {
            StartCoroutine(FadeAndLoadScene());
        }
        else
        {
            // Direct scene change
            SceneManager.LoadScene(targetSceneName);
        }
    }
    
    private System.Collections.IEnumerator FadeAndLoadScene()
    {
        // Fade out
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            fadePanel.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }
        fadePanel.alpha = 1f;
        
        // Load scene
        SceneManager.LoadScene(targetSceneName);
    }
    
    public void ChangeToScene(string sceneName)
    {
        targetSceneName = sceneName;
        ChangeToTargetScene();
    }
    
    // For testing in the editor
    public void DebugSceneChange()
    {
        Debug.Log($"Scene changer ready. Target scene: {targetSceneName}");
        Debug.Log($"Current scene: {SceneManager.GetActiveScene().name}");
    }
}
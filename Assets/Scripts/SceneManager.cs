using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [Header("Scene Names")]
    public string arSceneName = "ARScene";
    public string battleSceneName = "ARScene2"; // Your current scene
    
    [Header("UI References")]
    public GameObject backButton;
    public GameObject battlePanel;
    public GameObject scanningCanvas;
    
    private void Start()
    {
        // Make sure back button is initially hidden
        if (backButton != null)
            backButton.SetActive(false);
    }
    
    // Method to return to AR scanning mode
    public void ReturnToScanning()
    {
        Debug.Log("🔙 Returning to scanning mode...");
        
        // Hide battle UI
        if (battlePanel != null)
            battlePanel.SetActive(false);
        
        // Show scanning UI
        if (scanningCanvas != null)
            scanningCanvas.SetActive(true);
        
        // Hide back button
        if (backButton != null)
            backButton.SetActive(false);
        
        // Reset any battle state
        ResetBattleState();
    }
    
    // Method to load a different scene
    public void LoadScene(string sceneName)
    {
        Debug.Log($"📤 Loading scene: {sceneName}");
        SceneManager.LoadScene(sceneName);
    }
    
    // Method to reload current scene
    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Debug.Log("🔄 Restarting current scene");
    }
    
    // Show back button (call this when battle starts)
    public void ShowBackButton()
    {
        if (backButton != null)
        {
            backButton.SetActive(true);
            Debug.Log("✅ Back button shown");
        }
    }
    
    // Hide back button (call this when returning to scanning)
    public void HideBackButton()
    {
        if (backButton != null)
        {
            backButton.SetActive(false);
            Debug.Log("✅ Back button hidden");
        }
    }
    
    private void ResetBattleState()
    {
        // Find and reset battle manager
        TurnBasedBattleManager battleManager = FindObjectOfType<TurnBasedBattleManager>();
        if (battleManager != null)
        {
            // Stop any ongoing battle coroutines
            MonoBehaviour mb = battleManager as MonoBehaviour;
            mb.StopAllCoroutines();
            Debug.Log("⏹️ Battle stopped");
        }
        
        // Hide HP bars
        FloatingHPBar[] hpBars = FindObjectsOfType<FloatingHPBar>();
        foreach (var hpBar in hpBars)
        {
            hpBar.HideHPBar();
        }
        
        // Reset any card detection
        DualCardDetector detector = FindObjectOfType<DualCardDetector>();
        if (detector != null)
        {
            // You might need to add a Reset method to DualCardDetector
            Debug.Log("🔄 Card detector reset");
        }
    }
    
    // Quick quit for testing
    public void QuitApplication()
    {
        Debug.Log("👋 Quitting application");
        Application.Quit();
        
        // For Unity Editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
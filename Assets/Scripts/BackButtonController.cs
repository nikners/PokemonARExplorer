using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BackButtonController : MonoBehaviour
{
    [Header("Button Settings")]
    public string backSceneName = "ARScene"; // The scene to go back to
    
    [Header("UI References")]
    public Button backButton;
    
    void Start()
    {
        // Get the button component if not assigned
        if (backButton == null)
        {
            backButton = GetComponent<Button>();
        }
        
        // Add click listener
        if (backButton != null)
        {
            backButton.onClick.AddListener(GoBackToARScene);
            Debug.Log($"✅ Back button ready. Will go to: {backSceneName}");
        }
        else
        {
            Debug.LogError("❌ No Button component found on BackButton!");
        }
    }
    
    public void GoBackToARScene()
    {
        Debug.Log($"🔙 Going back to: {backSceneName}");
        
        // Save any necessary data before changing scenes
        SaveBattleStateIfNeeded();
        
        // Load the scene
        SceneManager.LoadScene(backSceneName);
    }
    
    private void SaveBattleStateIfNeeded()
    {
        // If you need to save battle state before leaving
        TurnBasedBattleManager battleManager = FindObjectOfType<TurnBasedBattleManager>();
        if (battleManager != null)
        {
            Debug.Log("💾 Saving battle state before leaving...");
            // Add any save logic here if needed
        }
    }
    
    // REMOVED the Update() method with Input.GetKeyDown
    // void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.Escape))
    //     {
    //         GoBackToARScene();
    //     }
    // }
}
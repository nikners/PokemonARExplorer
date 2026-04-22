using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class DualCardDetector : MonoBehaviour
{
    [Header("Pokemon Data")]
    public PokemonData scytherData;
    public PokemonData snorlaxData;
    public PokemonData mewtwoData;
    
    [Header("UI References")]
    public GameObject scanningCanvas;
    public GameObject battlePanel;
    
    private Dictionary<string, PokemonData> detectedPokemon = new Dictionary<string, PokemonData>();
    private Dictionary<string, TurnAttackAnimator> pokemonAnimators = new Dictionary<string, TurnAttackAnimator>();
    private TMP_Text scanningText;
    
    void Start()
    {
        Debug.Log("=== DUAL CARD DETECTOR STARTING ===");
        
        // Find all UI elements
        FindAllUIElements();
        
        // Initialize UI
        if (scanningCanvas != null) 
        {
            scanningCanvas.SetActive(true);
            UpdateScanningText("SCAN TWO POKEMON CARDS TO BATTLE...");
        }
        if (battlePanel != null) battlePanel.SetActive(false);
        
        Debug.Log("DualCardDetector initialized - waiting for 2 cards...");
    }
    
    private void FindAllUIElements()
    {
        Debug.Log("=== FINDING UI ELEMENTS ===");
        
        // Find scanning text more specifically
        if (scanningCanvas != null)
        {
            Debug.Log($"Looking for ScanningText in: {scanningCanvas.name}");
            
            // Method 1: Direct search by name
            Transform scanningTextTransform = scanningCanvas.transform.Find("ScanningText");
            if (scanningTextTransform != null)
            {
                scanningText = scanningTextTransform.GetComponent<TMP_Text>();
                Debug.Log($"✅ Found ScanningText via direct search: {scanningText != null}");
                if (scanningText != null)
                {
                    Debug.Log($"📝 ScanningText content: '{scanningText.text}'");
                }
            }
            else
            {
                Debug.LogWarning("Could not find ScanningText by name, trying fallback...");
            }
            
            // Method 2: Fallback to GetComponentsInChildren
            if (scanningText == null)
            {
                scanningText = scanningCanvas.GetComponentInChildren<TMP_Text>();
                Debug.Log($"🔄 Found ScanningText via GetComponentsInChildren: {scanningText != null}");
                if (scanningText != null)
                {
                    Debug.Log($"📝 ScanningText fallback content: '{scanningText.text}'");
                }
            }
            
            if (scanningText != null)
            {
                Debug.Log($"✅ SUCCESS: ScanningText ready - '{scanningText.text}'");
            }
            else
            {
                Debug.LogError("❌ Could not find ScanningText component!");
            }
        }
        else
        {
            Debug.LogError("❌ ScanningCanvas is NULL! Please assign it in the Inspector.");
        }
    }
    
    // Called by Vuforia when a card is detected
    public void OnTrackableFound(string cardName)
    {
        Debug.Log($"🎯 Card detected: {cardName}");
        
        // Get the Pokemon data for this card
        PokemonData pokemonData = GetPokemonDataFromCard(cardName);
        
        if (pokemonData != null && !detectedPokemon.ContainsKey(cardName))
        {
            detectedPokemon[cardName] = pokemonData;
            Debug.Log($"✅ Added {pokemonData.pokemonName} to battle");
            
            // Find and trigger smooth spawn for this Pokemon
            TriggerSmoothSpawn(pokemonData.pokemonName);
            
            // Add turn attack animator component
            SetupTurnAnimator(pokemonData.pokemonName);
            
            // Show HP bar for this Pokemon
            ShowHPBarForPokemon(pokemonData.pokemonName);
            
            // Check if we have both cards
            if (detectedPokemon.Count == 2)
            {
                StartBattle();
            }
            else if (detectedPokemon.Count == 1)
            {
                UpdateScanningText("SCAN SECOND POKEMON CARD...");
            }
        }
    }
    
    private void TriggerSmoothSpawn(string pokemonName)
    {
        string targetName = $"ImageTarget_{pokemonName}";
        GameObject pokemonTarget = GameObject.Find(targetName);
        
        if (pokemonTarget != null && pokemonTarget.transform.childCount > 0)
        {
            GameObject pokemonModel = pokemonTarget.transform.GetChild(0).gameObject;
            
            // Remove any existing spawners
            SmoothModelSpawner[] oldSpawners = pokemonModel.GetComponents<SmoothModelSpawner>();
            foreach (var oldSpawner in oldSpawners)
            {
                Destroy(oldSpawner);
            }
            
            // Add new spawner - it will auto-configure based on name
            SmoothModelSpawner spawner = pokemonModel.AddComponent<SmoothModelSpawner>();
            
            // Optional: Override settings if needed
            string upperName = pokemonName.ToUpper();
            if (upperName == "SCYTHER")
            {
                spawner.scaleDuration = 0.7f;
            }
            else if (upperName == "SNORLAX")
            {
                spawner.scaleDuration = 1f;
            }
            else if (upperName == "MEWTWO")
            {
                spawner.scaleDuration = 0.8f;
            }
            
            Debug.Log($"✅ Added smooth spawner to {pokemonName}");
        }
    }
    
    private void SetupTurnAnimator(string pokemonName)
    {
        string targetName = $"ImageTarget_{pokemonName}";
        GameObject pokemonTarget = GameObject.Find(targetName);
        
        if (pokemonTarget != null && pokemonTarget.transform.childCount > 0)
        {
            GameObject pokemonModel = pokemonTarget.transform.GetChild(0).gameObject;
            
            // Remove existing animator if any
            TurnAttackAnimator existingAnimator = pokemonModel.GetComponent<TurnAttackAnimator>();
            if (existingAnimator != null)
            {
                Destroy(existingAnimator);
            }
            
            // Add new turn attack animator
            TurnAttackAnimator animator = pokemonModel.AddComponent<TurnAttackAnimator>();
            
            // Configure based on Pokemon type
            string upperName = pokemonName.ToUpper();
            if (upperName == "SCYTHER")
            {
                animator.shuffleSpeed = 1.5f;          // Fast and agile
                animator.shuffleDistance = 0.25f;      // More movement
                animator.attackShakeAmount = 0.4f;     // More intense attacks
            }
            else if (upperName == "SNORLAX")
            {
                animator.shuffleSpeed = 0.8f;          // Slow and heavy
                animator.shuffleDistance = 0.15f;      // Less movement
                animator.attackShakeAmount = 0.6f;     // Heavy impact
            }
            else if (upperName == "MEWTWO")
            {
                animator.shuffleSpeed = 2.0f;          // Psychic fast
                animator.shuffleDistance = 0.3f;       // Floating movement
                animator.attackShakeAmount = 0.5f;     // Psychic energy
            }
            
            // Store reference
            pokemonAnimators[pokemonName] = animator;
            
            Debug.Log($"✅ Added TurnAttackAnimator to {pokemonName}");
        }
    }
    
    private PokemonData GetPokemonDataFromCard(string cardName)
    {
        // Clean the card name to get Pokemon name
        string cleanName = cardName.Replace("ImageTarget_", "").Replace("(Clone)", "").Trim();
        
        switch (cleanName.ToUpper())
        {
            case "SCYTHER":
                return scytherData;
            case "SNORLAX":
                return snorlaxData;
            case "MEWTWO":
                return mewtwoData;
            default:
                Debug.LogWarning($"Unknown card: {cardName}");
                return null;
        }
    }
    
    private void UpdateScanningText(string newText)
    {
        if (scanningText != null)
        {
            scanningText.text = newText;
            Debug.Log($"📝 Updated scanning text to: '{newText}'");
        }
        else
        {
            Debug.LogError($"❌ Cannot update text - scanningText is NULL. Tried to set: '{newText}'");
        }
    }
    
    private void ShowHPBarForPokemon(string pokemonName)
    {
        // Look for the canvas first, then activate it
        string canvasName = $"{pokemonName}HPCanvas";
        GameObject hpCanvas = GameObject.Find(canvasName);
        
        if (hpCanvas != null)
        {
            // Find the HPBar child and activate it
            Transform hpBarTransform = hpCanvas.transform.Find("HPBar");
            if (hpBarTransform != null)
            {
                GameObject hpBar = hpBarTransform.gameObject;
                hpBar.SetActive(true);
                
                // Get the FloatingHPBar component and show it
                FloatingHPBar hpBarComponent = hpBar.GetComponent<FloatingHPBar>();
                if (hpBarComponent != null)
                {
                    hpBarComponent.ShowHPBar();
                    hpBarComponent.DebugHPBar();
                }
                
                Debug.Log($"✅ Activated HP bar for {pokemonName}");
            }
            else
            {
                Debug.LogError($"❌ Could not find HPBar child in {canvasName}");
            }
        }
        else
        {
            Debug.LogError($"❌ Could not find canvas: {canvasName}");
        }
    }
    
    private void HideHPBarForPokemon(string pokemonName)
    {
        string canvasName = $"{pokemonName}HPCanvas";
        GameObject hpCanvas = GameObject.Find(canvasName);
        
        if (hpCanvas != null)
        {
            Transform hpBarTransform = hpCanvas.transform.Find("HPBar");
            if (hpBarTransform != null)
            {
                hpBarTransform.gameObject.SetActive(false);
                Debug.Log($"✅ Hid HP bar for {pokemonName}");
            }
        }
    }
    
    private void StartBattle()
    {
        Debug.Log("🎯🎯🎯 STARTING TURN-BASED BATTLE! 🎯🎯🎯");
        
        // Get the two detected Pokemon
        List<PokemonData> pokemonList = new List<PokemonData>(detectedPokemon.Values);
        
        if (pokemonList.Count == 2)
        {
            PokemonData pokemon1 = pokemonList[0];
            PokemonData pokemon2 = pokemonList[1];
            
            Debug.Log($"⚔️ TURN-BASED BATTLE: {pokemon1.pokemonName} vs {pokemon2.pokemonName}");
            
            // Switch to battle UI
            if (scanningCanvas != null) 
            {
                scanningCanvas.SetActive(false);
                Debug.Log("✅ Scanning canvas hidden");
            }
            if (battlePanel != null) 
            {
                battlePanel.SetActive(true);
                Debug.Log("✅ Battle panel shown");
            }
            
            // Show HP bars
            ShowHPBarForPokemon(pokemon1.pokemonName);
            ShowHPBarForPokemon(pokemon2.pokemonName);
            
            // Start the turn-based battle
            StartTurnBasedBattle(pokemon1, pokemon2);
        }
    }
    
    private void StartTurnBasedBattle(PokemonData pokemon1, PokemonData pokemon2)
    {
        Debug.Log($"🎮 Starting battle between: {pokemon1.pokemonName} and {pokemon2.pokemonName}");
        
        TurnBasedBattleManager battleManager = GetComponent<TurnBasedBattleManager>();
        if (battleManager == null)
        {
            battleManager = GameObject.Find("Manager").GetComponent<TurnBasedBattleManager>();
        }
        
        if (battleManager != null)
        {
            // Pass the animators to the battle manager
            battleManager.SetPokemonAnimators(pokemonAnimators);
            
            // Use the new method that accepts which Pokemon are battling
            battleManager.StartBattleWithPokemon(pokemon1, pokemon2);
        }
        else
        {
            Debug.LogError("❌ TurnBasedBattleManager not found!");
        }
    }
    
    // === ADDED: Debug HP Bar Status ===
    private void DebugHPBarStatus()
    {
        FloatingHPBar[] hpBars = FindObjectsOfType<FloatingHPBar>(true);
        Debug.Log($"=== HP BAR STATUS ===");
        Debug.Log($"Found {hpBars.Length} HP bars in scene");
        
        foreach (var hpBar in hpBars)
        {
            Canvas canvas = hpBar.GetComponentInParent<Canvas>();
            if (canvas != null && hpBar.pokemonData != null)
            {
                Debug.Log($"{hpBar.pokemonData.pokemonName}: " +
                         $"Active={canvas.gameObject.activeSelf}, " +
                         $"Position={canvas.transform.position}, " +
                         $"Scale={canvas.transform.localScale}, " +
                         $"Rotation={canvas.transform.rotation.eulerAngles}");
            }
        }
        Debug.Log($"=====================");
    }
    
    // === ADDED: Test HP Bars ===
    private void TestHPBars()
    {
        Debug.Log("🧪 Testing HP Bars...");
        
        // Find all HP bars in the scene
        FloatingHPBar[] hpBars = FindObjectsOfType<FloatingHPBar>(true);
        Debug.Log($"Found {hpBars.Length} HP bars to test");
        
        // Test each HP bar with some damage
        foreach (var hpBar in hpBars)
        {
            if (hpBar != null && hpBar.pokemonData != null)
            {
                Debug.Log($"Testing HP bar for: {hpBar.pokemonData.pokemonName}");
                
                // Apply some test damage after a short delay
                StartCoroutine(TestHPBarWithDelay(hpBar));
            }
        }
    }
    
    // === ADDED: Coroutine for delayed testing ===
    private System.Collections.IEnumerator TestHPBarWithDelay(FloatingHPBar hpBar)
    {
        // Wait a moment so we can see the initial state
        yield return new WaitForSeconds(1f);
        
        // Apply test damage
        hpBar.TakeDamage(30); // Should show 70/100, still green
        
        yield return new WaitForSeconds(1f);
        hpBar.TakeDamage(40); // Should show 30/100, yellow  
        
        yield return new WaitForSeconds(1f);
        hpBar.TakeDamage(20); // Should show 10/100, red
        
        yield return new WaitForSeconds(1f);
        hpBar.Heal(50);       // Should show 60/100, green
        
        Debug.Log($"✅ HP bar test completed for {hpBar.pokemonData.pokemonName}");
    }
    
    // Called by Vuforia when a card is lost
    public void OnTrackableLost(string cardName)
    {
        if (detectedPokemon.ContainsKey(cardName))
        {
            string pokemonName = detectedPokemon[cardName].pokemonName;
            Debug.Log($"❌ Card lost: {pokemonName}");
            
            // Remove animator reference
            if (pokemonAnimators.ContainsKey(pokemonName))
            {
                pokemonAnimators.Remove(pokemonName);
            }
            
            // Hide HP bar for this Pokemon
            HideHPBarForPokemon(pokemonName);
            
            detectedPokemon.Remove(cardName);
            
            // Update scanning text
            if (detectedPokemon.Count == 1)
            {
                UpdateScanningText("SCAN SECOND POKEMON CARD...");
            }
            else
            {
                UpdateScanningText("SCAN TWO POKEMON CARDS TO BATTLE...");
            }
            
            // If we lose a card during battle, pause the battle
            if (battlePanel != null && battlePanel.activeSelf)
            {
                PauseBattle();
            }
        }
    }
    
    private void PauseBattle()
    {
        Debug.Log("⏸️ Battle paused - card lost, waiting for scanning...");
        
        // Switch back to scanning UI
        if (scanningCanvas != null) 
        {
            scanningCanvas.SetActive(true);
            Debug.Log("✅ Scanning canvas shown again");
        }
        if (battlePanel != null) 
        {
            battlePanel.SetActive(false);
            Debug.Log("✅ Battle panel hidden");
        }
    }
    
    // Method to get the currently detected Pokemon (for battle system)
    public Dictionary<string, PokemonData> GetDetectedPokemon()
    {
        return new Dictionary<string, PokemonData>(detectedPokemon);
    }
}

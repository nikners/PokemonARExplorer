using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class TurnBasedBattleManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text battleText;
    public TMP_Text turnText;
    
    [Header("All Pokemon Data")]
    public PokemonData scytherData;
    public PokemonData snorlaxData;
    public PokemonData mewtwoData;
    
    [Header("Battle Settings")]
    public float turnDelay = 2f;
    public float textDisplayTime = 2.5f;
    
    [Header("Text Display Settings")]
    public float typewriterSpeed = 0.05f;
    public bool useTypewriterEffect = true;
    
    [Header("Knockback Effects")]
    public bool enableKnockback = true;
    public float knockbackWaitTime = 0.5f;
    
    [Header("Victory Effects")]
    public float hopHeight = 0.5f;
    public bool enableVictoryHop = true;
    
    [Header("Fainting Effects")]
    public float faintTransparency = 0.5f;
    public Color faintColor = new Color(1f, 0.6f, 0.6f, 1f); // Slightly red tint
    public float fadeDuration = 1f;
    public float recoveryDuration = 3f; // Time to fade back to normal after fainting
    
    [Header("Battle Music")]
    public AudioClip battleMusic; // Battle music to play during battles
    [Range(0f, 1f)] public float musicVolume = 0.7f; // Volume level for battle music (0-1)
    public float musicFadeOutDuration = 1f; // How long to fade out music when battle ends
    
    // Audio component
    private AudioSource musicAudioSource;
    
    // Dynamic battle variables
    private PokemonData playerPokemon;
    private PokemonData enemyPokemon;
    private FloatingHPBar playerHPBar;
    private FloatingHPBar enemyHPBar;
    private int playerHP;
    private int enemyHP;
    
    // Animation references
    private Dictionary<string, TurnAttackAnimator> pokemonAnimators = new Dictionary<string, TurnAttackAnimator>();
    
    // Move lists for each Pokemon
    private List<string> playerMoves = new List<string>();
    private List<int> playerMoveDamages = new List<int>();
    private List<string> enemyMoves = new List<string>();
    private List<int> enemyMoveDamages = new List<int>();
    
    // Store references to Pokemon models and their original materials/colors
    private Dictionary<string, GameObject> pokemonModels = new Dictionary<string, GameObject>();
    private Dictionary<string, List<Material>> currentMaterials = new Dictionary<string, List<Material>>();
    private Dictionary<string, List<Color>> originalColors = new Dictionary<string, List<Color>>();
    private Dictionary<string, List<Color>> fadedColors = new Dictionary<string, List<Color>>();
    
    // Track active recovery coroutines
    private Dictionary<string, Coroutine> recoveryCoroutines = new Dictionary<string, Coroutine>();
    
    private enum BattleState { PlayerTurn, EnemyTurn, BattleEnd }
    private BattleState currentState;
    
    private bool battleActive = false;
    private Coroutine currentTextCoroutine;
    
    void Start()
    {
        currentState = BattleState.PlayerTurn;
        battleActive = false;
        
        // Setup audio source
        SetupAudioSource();
    }
    
    void OnValidate()
    {
        // Update volume in real-time if audio source exists and Inspector value changes
        if (musicAudioSource != null)
        {
            musicAudioSource.volume = musicVolume;
        }
    }
    
    private void SetupAudioSource()
    {
        // Create or get music audio source
        musicAudioSource = gameObject.AddComponent<AudioSource>();
        musicAudioSource.playOnAwake = false;
        musicAudioSource.loop = true;
        musicAudioSource.volume = musicVolume; // Set volume from configuration
        
        Debug.Log($"🔊 Battle music audio source setup complete - Volume: {musicVolume}");
    }
    
    // NEW METHOD: Call this with the actual Pokemon in battle
    public void StartBattleWithPokemon(PokemonData pokemon1, PokemonData pokemon2)
    {
        Debug.Log($"⚔️ Starting battle: {pokemon1.pokemonName} vs {pokemon2.pokemonName}!");
        
        // Determine which is player (first detected) and which is enemy
        playerPokemon = pokemon1;
        enemyPokemon = pokemon2;
        
        // Initialize move lists
        InitializeMoves();
        
        // Find HP bars
        FindHPBarsForPokemon();
        
        // Find and store Pokemon models and their materials
        FindPokemonModelsAndMaterials();
        
        // Reset HP
        playerHP = playerPokemon.baseHP;
        enemyHP = enemyPokemon.baseHP;
        
        // Reset any fainting effects on both Pokemon
        ResetPokemonAppearanceImmediately(playerPokemon.pokemonName);
        ResetPokemonAppearanceImmediately(enemyPokemon.pokemonName);
        
        // Update HP bars
        if (playerHPBar != null) 
        {
            playerHPBar.UpdateHP(playerHP);
            Debug.Log($"✅ Set player HP: {playerHP}/{playerPokemon.baseHP}");
        }
        if (enemyHPBar != null) 
        {
            enemyHPBar.UpdateHP(enemyHP);
            Debug.Log($"✅ Set enemy HP: {enemyHP}/{enemyPokemon.baseHP}");
        }
        
        // Start battle music
        PlayBattleMusic();
        
        battleActive = true;
        currentState = BattleState.PlayerTurn;
        
        // Start the battle loop
        StartCoroutine(BattleLoop());
    }
    
    private void PlayBattleMusic()
    {
        if (battleMusic == null)
        {
            Debug.LogWarning("🎵 No battle music assigned!");
            return;
        }
        
        // Stop any currently playing battle music
        if (musicAudioSource.isPlaying)
        {
            musicAudioSource.Stop();
        }
        
        // Ensure volume is set to current configuration
        musicAudioSource.volume = musicVolume;
        
        // Play battle music
        musicAudioSource.clip = battleMusic;
        musicAudioSource.Play();
        Debug.Log($"🎵 Playing battle music: {battleMusic.name} at volume: {musicVolume}");
    }
    
    private void StopBattleMusic()
    {
        if (musicAudioSource.isPlaying)
        {
            StartCoroutine(FadeOutMusic(musicAudioSource, musicFadeOutDuration));
            Debug.Log("🎵 Stopping battle music");
        }
    }
    
    private IEnumerator FadeOutMusic(AudioSource audioSource, float duration)
    {
        float startVolume = audioSource.volume;
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsedTime / duration);
            yield return null;
        }
        
        audioSource.Stop();
        audioSource.volume = musicVolume; // Reset to configured volume for next time
    }
    
    // Public method to change music volume during runtime
    public void SetBattleMusicVolume(float newVolume)
    {
        musicVolume = Mathf.Clamp01(newVolume); // Ensure volume is between 0 and 1
        
        if (musicAudioSource != null)
        {
            musicAudioSource.volume = musicVolume;
            Debug.Log($"🔊 Battle music volume set to: {musicVolume}");
        }
    }
    
    // Public method to toggle music on/off
    public void ToggleBattleMusic(bool enable)
    {
        if (musicAudioSource != null)
        {
            if (enable && !musicAudioSource.isPlaying && battleActive)
            {
                PlayBattleMusic();
            }
            else if (!enable && musicAudioSource.isPlaying)
            {
                StopBattleMusic();
            }
        }
    }
    
    // Method to receive animators from DualCardDetector
    public void SetPokemonAnimators(Dictionary<string, TurnAttackAnimator> animators)
    {
        pokemonAnimators = new Dictionary<string, TurnAttackAnimator>(animators);
        Debug.Log($"✅ Set {pokemonAnimators.Count} pokemon animators");
    }
    
    private void InitializeMoves()
    {
        // Clear previous moves
        playerMoves.Clear();
        playerMoveDamages.Clear();
        enemyMoves.Clear();
        enemyMoveDamages.Clear();
        
        // Player moves
        playerMoves.Add(playerPokemon.move1);
        playerMoves.Add(playerPokemon.move2);
        playerMoves.Add(playerPokemon.move3);
        playerMoves.Add(playerPokemon.move4);
        
        playerMoveDamages.Add(playerPokemon.move1Damage);
        playerMoveDamages.Add(playerPokemon.move2Damage);
        playerMoveDamages.Add(playerPokemon.move3Damage);
        playerMoveDamages.Add(playerPokemon.move4Damage);
        
        // Enemy moves
        enemyMoves.Add(enemyPokemon.move1);
        enemyMoves.Add(enemyPokemon.move2);
        enemyMoves.Add(enemyPokemon.move3);
        enemyMoves.Add(enemyPokemon.move4);
        
        enemyMoveDamages.Add(enemyPokemon.move1Damage);
        enemyMoveDamages.Add(enemyPokemon.move2Damage);
        enemyMoveDamages.Add(enemyPokemon.move3Damage);
        enemyMoveDamages.Add(enemyPokemon.move4Damage);
        
        Debug.Log($"📋 {playerPokemon.pokemonName} moves: {string.Join(", ", playerMoves)}");
        Debug.Log($"📋 {enemyPokemon.pokemonName} moves: {string.Join(", ", enemyMoves)}");
    }
    
    private void FindHPBarsForPokemon()
    {
        FloatingHPBar[] allHPBars = FindObjectsOfType<FloatingHPBar>();
        
        foreach (FloatingHPBar hpBar in allHPBars)
        {
            if (hpBar.pokemonData != null)
            {
                if (hpBar.pokemonData.pokemonName.ToUpper() == playerPokemon.pokemonName.ToUpper())
                {
                    playerHPBar = hpBar;
                    Debug.Log($"✅ Found player HP bar for {playerPokemon.pokemonName}");
                }
                else if (hpBar.pokemonData.pokemonName.ToUpper() == enemyPokemon.pokemonName.ToUpper())
                {
                    enemyHPBar = hpBar;
                    Debug.Log($"✅ Found enemy HP bar for {enemyPokemon.pokemonName}");
                }
            }
        }
        
        if (playerHPBar == null) Debug.LogWarning($"❌ Could not find HP bar for {playerPokemon.pokemonName}");
        if (enemyHPBar == null) Debug.LogWarning($"❌ Could not find HP bar for {enemyPokemon.pokemonName}");
    }
    
    private void FindPokemonModelsAndMaterials()
    {
        // Clear previous data
        currentMaterials.Clear();
        originalColors.Clear();
        fadedColors.Clear();
        
        // Find player Pokemon model
        string playerTargetName = $"ImageTarget_{playerPokemon.pokemonName}";
        GameObject playerTarget = GameObject.Find(playerTargetName);
        if (playerTarget != null && playerTarget.transform.childCount > 0)
        {
            pokemonModels[playerPokemon.pokemonName] = playerTarget.transform.GetChild(0).gameObject;
            StorePokemonMaterials(playerPokemon.pokemonName);
            Debug.Log($"✅ Found model and materials for {playerPokemon.pokemonName}");
        }
        
        // Find enemy Pokemon model
        string enemyTargetName = $"ImageTarget_{enemyPokemon.pokemonName}";
        GameObject enemyTarget = GameObject.Find(enemyTargetName);
        if (enemyTarget != null && enemyTarget.transform.childCount > 0)
        {
            pokemonModels[enemyPokemon.pokemonName] = enemyTarget.transform.GetChild(0).gameObject;
            StorePokemonMaterials(enemyPokemon.pokemonName);
            Debug.Log($"✅ Found model and materials for {enemyPokemon.pokemonName}");
        }
    }
    
    private void StorePokemonMaterials(string pokemonName)
    {
        if (!pokemonModels.ContainsKey(pokemonName))
            return;
        
        GameObject pokemonModel = pokemonModels[pokemonName];
        Renderer[] renderers = pokemonModel.GetComponentsInChildren<Renderer>();
        
        List<Material> materialsList = new List<Material>();
        List<Color> colorsList = new List<Color>();
        List<Color> fadedColorsList = new List<Color>();
        
        foreach (Renderer renderer in renderers)
        {
            // Get materials from renderer
            Material[] materials = renderer.materials;
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] != null)
                {
                    materialsList.Add(materials[i]);
                    colorsList.Add(materials[i].color);
                    
                    // Calculate faded color for this material
                    Color fadedColor = faintColor;
                    fadedColor.a = faintTransparency;
                    fadedColorsList.Add(fadedColor);
                }
            }
        }
        
        currentMaterials[pokemonName] = materialsList;
        originalColors[pokemonName] = colorsList;
        fadedColors[pokemonName] = fadedColorsList;
        
        Debug.Log($"📦 Stored {materialsList.Count} materials for {pokemonName}");
    }
    
    private IEnumerator BattleLoop()
    {
        // Clear any existing text
        UpdateBattleText("");
        
        // Show battle start message
        yield return ShowBattleText($"Battle started! {playerPokemon.pokemonName} vs {enemyPokemon.pokemonName}!");
        yield return new WaitForSeconds(1f);
        
        while (battleActive && playerHP > 0 && enemyHP > 0)
        {
            switch (currentState)
            {
                case BattleState.PlayerTurn:
                    yield return StartCoroutine(PlayerTurn());
                    break;
                    
                case BattleState.EnemyTurn:
                    yield return StartCoroutine(EnemyTurn());
                    break;
            }
            
            // Check for battle end
            if (playerHP <= 0 || enemyHP <= 0)
            {
                battleActive = false;
                break;
            }
            
            // Switch turns
            currentState = (currentState == BattleState.PlayerTurn) ? 
                          BattleState.EnemyTurn : BattleState.PlayerTurn;
            
            // Brief pause between turns
            yield return new WaitForSeconds(turnDelay);
        }
        
        // Battle ended
        EndBattle();
    }
    
    private IEnumerator PlayerTurn()
    {
        UpdateTurnText($"{playerPokemon.pokemonName}'s Turn");
        
        // Trigger turn anticipation animation (fast shuffle)
        if (pokemonAnimators.ContainsKey(playerPokemon.pokemonName))
        {
            pokemonAnimators[playerPokemon.pokemonName].StartTurnAnticipation();
        }
        
        yield return new WaitForSeconds(1f);
        
        // Player attacks - select a move
        int selectedMoveIndex = SelectMoveForPokemon(playerPokemon.pokemonName, playerMoves);
        string selectedMove = playerMoves[selectedMoveIndex];
        int damage = playerMoveDamages[selectedMoveIndex];
        
        // Trigger attack animation
        if (pokemonAnimators.ContainsKey(playerPokemon.pokemonName))
        {
            pokemonAnimators[playerPokemon.pokemonName].PerformAttackAnimation();
        }
        
        // Apply damage if it's an attacking move
        if (damage > 0)
        {
            enemyHP -= damage;
            if (enemyHPBar != null) enemyHPBar.TakeDamage(damage);
            
            // Trigger damage reaction on enemy
            if (pokemonAnimators.ContainsKey(enemyPokemon.pokemonName))
            {
                pokemonAnimators[enemyPokemon.pokemonName].PlayDamageAnimation();
            }
            
            // Show attack message with typewriter effect
            yield return ShowBattleText($"{playerPokemon.pokemonName} used {selectedMove}!");
            yield return new WaitForSeconds(0.5f);
            yield return ShowBattleText($"Dealt {damage} damage to {enemyPokemon.pokemonName}!");
            
            // Apply knockback to enemy
            if (enableKnockback)
            {
                ApplyKnockbackToPokemon(enemyPokemon.pokemonName, playerPokemon.knockbackDistance);
                yield return new WaitForSeconds(knockbackWaitTime);
            }
        }
        else
        {
            // Status move (healing, buff, etc.)
            yield return ShowBattleText($"{playerPokemon.pokemonName} used {selectedMove}!");
            
            // Example: Recover (healing)
            if (selectedMove.ToUpper() == "RECOVER")
            {
                int healAmount = 40;
                playerHP = Mathf.Min(playerHP + healAmount, playerPokemon.baseHP);
                if (playerHPBar != null) playerHPBar.UpdateHP(playerHP);
                
                yield return new WaitForSeconds(0.5f);
                yield return ShowBattleText($"{playerPokemon.pokemonName} healed {healAmount} HP!");
            }
        }
        
        // Check if enemy fainted
        if (enemyHP <= 0)
        {
            yield return ShowBattleText($"{enemyPokemon.pokemonName} fainted!");
            // Apply fainting visual effect
            StartCoroutine(ApplyFaintedEffect(enemyPokemon.pokemonName));
            // Start recovery after delay
            StartCoroutine(StartRecoveryAfterDelay(enemyPokemon.pokemonName, 2f));
            // Stop battle music immediately when a Pokemon faints
            StopBattleMusic();
            yield break;
        }
        
        yield return new WaitForSeconds(0.5f);
    }
    
    private IEnumerator EnemyTurn()
    {
        UpdateTurnText($"{enemyPokemon.pokemonName}'s Turn");
        
        // Trigger turn anticipation animation
        if (pokemonAnimators.ContainsKey(enemyPokemon.pokemonName))
        {
            pokemonAnimators[enemyPokemon.pokemonName].StartTurnAnticipation();
        }
        
        yield return new WaitForSeconds(1f);
        
        // Enemy attacks - select a move
        int selectedMoveIndex = SelectMoveForPokemon(enemyPokemon.pokemonName, enemyMoves);
        string selectedMove = enemyMoves[selectedMoveIndex];
        int damage = enemyMoveDamages[selectedMoveIndex];
        
        // Trigger attack animation
        if (pokemonAnimators.ContainsKey(enemyPokemon.pokemonName))
        {
            pokemonAnimators[enemyPokemon.pokemonName].PerformAttackAnimation();
        }
        
        // Apply damage if it's an attacking move
        if (damage > 0)
        {
            playerHP -= damage;
            if (playerHPBar != null) playerHPBar.TakeDamage(damage);
            
            // Trigger damage reaction on player
            if (pokemonAnimators.ContainsKey(playerPokemon.pokemonName))
            {
                pokemonAnimators[playerPokemon.pokemonName].PlayDamageAnimation();
            }
            
            yield return ShowBattleText($"{enemyPokemon.pokemonName} used {selectedMove}!");
            yield return new WaitForSeconds(0.5f);
            yield return ShowBattleText($"Dealt {damage} damage to {playerPokemon.pokemonName}!");
            
            // Apply knockback to player
            if (enableKnockback)
            {
                ApplyKnockbackToPokemon(playerPokemon.pokemonName, enemyPokemon.knockbackDistance);
                yield return new WaitForSeconds(knockbackWaitTime);
            }
        }
        else
        {
            // Status move (healing, buff, etc.)
            yield return ShowBattleText($"{enemyPokemon.pokemonName} used {selectedMove}!");
            
            // Example: Recover (healing)
            if (selectedMove.ToUpper() == "RECOVER")
            {
                int healAmount = 40;
                enemyHP = Mathf.Min(enemyHP + healAmount, enemyPokemon.baseHP);
                if (enemyHPBar != null) enemyHPBar.UpdateHP(enemyHP);
                
                yield return new WaitForSeconds(0.5f);
                yield return ShowBattleText($"{enemyPokemon.pokemonName} healed {healAmount} HP!");
            }
        }
        
        // Check if player fainted
        if (playerHP <= 0)
        {
            yield return ShowBattleText($"{playerPokemon.pokemonName} fainted!");
            // Apply fainting visual effect
            StartCoroutine(ApplyFaintedEffect(playerPokemon.pokemonName));
            // Start recovery after delay
            StartCoroutine(StartRecoveryAfterDelay(playerPokemon.pokemonName, 2f));
            // Stop battle music immediately when a Pokemon faints
            StopBattleMusic();
            yield break;
        }
        
        yield return new WaitForSeconds(0.5f);
    }
    
    private IEnumerator ApplyFaintedEffect(string pokemonName)
    {
        if (!pokemonModels.ContainsKey(pokemonName))
        {
            Debug.LogWarning($"❌ No model found for {pokemonName} to apply fainted effect");
            yield break;
        }
        
        // Stop any existing recovery for this Pokemon
        if (recoveryCoroutines.ContainsKey(pokemonName))
        {
            StopCoroutine(recoveryCoroutines[pokemonName]);
            recoveryCoroutines.Remove(pokemonName);
        }
        
        Debug.Log($"😵 Applying fainted effect to {pokemonName}");
        
        // Fade to transparent and red tint over time
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / fadeDuration;
            
            if (currentMaterials.ContainsKey(pokemonName) && fadedColors.ContainsKey(pokemonName))
            {
                for (int i = 0; i < currentMaterials[pokemonName].Count; i++)
                {
                    if (i < fadedColors[pokemonName].Count)
                    {
                        Color startColor = currentMaterials[pokemonName][i].color;
                        Color targetColor = fadedColors[pokemonName][i];
                        currentMaterials[pokemonName][i].color = Color.Lerp(startColor, targetColor, t);
                    }
                }
            }
            
            yield return null;
        }
        
        // Ensure final faded state
        if (currentMaterials.ContainsKey(pokemonName) && fadedColors.ContainsKey(pokemonName))
        {
            for (int i = 0; i < currentMaterials[pokemonName].Count; i++)
            {
                if (i < fadedColors[pokemonName].Count)
                {
                    currentMaterials[pokemonName][i].color = fadedColors[pokemonName][i];
                }
            }
        }
        
        Debug.Log($"✅ {pokemonName} is now fainted (transparent & red)");
    }
    
    private IEnumerator StartRecoveryAfterDelay(string pokemonName, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        // Start recovery process
        if (recoveryCoroutines.ContainsKey(pokemonName))
        {
            StopCoroutine(recoveryCoroutines[pokemonName]);
        }
        
        recoveryCoroutines[pokemonName] = StartCoroutine(RecoverPokemonAppearance(pokemonName));
    }
    
    private IEnumerator RecoverPokemonAppearance(string pokemonName)
    {
        Debug.Log($"🌱 Starting recovery for {pokemonName}");
        
        if (!currentMaterials.ContainsKey(pokemonName) || !originalColors.ContainsKey(pokemonName))
        {
            Debug.LogWarning($"❌ Cannot recover {pokemonName}: Missing material or color data");
            yield break;
        }
        
        float elapsedTime = 0f;
        
        // Store starting colors
        List<Color> startColors = new List<Color>();
        for (int i = 0; i < currentMaterials[pokemonName].Count; i++)
        {
            startColors.Add(currentMaterials[pokemonName][i].color);
        }
        
        while (elapsedTime < recoveryDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / recoveryDuration;
            
            for (int i = 0; i < currentMaterials[pokemonName].Count; i++)
            {
                if (i < startColors.Count && i < originalColors[pokemonName].Count)
                {
                    Color startColor = startColors[i];
                    Color targetColor = originalColors[pokemonName][i];
                    currentMaterials[pokemonName][i].color = Color.Lerp(startColor, targetColor, t);
                }
            }
            
            yield return null;
        }
        
        // Ensure final normal state
        for (int i = 0; i < currentMaterials[pokemonName].Count; i++)
        {
            if (i < originalColors[pokemonName].Count)
            {
                currentMaterials[pokemonName][i].color = originalColors[pokemonName][i];
            }
        }
        
        // Clean up
        if (recoveryCoroutines.ContainsKey(pokemonName))
        {
            recoveryCoroutines.Remove(pokemonName);
        }
        
        Debug.Log($"✅ {pokemonName} has fully recovered to normal appearance");
    }
    
    private void ResetPokemonAppearanceImmediately(string pokemonName)
    {
        // Stop any ongoing recovery for this Pokemon
        if (recoveryCoroutines.ContainsKey(pokemonName))
        {
            StopCoroutine(recoveryCoroutines[pokemonName]);
            recoveryCoroutines.Remove(pokemonName);
        }
        
        if (currentMaterials.ContainsKey(pokemonName) && originalColors.ContainsKey(pokemonName))
        {
            Debug.Log($"⚡ Immediately resetting appearance for {pokemonName}");
            
            for (int i = 0; i < currentMaterials[pokemonName].Count; i++)
            {
                if (i < originalColors[pokemonName].Count)
                {
                    currentMaterials[pokemonName][i].color = originalColors[pokemonName][i];
                }
            }
        }
        else
        {
            // Try to find and reset the model if not in our dictionary
            string targetName = $"ImageTarget_{pokemonName}";
            GameObject pokemonTarget = GameObject.Find(targetName);
            
            if (pokemonTarget != null && pokemonTarget.transform.childCount > 0)
            {
                GameObject pokemonModel = pokemonTarget.transform.GetChild(0).gameObject;
                Renderer[] renderers = pokemonModel.GetComponentsInChildren<Renderer>();
                
                foreach (Renderer renderer in renderers)
                {
                    foreach (Material material in renderer.materials)
                    {
                        material.color = Color.white;
                    }
                }
                
                Debug.Log($"⚡ Found and reset {pokemonName} appearance (fallback)");
            }
        }
    }
    
    private int SelectMoveForPokemon(string pokemonName, List<string> moves)
    {
        // Simple AI: Randomly select a move
        System.Random rand = new System.Random();
        return rand.Next(0, moves.Count);
    }
    
    private void ApplyKnockbackToPokemon(string pokemonName, float knockbackForce)
    {
        string targetName = $"ImageTarget_{pokemonName}";
        GameObject pokemonTarget = GameObject.Find(targetName);
        
        if (pokemonTarget != null && pokemonTarget.transform.childCount > 0)
        {
            Transform pokemonModel = pokemonTarget.transform.GetChild(0);
            
            PokemonAnimator animator = pokemonModel.GetComponent<PokemonAnimator>();
            if (animator == null)
            {
                animator = pokemonModel.gameObject.AddComponent<PokemonAnimator>();
            }
            
            animator.ApplyKnockback(knockbackForce, 0.3f, 0.2f);
            Debug.Log($"💥 Applied knockback to {pokemonName}");
        }
    }
    
    private IEnumerator ShowBattleText(string message)
    {
        // Stop any existing text animation
        if (currentTextCoroutine != null)
        {
            StopCoroutine(currentTextCoroutine);
        }
        
        if (useTypewriterEffect)
        {
            currentTextCoroutine = StartCoroutine(TypewriterText(message));
            yield return currentTextCoroutine;
        }
        else
        {
            // Instant display
            UpdateBattleText(message);
            yield return new WaitForSeconds(textDisplayTime);
        }
    }
    
    private IEnumerator TypewriterText(string message)
    {
        if (battleText == null) yield break;
        
        battleText.text = "";
        Debug.Log($"📝 {message}");
        
        // Type out the text character by character
        foreach (char c in message)
        {
            battleText.text += c;
            yield return new WaitForSeconds(typewriterSpeed);
        }
        
        // Wait a bit before clearing or next message
        yield return new WaitForSeconds(textDisplayTime);
    }
    
    private void UpdateBattleText(string message)
    {
        if (battleText != null)
        {
            battleText.text = message;
            Debug.Log($"📝 {message}");
        }
    }
    
    private void UpdateTurnText(string turnMessage)
    {
        if (turnText != null)
        {
            turnText.text = turnMessage;
            Debug.Log($"🔄 TURN: {turnMessage}");
        }
    }
    
    private IEnumerator VictoryJump(string pokemonName)
    {
        if (!enableVictoryHop) yield break;
        
        Debug.Log($"🎉 {pokemonName} victory jump!");
        
        // Use the animator if available
        if (pokemonAnimators.ContainsKey(pokemonName))
        {
            pokemonAnimators[pokemonName].PlayVictoryAnimation();
            yield return new WaitForSeconds(2f);
        }
        else
        {
            // Fallback to original victory animation
            string targetName = $"ImageTarget_{pokemonName}";
            GameObject pokemonTarget = GameObject.Find(targetName);
            
            if (pokemonTarget == null || pokemonTarget.transform.childCount == 0)
                yield break;
            
            Transform pokemonModel = pokemonTarget.transform.GetChild(0);
            Vector3 originalPosition = pokemonModel.localPosition;
            Quaternion originalRotation = pokemonModel.localRotation;
            
            // Big jump
            float jumpTime = 0.5f;
            float timer = 0f;
            
            // Jump up
            while (timer < jumpTime)
            {
                timer += Time.deltaTime;
                float t = timer / jumpTime;
                
                // Parabolic jump curve
                float height = 4 * hopHeight * t * (1 - t);
                
                // Little rotation for excitement
                float rotation = Mathf.Sin(t * Mathf.PI * 2) * 15f;
                
                pokemonModel.localPosition = originalPosition + new Vector3(0, height, 0);
                pokemonModel.localRotation = originalRotation * Quaternion.Euler(0, rotation, 0);
                yield return null;
            }
            
            // Return to normal
            pokemonModel.localPosition = originalPosition;
            pokemonModel.localRotation = originalRotation;
            
            // Do a little wiggle
            for (int i = 0; i < 3; i++)
            {
                pokemonModel.localRotation = originalRotation * Quaternion.Euler(0, 10, 0);
                yield return new WaitForSeconds(0.1f);
                pokemonModel.localRotation = originalRotation * Quaternion.Euler(0, -10, 0);
                yield return new WaitForSeconds(0.1f);
            }
            
            pokemonModel.localRotation = originalRotation;
        }
    }
    
    private void EndBattle()
    {
        UpdateTurnText("Battle Complete");
        
        if (playerHP <= 0)
        {
            StartCoroutine(ShowBattleText($"{enemyPokemon.pokemonName} is victorious!"));
            if (enableVictoryHop)
            {
                StartCoroutine(VictoryJump(enemyPokemon.pokemonName));
            }
        }
        else if (enemyHP <= 0)
        {
            StartCoroutine(ShowBattleText($"{playerPokemon.pokemonName} is victorious!"));
            if (enableVictoryHop)
            {
                StartCoroutine(VictoryJump(playerPokemon.pokemonName));
            }
        }
        
        Debug.Log("🏁 Battle finished!");
    }
    
    // Keep this for backward compatibility
    public void StartBattle()
    {
        // Default to Scyther vs Snorlax if called without parameters
        StartBattleWithPokemon(scytherData, snorlaxData);
    }
    
    // Public method to trigger knockback from anywhere
    public void TriggerKnockback(string pokemonName)
    {
        PokemonData data = GetPokemonDataByName(pokemonName);
        if (data != null)
        {
            ApplyKnockbackToPokemon(pokemonName, data.knockbackDistance);
        }
    }
    
    private PokemonData GetPokemonDataByName(string pokemonName)
    {
        string nameUpper = pokemonName.ToUpper();
        
        if (nameUpper == "SCYTHER") return scytherData;
        if (nameUpper == "SNORLAX") return snorlaxData;
        if (nameUpper == "MEWTWO") return mewtwoData;
        
        return null;
    }
    
    // Public method to manually stop battle music if needed
    public void StopMusic()
    {
        StopBattleMusic();
    }
    
    // Public method to manually play battle music if needed
    public void PlayMusic()
    {
        PlayBattleMusic();
    }
    
    // Public method to get current music volume
    public float GetCurrentMusicVolume()
    {
        return musicVolume;
    }
    
    // Public method to check if music is playing
    public bool IsMusicPlaying()
    {
        return musicAudioSource != null && musicAudioSource.isPlaying;
    }
    
    // Public method to force reset Pokemon appearance
    public void ResetPokemonAppearance(string pokemonName)
    {
        ResetPokemonAppearanceImmediately(pokemonName);
    }
    
    // Public method to start recovery for a Pokemon
    public void StartPokemonRecovery(string pokemonName)
    {
        if (recoveryCoroutines.ContainsKey(pokemonName))
        {
            StopCoroutine(recoveryCoroutines[pokemonName]);
        }
        recoveryCoroutines[pokemonName] = StartCoroutine(RecoverPokemonAppearance(pokemonName));
    }
    
    public void DebugBattleState()
    {
        Debug.Log($"=== BATTLE STATE ===");
        Debug.Log($"State: {currentState}");
        if (playerPokemon != null) Debug.Log($"Player: {playerPokemon.pokemonName} HP: {playerHP}/{playerPokemon.baseHP}");
        if (enemyPokemon != null) Debug.Log($"Enemy: {enemyPokemon.pokemonName} HP: {enemyHP}/{enemyPokemon.baseHP}");
        Debug.Log($"Battle Active: {battleActive}");
        Debug.Log($"Battle Music Playing: {musicAudioSource != null && musicAudioSource.isPlaying}");
        Debug.Log($"Battle Music Volume: {musicVolume}");
        Debug.Log($"Active Recoveries: {recoveryCoroutines.Count}");
    }
}
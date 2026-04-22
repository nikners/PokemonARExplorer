using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ThreePokemonBattleManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text battleText;
    public TMP_Text turnText;
    
    [Header("Pokemon Data")]
    public PokemonData scytherData;
    public PokemonData snorlaxData;
    public PokemonData mewtwoData;
    
    [Header("Battle Settings")]
    public float turnDelay = 2f;
    public float textDisplayTime = 2.5f;
    
    private List<PokemonBattleInstance> pokemonInBattle = new List<PokemonBattleInstance>();
    private int currentTurnIndex = 0;
    private bool battleActive = false;
    
    void Start()
    {
        Debug.Log("Three Pokemon Battle Manager Ready");
    }
    
    public void StartBattle(PokemonData pokemon1, PokemonData pokemon2)
    {
        Debug.Log($"⚔️ Starting battle: {pokemon1.pokemonName} vs {pokemon2.pokemonName}");
        
        // Find HP bars for these Pokemon
        FloatingHPBar[] allHPBars = FindObjectsOfType<FloatingHPBar>();
        
        // Create battle instances
        pokemonInBattle.Clear();
        
        // Pokemon 1 (always player for now)
        FloatingHPBar hpBar1 = FindHPBarForPokemon(pokemon1.pokemonName, allHPBars);
        pokemonInBattle.Add(new PokemonBattleInstance(pokemon1, hpBar1, true));
        
        // Pokemon 2 (enemy)
        FloatingHPBar hpBar2 = FindHPBarForPokemon(pokemon2.pokemonName, allHPBars);
        pokemonInBattle.Add(new PokemonBattleInstance(pokemon2, hpBar2, false));
        
        // Start battle
        battleActive = true;
        currentTurnIndex = 0;
        
        StartCoroutine(BattleLoop());
    }
    
    private FloatingHPBar FindHPBarForPokemon(string pokemonName, FloatingHPBar[] allHPBars)
    {
        foreach (FloatingHPBar hpBar in allHPBars)
        {
            if (hpBar.pokemonData != null && 
                hpBar.pokemonData.pokemonName.ToUpper() == pokemonName.ToUpper())
            {
                return hpBar;
            }
        }
        return null;
    }
    
    private IEnumerator BattleLoop()
    {
        UpdateBattleText($"Battle started! {pokemonInBattle[0].data.pokemonName} vs {pokemonInBattle[1].data.pokemonName}!");
        yield return new WaitForSeconds(2f);
        
        while (battleActive)
        {
            // Get current Pokemon's turn
            PokemonBattleInstance currentPokemon = pokemonInBattle[currentTurnIndex];
            PokemonBattleInstance opponent = pokemonInBattle[(currentTurnIndex + 1) % 2];
            
            // Show turn
            UpdateTurnText($"{currentPokemon.data.pokemonName}'s Turn");
            yield return new WaitForSeconds(1f);
            
            // Attack
            int damage = CalculateDamage(currentPokemon.data, opponent.data);
            opponent.TakeDamage(damage);
            
            UpdateBattleText($"{currentPokemon.data.pokemonName} used {currentPokemon.data.move1}! Dealt {damage} damage!");
            yield return new WaitForSeconds(2f);
            
            // Check if opponent fainted
            if (opponent.IsFainted())
            {
                UpdateBattleText($"{opponent.data.pokemonName} fainted! {currentPokemon.data.pokemonName} wins!");
                battleActive = false;
                yield break;
            }
            
            // Next turn
            currentTurnIndex = (currentTurnIndex + 1) % 2;
            yield return new WaitForSeconds(turnDelay);
        }
    }
    
    private int CalculateDamage(PokemonData attacker, PokemonData defender)
    {
        System.Random rand = new System.Random();
        int baseDamage = rand.Next(attacker.attackPower - 5, attacker.attackPower + 5);
        
        float defenseMultiplier = Mathf.Clamp(1f - (defender.defense / 100f), 0.5f, 1f);
        int finalDamage = Mathf.RoundToInt(baseDamage * defenseMultiplier);
        
        return Mathf.Clamp(finalDamage, 5, 30);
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
        }
    }
}
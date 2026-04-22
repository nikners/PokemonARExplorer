using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class FlexibleBattleManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text battleText;
    public TMP_Text turnText;
    
    [Header("Battle Settings")]
    public float turnDelay = 2f;
    public float textDisplayTime = 2.5f;
    
    private List<BattlePokemon> battlePokemons = new List<BattlePokemon>();
    private int currentTurnIndex = 0;
    private bool battleActive = false;
    
    [System.Serializable]
    public class BattlePokemon
    {
        public PokemonData data;
        public FloatingHPBar hpBar;
        public int currentHP;
        public bool isPlayer;
        
        public BattlePokemon(PokemonData data, FloatingHPBar hpBar, bool isPlayer)
        {
            this.data = data;
            this.hpBar = hpBar;
            this.currentHP = data.baseHP;
            this.isPlayer = isPlayer;
            
            if (hpBar != null)
            {
                hpBar.UpdateHP(currentHP);
            }
        }
        
        public void TakeDamage(int damage)
        {
            currentHP -= damage;
            if (currentHP < 0) currentHP = 0;
            
            if (hpBar != null)
            {
                hpBar.TakeDamage(damage);
            }
        }
        
        public bool IsFainted()
        {
            return currentHP <= 0;
        }
    }
    
    public void StartBattle(PokemonData pokemon1, PokemonData pokemon2)
    {
        Debug.Log($"⚔️ Starting battle: {pokemon1.pokemonName} vs {pokemon2.pokemonName}");
        
        // Find HP bars
        FloatingHPBar[] allHPBars = FindObjectsOfType<FloatingHPBar>();
        
        // Clear previous battle
        battlePokemons.Clear();
        
        // Add first Pokemon (player)
        FloatingHPBar hpBar1 = FindHPBarForPokemon(pokemon1.pokemonName, allHPBars);
        battlePokemons.Add(new BattlePokemon(pokemon1, hpBar1, true));
        
        // Add second Pokemon (enemy)
        FloatingHPBar hpBar2 = FindHPBarForPokemon(pokemon2.pokemonName, allHPBars);
        battlePokemons.Add(new BattlePokemon(pokemon2, hpBar2, false));
        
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
        
        Debug.LogWarning($"Could not find HP bar for {pokemonName}");
        return null;
    }
    
    private IEnumerator BattleLoop()
    {
        UpdateBattleText($"Battle started! {battlePokemons[0].data.pokemonName} vs {battlePokemons[1].data.pokemonName}!");
        yield return new WaitForSeconds(2f);
        
        while (battleActive && battlePokemons.Count >= 2)
        {
            BattlePokemon attacker = battlePokemons[currentTurnIndex];
            BattlePokemon defender = battlePokemons[(currentTurnIndex + 1) % 2];
            
            // Skip if attacker is fainted
            if (attacker.IsFainted())
            {
                currentTurnIndex = (currentTurnIndex + 1) % 2;
                continue;
            }
            
            UpdateTurnText($"{attacker.data.pokemonName}'s Turn");
            yield return new WaitForSeconds(1f);
            
            // Attack
            int damage = CalculateDamage(attacker.data, defender.data);
            defender.TakeDamage(damage);
            
            UpdateBattleText($"{attacker.data.pokemonName} used {attacker.data.move1}!");
            yield return new WaitForSeconds(1f);
            UpdateBattleText($"Dealt {damage} damage to {defender.data.pokemonName}!");
            yield return new WaitForSeconds(1.5f);
            
            // Check if defender fainted
            if (defender.IsFainted())
            {
                UpdateBattleText($"{defender.data.pokemonName} fainted!");
                UpdateBattleText($"{attacker.data.pokemonName} wins!");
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
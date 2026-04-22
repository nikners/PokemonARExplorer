using UnityEngine;

[System.Serializable]
public class PokemonBattleInstance
{
    public PokemonData data;
    public FloatingHPBar hpBar;
    public int currentHP;
    public bool isPlayer;
    public string targetName;
    
    public PokemonBattleInstance(PokemonData data, FloatingHPBar hpBar, bool isPlayer)
    {
        this.data = data;
        this.hpBar = hpBar;
        this.currentHP = data.baseHP;
        this.isPlayer = isPlayer;
        this.targetName = $"ImageTarget_{data.pokemonName}";
        
        // Update HP bar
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
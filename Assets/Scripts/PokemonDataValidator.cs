using UnityEngine;

public class PokemonDataValidator : MonoBehaviour
{
    public PokemonData scytherData;
    public PokemonData snorlaxData;
    
    void Start()
    {
        Debug.Log("=== VALIDATING POKEMON DATA ===");
        
        ValidatePokemon(scytherData, "Scyther");
        ValidatePokemon(snorlaxData, "Snorlax");
    }
    
    void ValidatePokemon(PokemonData data, string expectedName)
    {
        if (data == null)
        {
            Debug.LogError($"❌ {expectedName} data is null!");
            return;
        }
        
        Debug.Log($"✅ {data.pokemonName} Data:");
        Debug.Log($"   HP: {data.baseHP}");
        Debug.Log($"   Attack: {data.attackPower}");
        Debug.Log($"   Defense: {data.defense}");
        Debug.Log($"   Moves: {data.move1} ({data.move1Damage}), {data.move2} ({data.move2Damage}), {data.move3} ({data.move3Damage}), {data.move4} ({data.move4Damage})");
        
        if (data.pokemonName != expectedName)
        {
            Debug.LogWarning($"⚠️  Expected {expectedName} but got {data.pokemonName}");
        }
    }
}
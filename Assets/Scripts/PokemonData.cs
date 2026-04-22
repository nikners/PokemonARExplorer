using UnityEngine;

[CreateAssetMenu(fileName = "PokemonData", menuName = "Pokemon/Pokemon Data")]
public class PokemonData : ScriptableObject
{
    public string pokemonName;
    
    [TextArea(3, 5)]
    public string originsInfo;
    
    [TextArea(3, 5)]
    public string typesInfo;
    
    // Array of quiz questions
    public QuizQuestion[] quizQuestions;
    
    // ===== BATTLE STATS =====
    [Header("Battle Stats")]
    public int baseHP = 100;
    public int attackPower = 20;
    public int defense = 10;
    
    [Header("Knockback Settings")]
    public float knockbackDistance = 0.5f;
    public float knockbackDuration = 0.3f;
    public float returnDuration = 0.2f;
    
    [Header("Move Names")]
    public string move1 = "Tackle";
    public string move2 = "Quick Attack";
    public string move3 = "Power Move";
    public string move4 = "Special";
    
    [Header("Move Damages")]
    public int move1Damage = 15;
    public int move2Damage = 20;
    public int move3Damage = 30;
    public int move4Damage = 25;
    
    [Header("Move Types")]
    public string move1Type = "Normal";
    public string move2Type = "Normal";
    public string move3Type = "Normal";
    public string move4Type = "Normal";
    
    // You can also add more stats if needed:
    [Header("Additional Stats")]
    public int speed = 50; // For turn order
    public string pokemonType = "Normal"; // Primary type
}

[System.Serializable]
public class QuizQuestion
{
    [TextArea(3, 5)]
    public string question;
    public string[] options;
    public int correctAnswerIndex;
}
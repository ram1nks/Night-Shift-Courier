using UnityEngine;

public class CharacterStats
{
    private const float MinMoveSpeed = 0.1f;

    private string characterName;
    private float moveSpeed;
    private float maxHealth;

    public string CharacterName => characterName;
    public float MaxHealth => maxHealth;

    public float MoveSpeed
    {
        get { return moveSpeed; }
        private set { moveSpeed = Mathf.Max(value, MinMoveSpeed); }
    }

    public CharacterStats(string characterName, float moveSpeed, float maxHealth)
    {
        this.characterName = characterName;
        this.maxHealth = maxHealth;
        MoveSpeed = moveSpeed;
    }
}

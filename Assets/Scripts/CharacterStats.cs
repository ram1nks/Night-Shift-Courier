public class CharacterStats
{
    private string characterName;
    private float moveSpeed;
    private float maxHealth;

    public string CharacterName => characterName;
    public float MoveSpeed => moveSpeed;
    public float MaxHealth => maxHealth;

    public CharacterStats(string characterName, float moveSpeed, float maxHealth)
    {
        this.characterName = characterName;
        this.moveSpeed = moveSpeed;
        this.maxHealth = maxHealth;
    }
}
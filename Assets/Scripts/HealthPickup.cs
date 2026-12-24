public class HealthPickup : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.ModifyHealth(amount);
    }
}

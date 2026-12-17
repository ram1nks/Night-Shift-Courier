public class HealthPickup : Interactable
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.ModifyHealth(amount);
    }
}

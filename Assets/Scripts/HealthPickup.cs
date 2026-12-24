public class HealthPickup : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.ModifyHealth(amount);
    }

    public override void ResetState()
    {
        gameObject.SetActive(true);
    }
}

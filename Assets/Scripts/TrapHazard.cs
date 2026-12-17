public class TrapHazard : Interactable
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.ModifyHealth(-amount);
    }
}

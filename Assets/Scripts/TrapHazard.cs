public class TrapHazard : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.ModifyHealth(-amount);
    }
}

using UnityEngine;

public class DeliveryZone : Interactable
{
    [SerializeField] private bool isDelivered;

    protected override void Apply(PlayerController player)
    {
        if (!isDelivered)
        {
            isDelivered = true;
            Debug.Log("Delivery Complete! Night shift finished!");
            player.CompleteDelivery();
        }
    }

    public override void ResetState()
    {
        isDelivered = false;
    }
}

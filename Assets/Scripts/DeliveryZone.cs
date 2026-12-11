using UnityEngine;

public class DeliveryZone : MonoBehaviour
{
    [SerializeField] private bool isDelivered;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null && player.IsAlive && !isDelivered)
        {
            isDelivered = true;
            Debug.Log("Delivery Complete! Night shift finished!");
            player.CompleteDelivery();
        }
    }
}

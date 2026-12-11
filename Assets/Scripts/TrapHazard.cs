using UnityEngine;

public class TrapHazard : MonoBehaviour
{
    [SerializeField] private float damageAmount = 20f;

    private void OnCollisionEnter(Collision collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        if (player != null)
        {
            player.ModifyHealth(-damageAmount);
        }
    }
}
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] protected float amount;
    [SerializeField] protected bool destroyOnUse;

    private void OnTriggerEnter(Collider other)
    {
        HandleTouch(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleTouch(collision.gameObject);
    }

    private void HandleTouch(GameObject hitObject)
    {
        PlayerController player = hitObject.GetComponent<PlayerController>();

        if (player != null && player.IsAlive)
        {
            Apply(player);

            if (destroyOnUse)
            {
                Destroy(gameObject);
            }
        }
    }

    protected virtual void Apply(PlayerController player)
    {
        Debug.Log($"{gameObject.name} interacted with the player.");
    }
}

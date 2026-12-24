using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Interactable[] interactables;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            RestartShift();
        }
    }

    private void RestartShift()
    {
        player.ResetState();

        foreach (Interactable interactable in interactables)
        {
            interactable.ResetState();
        }

        Debug.Log("Shift restarted.");
    }
}

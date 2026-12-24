using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Interactable[] interactables;
    [SerializeField] private HudView hud;
    [SerializeField] private float shiftDuration = 80f;

    private ShiftTimer timer;
    private bool isShiftOver;

    private void Start()
    {
        timer = new ShiftTimer(shiftDuration);
        hud.HideEndScreen();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            RestartShift();
        }

        if (!isShiftOver)
        {
            UpdateShift();
        }

        hud.ShowStatus(player.Health / player.MaxHealth, timer.RemainingTime);
    }

    private void UpdateShift()
    {
        if (player.HasDelivered)
        {
            EndShift("Delivered");
            return;
        }

        if (!player.IsAlive)
        {
            EndShift("Collapsed");
            return;
        }

        timer.Tick(Time.deltaTime);

        if (timer.IsExpired)
        {
            EndShift("Time's up");
        }
    }

    private void EndShift(string title)
    {
        isShiftOver = true;
        player.StopShift();
        hud.ShowEndScreen(title);
        Debug.Log($"Shift over: {title}");
    }

    private void RestartShift()
    {
        player.ResetState();

        foreach (Interactable interactable in interactables)
        {
            interactable.ResetState();
        }

        timer.ResetState();
        hud.HideEndScreen();
        isShiftOver = false;

        Debug.Log("Shift restarted.");
    }
}

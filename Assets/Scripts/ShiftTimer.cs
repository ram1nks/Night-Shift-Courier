using UnityEngine;

public class ShiftTimer : IResettable
{
    private float duration;
    private float remainingTime;

    public float RemainingTime
    {
        get { return remainingTime; }
        private set { remainingTime = Mathf.Clamp(value, 0f, duration); }
    }

    public bool IsExpired => remainingTime <= 0f;

    public ShiftTimer(float duration)
    {
        this.duration = Mathf.Max(duration, 1f);
        ResetState();
    }

    public void Tick(float elapsedTime)
    {
        RemainingTime -= elapsedTime;
    }

    public void ResetState()
    {
        RemainingTime = duration;
    }
}

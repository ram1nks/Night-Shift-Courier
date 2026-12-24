using UnityEngine;

public class MovingHazard : TrapHazard
{
    [SerializeField] private Vector3 pointA;
    [SerializeField] private Vector3 pointB;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float startProgress;
    [SerializeField] private float pushDistance = 1.5f;
    [SerializeField] private float invulnerableTime = 1f;

    private Rigidbody body;
    private float progress;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        ResetState();
    }

    private void FixedUpdate()
    {
        progress += moveSpeed * Time.fixedDeltaTime / Vector3.Distance(pointA, pointB);
        body.MovePosition(PositionAt(progress));
    }

    protected override void Apply(PlayerController player)
    {
        if (player.IsInvulnerable)
        {
            return;
        }

        base.Apply(player);
        player.Stagger(pushDistance, invulnerableTime);
    }

    public override void ResetState()
    {
        progress = startProgress;
        body.position = PositionAt(progress);
        transform.position = PositionAt(progress);
    }

    private Vector3 PositionAt(float travelled)
    {
        return Vector3.Lerp(pointA, pointB, Mathf.PingPong(travelled, 1f));
    }
}

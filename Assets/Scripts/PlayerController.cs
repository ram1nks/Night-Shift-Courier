using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, IResettable
{
    [SerializeField] private float rotationSpeed = 120f;
    [SerializeField] private Animator animator;

    private CharacterStats stats;
    private float currentHealth;
    private bool hasDelivered;
    private Rigidbody body;
    private Vector3 startPosition;
    private Quaternion startRotation;

    public float Health
    {
        get { return currentHealth; }
        set { currentHealth = Mathf.Clamp(value, 0f, stats.MaxHealth); }
    }

    public bool IsAlive => currentHealth > 0;

    private void Start()
    {
        stats = new CharacterStats("Night Courier", 6f, 100f);
        Health = stats.MaxHealth;
        body = GetComponent<Rigidbody>();
        startPosition = transform.position;
        startRotation = transform.rotation;

        Debug.Log($"{stats.CharacterName} starts the shift with {Health}/{stats.MaxHealth} health.");
    }

    private void Update()
    {
        if (!IsAlive || hasDelivered)
        {
            return;
        }

        Move();
    }

    private void Move()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        float forwardInput = 0f;
        float turnInput = 0f;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) forwardInput += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) forwardInput -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) turnInput += 1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) turnInput -= 1f;

        transform.Rotate(Vector3.up * turnInput * rotationSpeed * Time.deltaTime);
        transform.Translate(Vector3.forward * forwardInput * stats.MoveSpeed * Time.deltaTime);

        animator.SetBool("IsMoving", forwardInput != 0f);
    }

    public void ModifyHealth(float amount)
    {
        if (!IsAlive)
        {
            return;
        }

        Health += amount;

        string change = amount < 0 ? $"took {-amount} damage" : $"healed {amount}";
        Debug.Log($"{stats.CharacterName} {change}. Health: {Health}/{stats.MaxHealth}");

        if (!IsAlive)
        {
            Debug.Log($"{stats.CharacterName} has collapsed!");
            Collapse();
        }
    }

    public void CompleteDelivery()
    {
        hasDelivered = true;

        if (animator != null)
        {
            animator.SetBool("IsMoving", false);
        }
    }

    public void ResetState()
    {
        Health = stats.MaxHealth;
        hasDelivered = false;

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = startPosition;
        body.rotation = startRotation;
        transform.SetPositionAndRotation(startPosition, startRotation);

        if (animator != null)
        {
            animator.enabled = true;
            animator.Rebind();
            animator.SetBool("IsMoving", false);
        }
    }

    private void Collapse()
    {
        if (animator != null) animator.enabled = false;

        transform.Rotate(-90f, 0f, 0f);
    }
}
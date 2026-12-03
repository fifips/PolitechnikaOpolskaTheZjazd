using UnityEngine;

public class CarControls : MonoBehaviour
{
    // Ustawiane przez ParkingTransition po zaparkowaniu.
    public bool CanControl { get; set; } = true;

    [Header("Movement")]
    public float acceleration = 5f;
    public float maxSpeed = 8f;
    public float braking = 8f;
    public float turnSpeed = 80f;

    [Header("Skręcanie")]
    [Range(0f, 1f)]
    public float lowSpeedTurnMultiplier = 0.25f;

    private Rigidbody2D rb;
    private float currentSpeed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!CanControl)
            return;
        float moveInput = Input.GetAxisRaw("Vertical");
        float turnInput = Input.GetAxisRaw("Horizontal");

        // Przyspieszanie i cofanie
        if (moveInput != 0)
        {
            currentSpeed += moveInput * acceleration * Time.fixedDeltaTime;
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(
                currentSpeed, 0,
                braking * Time.fixedDeltaTime
            );
        }

        currentSpeed = Mathf.Clamp(
            currentSpeed, -maxSpeed * 0.5f, maxSpeed
        );

        // Ruch samochodu
        rb.linearVelocity = transform.up * currentSpeed;

        // Skręcanie zależne od prędkości
        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            float direction = currentSpeed >= 0 ? 1 : -1;

            float speedFactor = Mathf.Clamp01(
                Mathf.Abs(currentSpeed) / (maxSpeed * 0.5f)
            );

            float steeringMultiplier = Mathf.Lerp(
                lowSpeedTurnMultiplier,
                1f,
                speedFactor
            );

            float rotation = -turnInput * turnSpeed *
                             steeringMultiplier *
                             direction *
                             Time.fixedDeltaTime;

            rb.MoveRotation(rb.rotation + rotation);
        }

    }
    // Metoda do natychmiastowego zatrzymania samochodu, np. w przypadku kolizji.
    public void StopImmediately()
    {
        currentSpeed = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

}


using UnityEngine;

public class Fish : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float minSpeed = 1.5f;
    [SerializeField] private float maxSpeed = 3.5f;
    [SerializeField, Range(0f, 45f)] private float maxVerticalAngle = 15f;

    [Header("Direction Changes")]
    [SerializeField] private float minChangeTime = 1.5f;
    [SerializeField] private float maxChangeTime = 4f;
    [SerializeField] private float maxDirectionChange = 10f;

    [SerializeField] private float minHorizontalChangeTime = 7f;
    [SerializeField] private float maxHorizontalChangeTime = 15f;

    [Header("Spawn Zone")]
    [SerializeField] private float verticalZoneHalfHeight = 0.8f;

    private BoxCollider2D waterBounds;
    private FishData fishData;

    public FishData Data => fishData;

    private float minY;
    private float maxY;

    private float currentSpeed;
    private Vector2 direction;

    private float directionChangeTimer;
    private float horizontalChangeTimer;

    private bool initialized;

    public void Initialize(BoxCollider2D bounds, FishData data)
    {
        waterBounds = bounds;
        fishData = data;

        Bounds water = waterBounds.bounds;

        float spawnY = transform.position.y;
        float halfHeight = transform.lossyScale.y / 2f;

        minY = Mathf.Max(
            water.min.y + halfHeight,
            spawnY - verticalZoneHalfHeight
        );

        maxY = Mathf.Min(
            water.max.y - halfHeight,
            spawnY + verticalZoneHalfHeight
        );

        currentSpeed = Random.Range(minSpeed, maxSpeed);

        ChooseDirection();
        ResetDirectionTimer();
        ResetHorizontalTimer();

        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
            return;

        UpdateDirection();
        UpdateHorizontalDirection();
        Move();
    }

    private void UpdateDirection()
    {
        directionChangeTimer -= Time.deltaTime;

        if (directionChangeTimer <= 0f)
        {
            float change = Random.Range(
                -maxDirectionChange,
                maxDirectionChange
            );

            direction = Quaternion.Euler(0f, 0f, change) * direction;

            float horizontalSign = Mathf.Sign(direction.x);

            float angle = Mathf.Atan2(
                direction.y,
                Mathf.Abs(direction.x)
            ) * Mathf.Rad2Deg;

            angle = Mathf.Clamp(
                angle,
                -maxVerticalAngle,
                maxVerticalAngle
            );

            float radians = angle * Mathf.Deg2Rad;

            direction = new Vector2(
                Mathf.Cos(radians) * horizontalSign,
                Mathf.Sin(radians)
            ).normalized;

            ResetDirectionTimer();
        }
    }

    private void UpdateHorizontalDirection()
    {
        horizontalChangeTimer -= Time.deltaTime;

        if (horizontalChangeTimer <= 0f)
        {
            direction.x *= -1f;
            ResetHorizontalTimer();
        }
    }

    private void ResetDirectionTimer()
    {
        directionChangeTimer = Random.Range(
            minChangeTime,
            maxChangeTime
        );
    }

    private void ResetHorizontalTimer()
    {
        horizontalChangeTimer = Random.Range(
            minHorizontalChangeTime,
            maxHorizontalChangeTime
        );
    }

    private void Move()
    {
        Vector2 position = transform.position;

        position += direction * currentSpeed * Time.deltaTime;

        Bounds bounds = waterBounds.bounds;

        float halfWidth = transform.lossyScale.x / 2f;
        float halfHeight = transform.lossyScale.y / 2f;

        float minX = bounds.min.x + halfWidth;
        float maxX = bounds.max.x - halfWidth;

        if (position.x < minX)
        {
            position.x = minX;
            direction.x = Mathf.Abs(direction.x);
        }
        else if (position.x > maxX)
        {
            position.x = maxX;
            direction.x = -Mathf.Abs(direction.x);
        }

        if (position.y < minY)
        {
            position.y = minY;
            direction.y = Mathf.Abs(direction.y);
        }
        else if (position.y > maxY)
        {
            position.y = maxY;
            direction.y = -Mathf.Abs(direction.y);
        }

        transform.position = position;
    }

    private void ChooseDirection()
    {
        float angle = Random.Range(
            -maxVerticalAngle,
            maxVerticalAngle
        );

        float horizontalDirection = Random.value < 0.5f ? -1f : 1f;

        float radians = angle * Mathf.Deg2Rad;

        direction = new Vector2(
            Mathf.Cos(radians) * horizontalDirection,
            Mathf.Sin(radians)
        );
    }
}

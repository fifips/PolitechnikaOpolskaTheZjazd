
using UnityEngine;

public class FishingController : MonoBehaviour
{
    private enum FishingState
    {
        Ready,
        Charging,
        Casting,
        Waiting,
        Retrieving
    }

    [Header("References")]
    [SerializeField] private FishingHook fishingHook;
    [SerializeField] private BoxCollider2D waterBounds;

    [Header("Casting")]
    [SerializeField] private float maxChargeTime = 2f;
    [SerializeField, Range(0f, 1f)] private float minCastDistance = 0.15f;

    private FishingState currentState = FishingState.Ready;
    private float chargeTimer;

    private void Update()
    {
        switch (currentState)
        {
            case FishingState.Ready:
            case FishingState.Charging:
                HandleCharging();
                break;

            case FishingState.Casting:
                if (!fishingHook.IsBusy)
                {
                    currentState = FishingState.Waiting;
                }
                break;

            case FishingState.Waiting:
                HandleRetrieving();
                break;

            case FishingState.Retrieving:
                if (!fishingHook.IsBusy)
                {
                    currentState = FishingState.Ready;
                }
                break;
        }
    }

    private void HandleCharging()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            chargeTimer = 0f;
            currentState = FishingState.Charging;
        }

        if (currentState != FishingState.Charging)
            return;

        if (Input.GetKey(KeyCode.Space))
        {
            chargeTimer += Time.deltaTime;
            chargeTimer = Mathf.Clamp(
                chargeTimer,
                0f,
                maxChargeTime
            );
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            CastHook();
        }
    }

    private void CastHook()
    {
        float chargePercent = chargeTimer / maxChargeTime;

        Bounds bounds = waterBounds.bounds;

        float minX = bounds.min.x + bounds.size.x * minCastDistance;
        float maxX = bounds.max.x;

        float targetX = Mathf.Lerp(
            minX,
            maxX,
            chargePercent
        );

        currentState = FishingState.Casting;

        fishingHook.Cast(targetX, bounds.min.y);
    }

    private void HandleRetrieving()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentState = FishingState.Retrieving;
            fishingHook.Retrieve();
        }
    }
}

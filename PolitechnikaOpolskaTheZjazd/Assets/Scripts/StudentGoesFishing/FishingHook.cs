
using System.Collections.Generic;
using UnityEngine;

public class FishingHook : MonoBehaviour
{
    private enum HookState
    {
        Idle,
        Casting,
        Falling,
        Retrieving,
        AtBottom
    }

    [Header("Movement")]
    [SerializeField] private float castDuration = 1f;
    [SerializeField] private float fallSpeed = 3f;
    [SerializeField] private float retrieveSpeed = 5f;
    [SerializeField] private float arcHeight = 2f;

    [Header("Fishing")]
    [SerializeField] private float catchRadius = 0.8f;

    [Header("Rod Quality")]
    [SerializeField, Range(1, 4)]
    private int rodQuality = 4;

    [SerializeField, Range(0f, 1f)]
    private float minCatchChance = 0.2f;

    private HookState currentState = HookState.Idle;

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private Vector3 castStartPosition;
    private Vector3 castTargetPosition;

    private float castTimer;

    private FishData caughtFish;

    private HashSet<Fish> attemptedFish = new HashSet<Fish>();

    public bool IsCasting => currentState == HookState.Casting;
    public bool IsCycleComplete => currentState == HookState.Idle;

    private void Awake()
    {
        startPosition = transform.position;
    }

    public void Cast(float targetX, float bottomY)
    {
        if (currentState != HookState.Idle)
            return;

        caughtFish = null;
        attemptedFish.Clear();

        float halfHeight = transform.lossyScale.y / 2f;

        targetPosition = new Vector3(
            targetX,
            bottomY + halfHeight,
            startPosition.z
        );

        castStartPosition = transform.position;

        castTargetPosition = new Vector3(
            targetX,
            startPosition.y,
            startPosition.z
        );

        castTimer = 0f;
        currentState = HookState.Casting;
    }

    public void SetRetrieving(bool retrieving)
    {
        if (currentState == HookState.Idle ||
            currentState == HookState.Casting)
            return;

        if (retrieving)
        {
            currentState = HookState.Retrieving;
        }
        else if (currentState == HookState.Retrieving)
        {
            currentState = HookState.Falling;
        }
    }

    private void Update()
    {
        switch (currentState)
        {
            case HookState.Casting:
                UpdateCasting();
                break;

            case HookState.Falling:
                UpdateFalling();
                break;

            case HookState.Retrieving:
                UpdateRetrieving();
                break;
        }
    }

    private void UpdateCasting()
    {
        castTimer += Time.deltaTime;

        float t = Mathf.Clamp01(castTimer / castDuration);

        Vector3 position = Vector3.Lerp(
            castStartPosition,
            castTargetPosition,
            t
        );

        position.y += Mathf.Sin(t * Mathf.PI) * arcHeight;

        transform.position = position;

        if (t >= 1f)
        {
            transform.position = castTargetPosition;
            currentState = HookState.Falling;
        }
    }

    private void UpdateFalling()
    {
        Vector3 position = transform.position;

        position.y = Mathf.MoveTowards(
            position.y,
            targetPosition.y,
            fallSpeed * Time.deltaTime
        );

        transform.position = position;

        if (Mathf.Approximately(position.y, targetPosition.y))
        {
            currentState = HookState.AtBottom;
        }
    }

    private void UpdateRetrieving()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            startPosition,
            retrieveSpeed * Time.deltaTime
        );

        TryCatchFish();

        if (Vector3.Distance(transform.position, startPosition) < 0.01f)
        {
            transform.position = startPosition;

            ShowCatchResult();

            currentState = HookState.Idle;
        }
    }

    private void TryCatchFish()
    {
        // Jedna złowiona ryba na jeden cykl.
        if (caughtFish != null)
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            catchRadius
        );

        foreach (Collider2D hit in hits)
        {
            Fish fish = hit.GetComponentInParent<Fish>();

            if (fish == null)
                continue;

            // Nie próbujemy ponownie złowić tej samej ryby.
            if (attemptedFish.Contains(fish))
                continue;

            attemptedFish.Add(fish);

            // Obliczanie szansy na złowienie.
            float catchChance = (rodQuality / 4f) *
                Mathf.Pow(0.85f, fish.Data.size);

            catchChance = Mathf.Clamp(
                catchChance,
                minCatchChance,
                1f
            );

            float roll = Random.value;

            Debug.Log(
                $"Próba złowienia: {fish.Data.fishName} | " +
                $"Szansa: {catchChance * 100f:F1}% | " +
                $"Wynik: {roll * 100f:F1}%"
            );

            if (roll <= catchChance)
            {
                caughtFish = fish.Data;

                Debug.Log($"Udało się złowić: {caughtFish.fishName}!");

                Destroy(fish.gameObject);
                return;
            }

            Debug.Log($"Ryba uciekła: {fish.Data.fishName}");
        }
    }

    private void ShowCatchResult()
    {
        if (caughtFish != null)
        {
            Debug.Log(
                $"Koniec łowienia! " +
                $"Gatunek: {caughtFish.fishName}, " +
                $"rozmiar: {caughtFish.size}/10"
            );
        }
        else
        {
            Debug.Log("Koniec łowienia. Tym razem bez ryby.");
        }
    }
}

using System.Collections;
using UnityEngine;

public class FishingHook : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float castDuration = 1f;
    [SerializeField] private float fallSpeed = 3f;
    [SerializeField] private float retrieveSpeed = 5f;
    [SerializeField] private float arcHeight = 2f;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    private bool isBusy;

    public bool IsBusy => isBusy;

    private void Start()
    {
        startPosition = transform.position;
    }

    public void Cast(float targetX, float bottomY)
    {
        if (isBusy)
            return;

        targetPosition = new Vector3(targetX, bottomY, transform.position.z);

        StartCoroutine(CastRoutine());
    }

    private IEnumerator CastRoutine()
    {
        isBusy = true;

        Vector3 from = startPosition;
        Vector3 to = new Vector3(
            targetPosition.x,
            startPosition.y,
            startPosition.z
        );

        float elapsed = 0f;

        while (elapsed < castDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / castDuration);

            Vector3 position = Vector3.Lerp(from, to, t);

            position.y += Mathf.Sin(t * Mathf.PI) * arcHeight;

            transform.position = position;

            yield return null;
        }

        transform.position = to;

        while (transform.position.y > targetPosition.y)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;

        isBusy = false;
    }

    public void Retrieve()
    {
        if (isBusy)
            return;

        StartCoroutine(RetrieveRoutine());
    }

    private IEnumerator RetrieveRoutine()
    {
        isBusy = true;

        while (Vector3.Distance(transform.position, startPosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                startPosition,
                retrieveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = startPosition;

        isBusy = false;
    }
}

using System.Collections;
using UnityEngine;

public class IntroSequence : MonoBehaviour
{
    [Header("Obiekty")]
    public CarControls carControls;
    public Rigidbody2D carRigidbody;

    [Header("Parametry intro")]
    public float driveDistance = 8f;
    public float introSpeed = 4f;

    private void Start()
    {
        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        // Blokujemy sterowanie gracza
        carControls.canControl = false;

        // Automatyczna jazda do przodu
        float distanceTravelled = 0f;

        while (distanceTravelled < driveDistance)
        {
            float distance = introSpeed * Time.fixedDeltaTime;

            carRigidbody.linearVelocity =
                carControls.transform.up * introSpeed;

            distanceTravelled += distance;

            yield return new WaitForFixedUpdate();
        }

        // Zatrzymanie samochodu
        carControls.StopImmediately();

        // Przekazanie sterowania graczowi
        carControls.canControl = true;
    }
}

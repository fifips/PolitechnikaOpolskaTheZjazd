using System.Collections.Generic;

using UnityEngine;

public class ParkingTransition : MonoBehaviour
{
    [Header("Samochód")]
    [SerializeField] private CarControls carControls;
    [SerializeField] private Rigidbody2D carRigidbody;

    [Header("Gracz")]
    [SerializeField] private GameObject player;
    [SerializeField] private PlayerControls playerControls;

    [Header("Kamera")]
    [SerializeField] private CameraFollow cameraFollow;

    [Header("Pozycja gracza")]
    [SerializeField] private Vector2 playerOffset = new Vector2(1.5f, 0f);

    private bool transitionCompleted = false;

    public void OnParkingCompleted()
    {
        if (transitionCompleted)
            return;

        transitionCompleted = true;

        // 1. Wy³¹czenie sterowania samochodem
        //carControls.StopImmediately();
        carControls.canControl = false;

        // Zamro¿enie samochodu
        carRigidbody.linearVelocity = Vector2.zero;
        carRigidbody.angularVelocity = 0f;

        carRigidbody.bodyType = RigidbodyType2D.Static;

        // 2. Od³¹czenie gracza od samochodu,
        // jeœli by³ jego dzieckiem
        player.transform.SetParent(null, true);

        // 3. Ustawienie gracza obok samochodu
        player.transform.position =
            carControls.transform.position +
            carControls.transform.right * playerOffset.x +
            carControls.transform.up * playerOffset.y;

        // 4. Aktywacja gracza
        player.SetActive(true);

        // 5. Wyzerowanie fizyki gracza
        Rigidbody2D playerRigidbody = player.GetComponent<Rigidbody2D>();

        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector2.zero;
            playerRigidbody.angularVelocity = 0f;
        }

        // 6. W³¹czenie sterowania postaci¹
        playerControls.enabled = true;

        // 7. Przeniesienie kamery na gracza
        cameraFollow.target = player.transform;

        Debug.Log("Prze³¹czono sterowanie na gracza.");
    }
}

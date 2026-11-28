
using UnityEngine;

public class ParkingTransition : MonoBehaviour
{
    [Header("Obiekty")]
    [SerializeField] private CarControls carControls;
    [SerializeField] private GameObject player;
    [SerializeField] private PlayerControls playerControls;
    [SerializeField] private CameraFollowCar cameraFollow;

    [Header("Pozycja gracza wzglêdem samochodu")]
    [SerializeField] private Vector2 playerOffset = new Vector2(1.5f, 0f);

    private bool transitionCompleted = false;

    void Start()
    {
        if (player != null)
            player.SetActive(false);
    }

    public void OnParkingCompleted()
    {
        if (transitionCompleted)
            return;

        transitionCompleted = true;

        // Zatrzymanie samochodu
        carControls.StopImmediately();
        carControls.canControl = false;

        // Ustawienie pozycji gracza obok samochodu
        Vector3 spawnPosition = transform.TransformPoint(
            new Vector3(playerOffset.x, playerOffset.y, 0f)
        );

        player.transform.position = spawnPosition;

        // Wyzerowanie prêdkoœci gracza
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();

        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
        }

        // Aktywacja postaci i jej sterowania
        player.SetActive(true);
        playerControls.enabled = true;

        // Prze³¹czenie kamery
        cameraFollow.target = player.transform;

        Debug.Log("Prze³¹czono sterowanie na gracza.");
    }
}

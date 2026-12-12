
using System.Collections;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject fishPrefab;
    [SerializeField] private BoxCollider2D waterBounds;
    [SerializeField] private Transform fishContainer;

    [Header("Fish Types")]
    [SerializeField] private FishData[] fishTypes;

    [Header("Spawn Settings")]
    [SerializeField] private int maxFish = 15;
    [SerializeField] private float minSpawnInterval = 2f;
    [SerializeField] private float maxSpawnInterval = 5f;

    private void Start()
    {
        StartCoroutine(SpawnFishRoutine());
    }

    private IEnumerator SpawnFishRoutine()
    {
        while (true)
        {
            if (fishContainer.childCount < maxFish)
            {
                SpawnFish();
            }

            float waitTime = Random.Range(
                minSpawnInterval,
                maxSpawnInterval
            );

            yield return new WaitForSeconds(waitTime);
        }
    }

    private void SpawnFish()
    {
        Bounds bounds = waterBounds.bounds;

        // Losowanie gatunku
        FishData selectedFish = fishTypes[
            Random.Range(0, fishTypes.Length)
        ];

        // Rozmiar ryby
        float halfWidth = fishPrefab.transform.localScale.x / 2f;
        float halfHeight = fishPrefab.transform.localScale.y / 2f;

        // Losowanie pozycji poziomej
        float x = Random.Range(
            bounds.min.x + halfWidth,
            bounds.max.x - halfWidth
        );

        // Głębokość liczona od powierzchni wody
        float minY = bounds.max.y - selectedFish.maxDepth;
        float maxY = bounds.max.y - selectedFish.minDepth;

        // Uwzględnienie granic zbiornika
        minY = Mathf.Max(minY, bounds.min.y + halfHeight);
        maxY = Mathf.Min(maxY, bounds.max.y - halfHeight);

        if (minY > maxY)
        {
            Debug.LogWarning(
                $"Nie można wygenerować ryby: {selectedFish.fishName}. " +
                "Zakres głębokości wykracza poza granice wody."
            );
            return;
        }

        float y = Random.Range(minY, maxY);

        Vector3 spawnPosition = new Vector3(x, y, 0f);

        GameObject newFish = Instantiate(
            fishPrefab,
            spawnPosition,
            Quaternion.identity,
            fishContainer
        );

        Fish fish = newFish.GetComponent<Fish>();

        fish.Initialize(waterBounds, selectedFish);
    }
}

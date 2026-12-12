
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class FishingLine : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform rod;
    [SerializeField] private Transform hook;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
    }

    private void LateUpdate()
    {
        if (rod == null || hook == null)
            return;

        lineRenderer.SetPosition(0, rod.position);
        lineRenderer.SetPosition(1, hook.position);
    }
}

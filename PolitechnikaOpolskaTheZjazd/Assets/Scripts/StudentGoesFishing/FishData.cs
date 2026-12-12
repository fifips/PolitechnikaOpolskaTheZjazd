using UnityEngine;

[CreateAssetMenu(fileName = "NewFishData", menuName = "Fishing/Fish Data")]
public class FishData : ScriptableObject
{
    [Header("Basic Information")]
    public string fishName;

    [Header("Fish Properties")]
    [Range(1, 10)]
    public int size;

    [Header("Spawn Depth")]
    public float minDepth;
    public float maxDepth;
}

using UnityEngine;

public class TargetSpawnTest : MonoBehaviour
{
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private Transform spawnPoint;

    private void Start()
    {
        if (targetPrefab == null || spawnPoint == null)
        {
            Debug.LogError("Assigne le prefab et le point d’apparition.", this);
            return;
        }

        Instantiate(targetPrefab, spawnPoint.position, targetPrefab.transform.rotation);
    }
}
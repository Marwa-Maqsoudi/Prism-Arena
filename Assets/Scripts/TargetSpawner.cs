using System.Collections;
using System.Linq;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private GameObject movingTargetPrefab;
    [SerializeField] private GameObject armoredTargetPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private RoundTimer roundTimer;

    [SerializeField, Min(0.1f)] private float firstTargetSeconds = 4f;
    [SerializeField, Min(0.1f)] private float minimumTargetSeconds = 1.5f;
    [SerializeField, Min(0f)] private float speedUpPerWave = 0.5f;
    [SerializeField, Min(0f)] private float wavePauseSeconds = 1f;
    [SerializeField, Min(0f)] private float delayAfterKillSeconds = 0.35f;

    private GameObject activeTarget;
    private Coroutine spawnRoutine;
    private int lastSpawnIndex = -1;

    private void OnEnable()
    {
        Target.Destroyed += OnTargetDestroyed;
    }

    private void OnDisable()
    {
        Target.Destroyed -= OnTargetDestroyed;
    }

    private void Start()
    {
        ResetTargets();
    }

    public void ResetTargets()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
        }

        RemoveActiveTarget();
        spawnRoutine = StartCoroutine(SpawnWaves());
    }

    private IEnumerator SpawnWaves()
    {
        yield return null;

        int waveNumber = 1;

        while (roundTimer.IsRunning)
        {
            float targetSeconds = Mathf.Max(
                minimumTargetSeconds,
                firstTargetSeconds - (waveNumber - 1) * speedUpPerWave);

            foreach (GameObject prefab in ShuffledPrefabs())
            {
                if (!roundTimer.IsRunning)
                {
                    break;
                }

                activeTarget = SpawnAtRandomPoint(prefab);
                float endTime = Time.time + targetSeconds;

                while (activeTarget != null && Time.time < endTime && roundTimer.IsRunning)
                {
                    yield return null;
                }

                bool killed = activeTarget == null;
                RemoveActiveTarget();

                if (killed && roundTimer.IsRunning)
                {
                    yield return new WaitForSeconds(delayAfterKillSeconds);
                }
            }

            yield return new WaitForSeconds(wavePauseSeconds);
            waveNumber++;
        }

        RemoveActiveTarget();
    }

    private GameObject[] ShuffledPrefabs()
    {
        return new[] { targetPrefab, movingTargetPrefab, armoredTargetPrefab }
            .Where(prefab => prefab != null)
            .OrderBy(_ => Random.value)
            .ToArray();
    }

    private GameObject SpawnAtRandomPoint(GameObject prefab)
    {
        int index;
        do
        {
            index = Random.Range(0, spawnPoints.Length);
        }
        while (spawnPoints.Length > 1 && index == lastSpawnIndex);

        lastSpawnIndex = index;
        Transform point = spawnPoints[index];

        return Instantiate(prefab, point.position, prefab.transform.rotation);
    }

    private void OnTargetDestroyed(Target target)
    {
        if (target.gameObject == activeTarget)
        {
            activeTarget = null;
        }
    }

    private void RemoveActiveTarget()
    {
        if (activeTarget == null)
        {
            return;
        }

        activeTarget.SetActive(false);
        Destroy(activeTarget);
        activeTarget = null;
    }
}
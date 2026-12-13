using UnityEngine;

public class MovingTarget : Target
{
    [SerializeField, Min(0f)] private float amplitude = 0.75f;
    [SerializeField, Min(0.1f)] private float cycleSeconds = 2f;

    private Vector3 startPosition;
    private float elapsedSeconds;

    public override TargetType Type => TargetType.Moving;

    private void Reset()
    {
        points = 150;
    }

    private void OnEnable()
    {
        startPosition = transform.position;
        elapsedSeconds = 0f;
    }

    private void Update()
    {
        elapsedSeconds += Time.deltaTime;

        float angle = 2f * Mathf.PI * elapsedSeconds / cycleSeconds;
        float offset = Mathf.Sin(angle) * amplitude;

        transform.position = startPosition + Vector3.right * offset;
    }
}
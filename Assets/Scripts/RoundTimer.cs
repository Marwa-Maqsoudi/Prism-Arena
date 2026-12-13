using UnityEngine;

public class RoundTimer : MonoBehaviour
{
    [SerializeField, Min(1f)] private float durationSeconds = 60f;

    public float RemainingSeconds { get; private set; }
    public bool IsRunning { get; private set; }

    private void Start()
    {
        RestartTimer();
    }

    public void RestartTimer()
    {
        RemainingSeconds = durationSeconds;
        IsRunning = true;
    }

    private void Update()
    {
        if (!IsRunning)
        {
            return;
        }

        RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);

        if (RemainingSeconds <= 0f)
        {
            IsRunning = false;
            Debug.Log("Manche terminée !");
        }
    }
}
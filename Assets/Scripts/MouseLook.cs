using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private RoundTimer roundTimer;
    [SerializeField, Min(0.01f)] private float sensitivity = 0.08f;
    [SerializeField, Range(0f, 90f)] private float maxYaw = 40f;
    [SerializeField, Range(0f, 90f)] private float maxPitch = 20f;

    private Quaternion startRotation;
    private float yaw;
    private float pitch;
    private bool cursorLocked;

    private void Awake()
    {
        startRotation = transform.localRotation;
    }

    private void OnEnable()
    {
        lookAction.action.Enable();
    }

    private void OnDisable()
    {
        lookAction.action.Disable();
        SetCursorLocked(false);
    }

    private void Update()
    {
        bool playing = roundTimer != null && roundTimer.IsRunning;
        SetCursorLocked(playing);

        if (!playing)
        {
            return;
        }

        Vector2 delta = lookAction.action.ReadValue<Vector2>();

        yaw = Mathf.Clamp(yaw + delta.x * sensitivity, -maxYaw, maxYaw);
        pitch = Mathf.Clamp(pitch - delta.y * sensitivity, -maxPitch, maxPitch);

        transform.localRotation =
            startRotation * Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(pitch, 0f, 0f);
    }

    private void SetCursorLocked(bool locked)
    {
        if (locked == cursorLocked)
        {
            return;
        }

        cursorLocked = locked;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
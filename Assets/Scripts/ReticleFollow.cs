using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CanvasGroup))]
public class ReticleFollow : MonoBehaviour
{
    [SerializeField] private RoundTimer roundTimer;

    private RectTransform reticle;
    private CanvasGroup reticleGroup;

    private void Awake()
    {
        reticle = GetComponent<RectTransform>();
        reticleGroup = GetComponent<CanvasGroup>();
        reticleGroup.blocksRaycasts = false;
    }

    private void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        bool showReticle = roundTimer != null && roundTimer.IsRunning && mouse != null;

        reticleGroup.alpha = showReticle ? 1f : 0f;

        if (!showReticle)
        {
            return;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            reticle.position = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        }
        else
        {
            reticle.position = mouse.position.ReadValue();
        }
    }
}
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    public static event Action Fired;

    [SerializeField] private InputActionReference fireAction;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private RoundTimer roundTimer;
    [SerializeField] private ProjectilePool projectilePool;
    [SerializeField] private TextMeshProUGUI modeText;

    [SerializeField] private bool useProjectile;
    [SerializeField, Min(1f)] private float projectileSpeed = 12f;
    [SerializeField, Min(1)] private int damage = 1;

    private void OnEnable()
    {
        fireAction.action.performed += OnFirePerformed;
        fireAction.action.Enable();
    }

    private void OnDisable()
    {
        fireAction.action.performed -= OnFirePerformed;
        fireAction.action.Disable();
    }

    private void Start()
    {
        RefreshModeText();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.digit1Key.wasPressedThisFrame)
        {
            useProjectile = false;
            RefreshModeText();
        }
        else if (keyboard.digit2Key.wasPressedThisFrame &&
                 projectilePool != null && projectilePool.HasPrefab)
        {
            useProjectile = true;
            RefreshModeText();
        }
    }

    private void OnFirePerformed(InputAction.CallbackContext context)
    {
        Pointer pointer = Pointer.current;

        if (roundTimer == null || !roundTimer.IsRunning || pointer == null)
        {
            return;
        }

        Vector2 aimPoint = Cursor.lockState == CursorLockMode.Locked
            ? new Vector2(Screen.width / 2f, Screen.height / 2f)
            : pointer.position.ReadValue();

        Ray ray = gameCamera.ScreenPointToRay(aimPoint);

        Fired?.Invoke();

        if (useProjectile)
        {
            FireProjectile(ray);
        }
        else
        {
            FireHitscan(ray);
        }
    }

    private void FireHitscan(Ray ray)
    {
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            ApplyDamage(hit.collider);
        }
    }

    private void FireProjectile(Ray ray)
    {
        EnergyOrb projectile = projectilePool.Get(ray.origin, Quaternion.identity);
        projectile.Launch(ray.direction, projectileSpeed, ApplyDamage, projectilePool.Release);
    }

    private void ApplyDamage(Collider hitCollider)
    {
        if (!roundTimer.IsRunning)
        {
            return;
        }

        IDamageable damageable = hitCollider.GetComponentInParent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(damage);
        }
    }

    private void RefreshModeText()
    {
        if (modeText == null)
        {
            return;
        }

        string activeMode = useProjectile ? "ORBE" : "INSTANTANÉ";

        modeText.text =
            $"MODE · <color=#38D9F5>{activeMode}</color>\n" +
            "<size=70%><color=#B7C5D9>[1] Instantané    [2] Orbe</color></size>";
    }
}
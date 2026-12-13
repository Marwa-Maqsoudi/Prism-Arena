using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePool : MonoBehaviour
{
    [SerializeField] private EnergyOrb projectilePrefab;

    private ObjectPool<EnergyOrb> pool;

    public bool HasPrefab => projectilePrefab != null;

    private void Awake()
    {
        pool = new ObjectPool<EnergyOrb>(
            createFunc: CreateProjectile,
            actionOnRelease: projectile => projectile.gameObject.SetActive(false),
            actionOnDestroy: DestroyProjectile);
    }

    public EnergyOrb Get(Vector3 position, Quaternion rotation)
    {
        EnergyOrb projectile = pool.Get();
        projectile.transform.SetPositionAndRotation(position, rotation);
        projectile.gameObject.SetActive(true);
        return projectile;
    }

    public void Release(EnergyOrb projectile)
    {
        pool.Release(projectile);
    }

    private EnergyOrb CreateProjectile()
    {
        EnergyOrb projectile = Instantiate(projectilePrefab, transform);
        projectile.gameObject.SetActive(false);
        return projectile;
    }

    private void DestroyProjectile(EnergyOrb projectile)
    {
        if (projectile != null)
        {
            Destroy(projectile.gameObject);
        }
    }
}
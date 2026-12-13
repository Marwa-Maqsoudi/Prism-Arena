using System;
using UnityEngine;

public abstract class Target : MonoBehaviour, IDamageable
{
    public static event Action<Target> Hit;
    public static event Action<Target> Destroyed;

    [SerializeField, Min(1)] protected int maxHealth = 1;
    [SerializeField, Min(0)] protected int points = 100;

    public int Health { get; private set; }
    public int Points => points;
    public abstract TargetType Type { get; }

    protected virtual void Awake()
    {
        Health = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (Health <= 0)
        {
            return;
        }

        Health -= amount;
        Hit?.Invoke(this);

        if (Health > 0)
        {
            OnDamaged();
            return;
        }

        Die();
    }

    protected virtual void OnDamaged() { }

    protected virtual void Die()
    {
        Destroyed?.Invoke(this);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
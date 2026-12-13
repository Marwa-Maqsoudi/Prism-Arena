using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnergyOrb : MonoBehaviour
{
    private Rigidbody orbBody;
    private Action<Collider> onImpact;
    private Action<EnergyOrb> returnToPool;
    private float expiresAt;

    private void Awake()
    {
        orbBody = GetComponent<Rigidbody>();
    }

    public void Launch(
        Vector3 direction, float speed,
        Action<Collider> impact, Action<EnergyOrb> release)
    {
        onImpact = impact;
        returnToPool = release;
        expiresAt = Time.time + 3f;

        orbBody.linearVelocity = direction * speed;
        orbBody.angularVelocity = Vector3.zero;
    }

    private void Update()
    {
        if (returnToPool != null && Time.time >= expiresAt)
        {
            Finish(null);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Finish(collision.collider);
    }

    private void Finish(Collider hitCollider)
    {
        if (returnToPool == null)
        {
            return;
        }

        Action<EnergyOrb> release = returnToPool;
        Action<Collider> impact = onImpact;
        returnToPool = null;
        onImpact = null;

        try
        {
            if (hitCollider != null)
            {
                impact?.Invoke(hitCollider);
            }
        }
        finally
        {
            release(this);
        }
    }
}
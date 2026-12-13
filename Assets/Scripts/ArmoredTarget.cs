using System.Collections;
using UnityEngine;

public class ArmoredTarget : Target
{
    private Vector3 baseScale;

    public override TargetType Type => TargetType.Armored;

    private void Reset()
    {
        maxHealth = 2;
        points = 200;
    }

    protected override void Awake()
    {
        base.Awake();
        baseScale = transform.localScale;
    }

    protected override void OnDamaged()
    {
        StopAllCoroutines();
        StartCoroutine(Punch());
    }

    private IEnumerator Punch()
    {
        transform.localScale = baseScale * 1.15f;
        yield return new WaitForSeconds(0.08f);
        transform.localScale = baseScale;
    }
}
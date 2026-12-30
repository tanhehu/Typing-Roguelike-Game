using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class OrkController : EnemyBase
{
    public override void Start()
    {
        base.Start();
    }

    public override void OnDeath()
    {
        animator.Play("OrkDeath");
        base.OnDeath();
    }

    protected override IEnumerator OnDeathCoroutine()
    {
        yield return base.OnDeathCoroutine();
        dropTrigger?.Invoke(DropChance.Ork);
    }
}

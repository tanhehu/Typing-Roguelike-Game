using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Powerups/HealthBuff")]
public class HealthBuff : PowerupEffectBase
{
    public float healthBuff;

    protected HealthBuff(Buff type) : base(type) { }

    public override void ApplyEffect(PlayerController player)
    {
        player.health.ChangeHealth(healthBuff);
        base.ApplyEffect(player);
    }
}

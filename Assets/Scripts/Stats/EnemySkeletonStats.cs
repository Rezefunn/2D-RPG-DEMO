using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkeletonStats : CharacterStats
{
    private Enemy enemy;

    protected override void Start()
    {
        base.Start();

        enemy = GetComponent<Enemy>();

        maxHealth = LuaManager.instance.skeletonStats.Get<int>("maxHealth");
        damage = LuaManager.instance.skeletonStats.Get<int>("damage");
        moveSpeed = LuaManager.instance.skeletonStats.Get<int>("moveSpeed");
    }

    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);

        enemy.DamageEffect();
    }

    protected override void Die()
    {
        base.Die();
        enemy.Die();
    }
}

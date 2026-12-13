using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRedHoodStats : CharacterStats
{
    private Enemy enemy;

    public int arrowSpeed;

    protected override void Start()
    {
        base.Start();

        enemy = GetComponent<Enemy>();

        maxHealth = LuaManager.instance.redHoodStats.Get<int>("maxHealth");
        damage = LuaManager.instance.redHoodStats.Get<int>("damage");
        moveSpeed = LuaManager.instance.redHoodStats.Get<int>("moveSpeed");
        arrowSpeed = LuaManager.instance.redHoodStats.Get<int>("arrowSpeed");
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

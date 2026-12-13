using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTriggers : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();


    private void AnimationTrriger()
    {
        player.AnimationTrigger();
    }

    private void AttackTrriger() //¹¥»÷¼ì²â
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                EnemySkeletonStats _target = hit.GetComponent<EnemySkeletonStats>();

                player.stats.DoDamage(_target);

            }
        }
    }
}

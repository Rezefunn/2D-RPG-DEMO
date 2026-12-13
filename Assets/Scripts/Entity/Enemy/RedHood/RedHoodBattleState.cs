using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedHoodBattleState : EnemyState
{
    Enemy_RedHood enemy;

    private Transform player;
    private int moveDir;

    private bool isAttacking = false;

    public RedHoodBattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_RedHood _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();

        //玩家进入水平视野范围
        if (enemy.IsPlayerDetected())
        {
            stateTimer = enemy.battleTime;

            //玩家进入攻击范围
            if (enemy.IsPlayerDetected().distance < enemy.attackDistance)
            {
                if (CanAttack())  //攻击CD完成
                    stateMachine.ChangeState(enemy.attackState);

                else  //攻击尚在CD
                {
                    enemy.SetZeroVelocity();
                    isAttacking = true;
                }
            }

            //玩家离开攻击范围
            else
            {
                isAttacking = false;
            }
        }

        //玩家来到背面
        else
        {
            isAttacking = false;

            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemy.transform.position) > 15)
                stateMachine.ChangeState(enemy.idleState);
        }


        //受玩家位置影响的翻转
        if (player.position.x > enemy.transform.position.x + .3f)
            moveDir = 1;
        else if (player.position.x < enemy.transform.position.x - .3f)
            moveDir = -1;

        if (!isAttacking)
            enemy.SetVelocity(enemy.moveSpeed * moveDir, rb.velocity.y);
    }

    public override void Exit()
    {
        base.Exit();
    }

    //攻击冷却系统
    private bool CanAttack()
    {
        if (Time.time >= enemy.lastTimeAttacked + enemy.attackCooldown)
        {
            return true;
        }

        return false;
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedHoodMoveState : RedHoodGroundState
{
    public RedHoodMoveState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_RedHood _enemy) : base(_enemyBase, _stateMachine, _animBoolName, _enemy)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        enemy.SetVelocity(enemy.moveSpeed * enemy.facingDir, rb.velocity.y);

        if (enemy.IsWallDetected() || !enemy.IsGroundedDetected())
        {
            enemy.Flip();

            rb.velocity = Vector2.zero;
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}

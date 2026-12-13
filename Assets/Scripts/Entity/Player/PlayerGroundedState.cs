using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    protected MovingPlatform movingPlatform;

    public PlayerGroundedState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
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

        player.jumpBufferTime -= Time.deltaTime;

        if (player.GetMovingPlatform() != null && player.IsGroundedDetected())
        {
            movingPlatform = player.GetMovingPlatform();

            rb.velocity = movingPlatform.platformVector;
        }

        if (player.isContinuity)
        {
            player.isContinuity = false;
            stateMachine.ChangeState(player.primaryAttack);
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
            stateMachine.ChangeState(player.primaryAttack);

        if (!player.IsGroundedDetected())
        {
            player.coyoteTime = 0.3f;
            stateMachine.ChangeState(player.airState);
        }

        if (Input.GetKeyDown(KeyCode.Space) && CanJump())
            stateMachine.ChangeState(player.jumpState);

    }

    private bool CanJump()
    {
        if (player.IsGroundedDetected() && player.jumpBufferTime < 0)
            return true;

        return false;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirState : PlayerState
{
    public PlayerAirState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();

        player.coyoteTime = -1;

        Shake();
    }

    public override void Update()
    {
        base.Update();

        player.coyoteTime -= Time.deltaTime;

        if (player.coyoteTime > 0 && Input.GetKeyDown(KeyCode.Space))
            stateMachine.ChangeState(player.jumpState);

        if (player.IsGroundedDetected())
            stateMachine.ChangeState(player.idleState);

        if (xInput != 0)
            player.SetVelocity(player.moveSpeed * .8f * xInput, rb.velocity.y);
    }

    private void Shake()
    {
        player.impulseSource.GenerateImpulse(new Vector3(0f, -0.5f, 0f));

        Debug.Log("落地震动");
    }
}

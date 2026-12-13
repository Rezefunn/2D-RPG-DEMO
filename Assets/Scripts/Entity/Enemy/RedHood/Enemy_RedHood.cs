using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_RedHood : Enemy
{
    #region
    public RedHoodIdleState idleState { get; private set; }
    public RedHoodMoveState moveState { get; private set; }
           
    public RedHoodBattleState battleState { get; private set; }
    public RedHoodAttackState attackState { get; private set; }
           
    public RedHoodDeadState deadState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();

        idleState = new RedHoodIdleState(this, stateMachine, "Idle", this);
        moveState = new RedHoodMoveState(this, stateMachine, "Move", this);

        battleState = new RedHoodBattleState(this, stateMachine, "Battle", this);
        attackState = new RedHoodAttackState(this, stateMachine, "Attack", this);

        deadState = new RedHoodDeadState(this, stateMachine, "Dead", this);
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
    }
    public override void Die()
    {
        base.Die();

        stateMachine.ChangeState(deadState);
    }
}

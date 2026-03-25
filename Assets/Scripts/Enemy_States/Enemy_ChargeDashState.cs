using UnityEngine;

public class Enemy_ChargeDashState : EntityState
{
    private Enemy enemy;
    private float dashTimer;

    public Enemy_ChargeDashState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
        dashTimer = enemy.ChargeDashDuration;
        enemy.combat.StartChargeDash();
        enemy.SetVelocity(enemy.ChargeDashSpeed * enemy.facingDirection, 0);
    }

    public override void Update()
    {
        base.Update();
        dashTimer -= Time.deltaTime;
        if (dashTimer <= 0)
            stateMachine.ChangeState(enemy.idleState);
    }

    public override void Exit()
    {
        base.Exit();
        enemy.combat.EndChargeDash();
    }
}

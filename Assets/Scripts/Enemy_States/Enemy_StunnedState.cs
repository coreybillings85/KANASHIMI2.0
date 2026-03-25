using UnityEngine;

public class Enemy_StunnedState : EntityState
{
    private Enemy enemy;
    private float stunDuration = 1.5f;
    private float stunTimer;

    public Enemy_StunnedState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
        stunTimer = stunDuration;
        enemy.SetVelocity(0, 0);
    }

    public override void Update()
    {
        base.Update();
        stunTimer -= Time.deltaTime;
        if (stunTimer <= 0)
            stateMachine.ChangeState(enemy.idleState);
    }
}

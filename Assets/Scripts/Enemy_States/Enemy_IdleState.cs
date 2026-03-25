using UnityEngine;

public class Enemy_IdleState : EntityState
{
    private Enemy enemy;
    private float idleTimer;

    public Enemy_IdleState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
        idleTimer = enemy.GetRandomIdleTime();
    }

    public override void Update()
    {
        base.Update();
        idleTimer -= Time.deltaTime;

        if (enemy.PlayerDetected)
            stateMachine.ChangeState(enemy.battleState);
        else if (idleTimer <= 0)
            stateMachine.ChangeState(enemy.moveState);
    }
}

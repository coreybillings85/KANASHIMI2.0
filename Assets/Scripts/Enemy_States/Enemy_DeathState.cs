using UnityEngine;

public class Enemy_DeathState : EntityState
{
    private Enemy enemy;

    public Enemy_DeathState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
        enemy.SetVelocity(0, 0);
    }

    public override void Update()
    {
    }
}

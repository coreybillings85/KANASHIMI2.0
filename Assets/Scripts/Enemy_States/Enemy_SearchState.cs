using UnityEngine;

public class Enemy_SearchState : EntityState
{
    private Enemy enemy;
    private float searchDuration = 3f;
    private float searchTimer;

    public Enemy_SearchState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
        searchTimer = searchDuration;
        enemy.SetVelocity(0, 0);
    }

    public override void Update()
    {
        base.Update();
        searchTimer -= Time.deltaTime;

        if (enemy.PlayerDetected)
            stateMachine.ChangeState(enemy.battleState);
        else if (searchTimer <= 0)
            stateMachine.ChangeState(enemy.idleState);
    }
}

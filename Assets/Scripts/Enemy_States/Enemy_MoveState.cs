using UnityEngine;

public class Enemy_MoveState : EntityState
{
    private Enemy enemy;

    public Enemy_MoveState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
        if (enemy.patrolPointA == null && enemy.patrolPointB == null)
        {
            stateMachine.ChangeState(enemy.idleState);
            return;
        }
    }

    public override void Update()
    {
        base.Update();

        if (enemy.PlayerDetected)
        {
            stateMachine.ChangeState(enemy.battleState);
            return;
        }

        if (enemy.CurrentPatrolTarget != null)
        {
            float dirX = enemy.CurrentPatrolTarget.position.x - enemy.transform.position.x;
            enemy.ApplyHorizontalMovement(Mathf.Sign(dirX) * enemy.MoveSpeed);

            float distance = Mathf.Abs(dirX);
            if (distance < 0.2f)
            {
                enemy.SwapPatrolTarget();
                stateMachine.ChangeState(enemy.idleState);
            }
        }
    }
}

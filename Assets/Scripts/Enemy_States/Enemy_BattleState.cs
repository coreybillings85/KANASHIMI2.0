using UnityEngine;

public class Enemy_BattleState : EntityState
{
    private Enemy enemy;

    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        if (!enemy.PlayerDetected)
        {
            stateMachine.ChangeState(enemy.searchState);
            return;
        }

        if (enemy.cachedPlayerTransform != null)
        {
            float dirX = enemy.cachedPlayerTransform.position.x - enemy.transform.position.x;
            enemy.ApplyHorizontalMovement(Mathf.Sign(dirX) * enemy.BattleMoveSpeed);
        }
    }
}

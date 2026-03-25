using UnityEngine;

public class Player_MoveState : EntityState
{
    private Player player;

    public Player_MoveState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();

        player.SetVelocity(player.MoveInput.x * player.MoveSpeed, player.Rb.linearVelocity.y);

        if (player.MoveInput.x == 0)
            stateMachine.ChangeState(player.idleState);
        else if (!player.GroundDetected)
            stateMachine.ChangeState(player.airState);
        else if (player.jumpBufferCounter > 0)
            stateMachine.ChangeState(player.jumpState);
        else if (player.DashInput && player.dashAvailable)
            stateMachine.ChangeState(player.dashState);
        else if (player.AttackInput || player.attackBufferCounter > 0)
            stateMachine.ChangeState(player.basicAttackState);
    }
}

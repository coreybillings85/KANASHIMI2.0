using UnityEngine;

public class Player_IdleState : EntityState
{
    private Player player;

    public Player_IdleState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, player.Rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        if (player.MoveInput.x != 0)
            stateMachine.ChangeState(player.moveState);
        else if (player.jumpBufferCounter > 0)
            stateMachine.ChangeState(player.jumpState);
        else if (player.DashInput && player.dashAvailable)
            stateMachine.ChangeState(player.dashState);
        else if (player.AttackInput || player.attackBufferCounter > 0)
            stateMachine.ChangeState(player.basicAttackState);
    }
}

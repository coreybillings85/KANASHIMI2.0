using UnityEngine;

public class Player_JumpState : EntityState
{
    private Player player;

    public Player_JumpState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        player.jumpBufferCounter = 0;
        player.coyoteTimeCounter = 0;
        player.SetVelocity(player.Rb.linearVelocity.x, player.JumpForce);
    }

    public override void Update()
    {
        base.Update();

        if (player.Rb.linearVelocity.y < 0)
            stateMachine.ChangeState(player.airState);
        else if (player.DashInput && player.dashAvailable)
            stateMachine.ChangeState(player.dashState);
    }
}

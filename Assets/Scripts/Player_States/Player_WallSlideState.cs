using UnityEngine;

public class Player_WallSlideState : EntityState
{
    private Player player;

    public Player_WallSlideState(Player player, StateMachine stateMachine, string animBoolName)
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

        float yVel = Mathf.Max(player.Rb.linearVelocity.y, player.WallSlideMaxFallSpeed);
        player.SetVelocity(0, yVel);

        if (!player.WallDetected)
            stateMachine.ChangeState(player.airState);
        else if (player.GroundDetected)
            stateMachine.ChangeState(player.idleState);
        else if (player.jumpBufferCounter > 0)
            stateMachine.ChangeState(player.wallKickState);
        else if (player.DashInput && player.dashAvailable)
            stateMachine.ChangeState(player.dashState);
    }
}

using UnityEngine;

public class Player_DashState : EntityState
{
    private Player player;
    private float dashTimer;

    public Player_DashState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        player.dashAvailable = false;
        player.dashCooldownCounter = player.DashCooldown;
        dashTimer = player.DashDuration;
        player.SetVelocity(player.facingDirection * player.DashSpeed, 0);
    }

    public override void Update()
    {
        base.Update();
        dashTimer -= Time.deltaTime;
        if (dashTimer <= 0)
            stateMachine.ChangeState(player.idleState);
    }

    public override void Exit()
    {
        base.Exit();
        player.SetVelocity(0, 0);
    }
}

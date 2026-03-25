using UnityEngine;

public class Player_AirState : EntityState
{
    private Player player;

    public Player_AirState(Player player, StateMachine stateMachine, string animBoolName)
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

        if (player.GroundDetected)
            stateMachine.ChangeState(player.landState);
        else if (player.jumpBufferCounter > 0 && player.airJumpsRemaining > 0)
        {
            player.airJumpsRemaining--;
            stateMachine.ChangeState(player.jumpState);
        }
        else if (player.DashInput && player.dashAvailable)
            stateMachine.ChangeState(player.dashState);
        else if (player.WallDetected)
            stateMachine.ChangeState(player.wallSlideState);
        else if (player.AttackInput)
            stateMachine.ChangeState(player.airAttackState);
        else if (player.SkyfallInput && player.Rb.linearVelocity.y < 0)
            stateMachine.ChangeState(player.skyfallState);
    }
}

using UnityEngine;

public class Player_SkyfallState : EntityState
{
    private Player player;

    public Player_SkyfallState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(player.Rb.linearVelocity.x, -player.SkyfallSpeed);
    }

    public override void Update()
    {
        base.Update();
        if (player.GroundDetected)
            stateMachine.ChangeState(player.landState);
    }
}

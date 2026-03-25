using UnityEngine;

public class Player_SmiteState : EntityState
{
    private Player player;

    public Player_SmiteState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(player.facingDirection * player.DashSpeed, 0);
    }

    public override void Update()
    {
        base.Update();
        if (triggerCalled)
            stateMachine.ChangeState(player.idleState);
    }
}

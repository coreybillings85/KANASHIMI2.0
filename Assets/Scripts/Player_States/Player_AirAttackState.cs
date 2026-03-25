using UnityEngine;

public class Player_AirAttackState : EntityState
{
    private Player player;

    public Player_AirAttackState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(player.MoveInput.x * player.MoveSpeed, 0);
    }

    public override void Update()
    {
        base.Update();
        if (triggerCalled)
            stateMachine.ChangeState(player.airState);
    }
}

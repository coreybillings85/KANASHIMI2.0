using UnityEngine;

public class Player_LandState : EntityState
{
    private Player player;

    public Player_LandState(Player player, StateMachine stateMachine, string animBoolName)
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

        if (player.attackBufferCounter > 0)
            stateMachine.ChangeState(player.basicAttackState);
        else if (player.jumpBufferCounter > 0)
            stateMachine.ChangeState(player.jumpState);
        else if (player.MoveInput.x != 0)
            stateMachine.ChangeState(player.moveState);
        else
            stateMachine.ChangeState(player.idleState);
    }
}

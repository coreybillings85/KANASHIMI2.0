using UnityEngine;

public class Player_RadianceState : EntityState
{
    private Player player;

    public Player_RadianceState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, 0);
    }

    public override void Update()
    {
        base.Update();
        if (!player.RadianceInput)
            stateMachine.ChangeState(player.idleState);
    }
}

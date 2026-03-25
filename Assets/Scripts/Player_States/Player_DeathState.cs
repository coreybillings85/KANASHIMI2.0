using UnityEngine;

public class Player_DeathState : EntityState
{
    private Player player;

    public Player_DeathState(Player player, StateMachine stateMachine, string animBoolName)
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
    }
}

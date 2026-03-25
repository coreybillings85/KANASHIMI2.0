using UnityEngine;

public class Player_WallKickState : EntityState
{
    private Player player;
    private float kickTimer = 0.15f;
    private float timer;

    public Player_WallKickState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        timer = kickTimer;
        player.jumpBufferCounter = 0;
        player.SetVelocity(-player.facingDirection * player.MoveSpeed, player.JumpForce);
        player.Flip();
    }

    public override void Update()
    {
        base.Update();
        timer -= Time.deltaTime;
        if (timer <= 0)
            stateMachine.ChangeState(player.airState);
    }
}

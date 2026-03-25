using UnityEngine;

public class Player_CrouchSlideState : EntityState
{
    private Player player;
    private float slideTimer = 0.4f;
    private float timer;

    public Player_CrouchSlideState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        timer = slideTimer;
        player.SetVelocity(player.facingDirection * player.DashSpeed, 0);
    }

    public override void Update()
    {
        base.Update();
        timer -= Time.deltaTime;

        float newX = Mathf.Lerp(player.Rb.linearVelocity.x, 0, Time.deltaTime * 10f);
        player.SetVelocity(newX, player.Rb.linearVelocity.y);

        if (timer <= 0)
            stateMachine.ChangeState(player.idleState);
        else if (player.jumpBufferCounter > 0)
            stateMachine.ChangeState(player.jumpState);
    }

    public override void Exit()
    {
        base.Exit();
    }
}

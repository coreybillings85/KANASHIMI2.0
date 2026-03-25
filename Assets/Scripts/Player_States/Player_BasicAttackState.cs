using UnityEngine;

public class Player_BasicAttackState : EntityState
{
    private Player player;
    private int comboIndex = 0;
    private float comboTimer;
    private float comboWindow = 0.5f;

    public Player_BasicAttackState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        player.attackBufferCounter = 0;
        comboTimer = comboWindow;
        comboIndex++;
        if (comboIndex > 2) comboIndex = 0;
        player.anim.SetInteger("BasicAttackIndex", comboIndex);
        player.SetVelocity(player.facingDirection * 3f, player.Rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();
        comboTimer -= Time.deltaTime;
        if (triggerCalled)
            stateMachine.ChangeState(player.idleState);
        else if (comboTimer <= 0)
            stateMachine.ChangeState(player.idleState);
    }

    public override void Exit()
    {
        base.Exit();
    }
}

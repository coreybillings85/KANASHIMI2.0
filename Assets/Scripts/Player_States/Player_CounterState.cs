using UnityEngine;

public class Player_CounterState : EntityState
{
    private Player player;
    private float counterWindow = 0.3f;
    private float timer;

    public Player_CounterState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
        this.player = player;
    }

    public override void Enter()
    {
        base.Enter();
        timer = counterWindow;
        player.SetVelocity(0, player.Rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();
        timer -= Time.deltaTime;
        if (triggerCalled || timer <= 0)
            stateMachine.ChangeState(player.idleState);
    }
}

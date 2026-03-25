using UnityEngine;

public enum PatrolDecision
{
    Patrol,
    IdleAgain,
    TurnEarly
}

public class Enemy : EnemyBase
{
    [SerializeField] public Transform patrolPointA;
    [SerializeField] public Transform patrolPointB;
    [SerializeField] private float idleTimeMin = 1f;
    [SerializeField] private float idleTimeMax = 3f;
    [SerializeField] private float chanceToPatrol = 0.6f;
    [SerializeField] private float chanceToIdleAgain = 0.2f;
    [SerializeField] private float chanceTurnEarly = 0.2f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float battleMoveSpeed = 4f;
    [SerializeField] private float chargeDashSpeed = 8f;
    [SerializeField] private float chargeDashDuration = 0.4f;

    public Enemy_IdleState idleState { get; private set; }
    public Enemy_MoveState moveState { get; private set; }
    public Enemy_BattleState battleState { get; private set; }
    public Enemy_ChargeDashState chargeDashState { get; private set; }
    public Enemy_DeathState deathState { get; private set; }
    public Enemy_StunnedState stunnedState { get; private set; }
    public Enemy_SearchState searchState { get; private set; }

    public Transform CurrentPatrolTarget { get; set; }
    public float MoveSpeed => moveSpeed;
    public float BattleMoveSpeed => battleMoveSpeed;
    public float ChargeDashSpeed => chargeDashSpeed;
    public float ChargeDashDuration => chargeDashDuration;

    protected override void Awake()
    {
        base.Awake();

        idleState = new Enemy_IdleState(this, stateMachine, "Idle");
        moveState = new Enemy_MoveState(this, stateMachine, "Move");
        battleState = new Enemy_BattleState(this, stateMachine, "Move");
        chargeDashState = new Enemy_ChargeDashState(this, stateMachine, "Dash");
        deathState = new Enemy_DeathState(this, stateMachine, "Death");
        stunnedState = new Enemy_StunnedState(this, stateMachine, "Stunned");
        searchState = new Enemy_SearchState(this, stateMachine, "Idle");

        CurrentPatrolTarget = patrolPointA != null ? patrolPointA : transform;
    }

    private void Start()
    {
        health.OnDeath += OnDeath;
        stateMachine.Initialize(idleState);
        if (patrolPointA != null)
            CurrentPatrolTarget = patrolPointA;
    }

    protected override void Update()
    {
        base.Update();
        DetectPlayer();
    }

    private void OnDeath()
    {
        IsDead = true;
        stateMachine.ChangeState(deathState);
    }

    public PatrolDecision GetPatrolDecision()
    {
        float roll = Random.value;
        if (roll < chanceToPatrol) return PatrolDecision.Patrol;
        if (roll < chanceToPatrol + chanceToIdleAgain) return PatrolDecision.IdleAgain;
        return PatrolDecision.TurnEarly;
    }

    public float GetRandomIdleTime()
    {
        return Random.Range(idleTimeMin, idleTimeMax);
    }

    public void SwapPatrolTarget()
    {
        if (CurrentPatrolTarget == patrolPointA)
            CurrentPatrolTarget = patrolPointB;
        else
            CurrentPatrolTarget = patrolPointA;
    }
}

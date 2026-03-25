using UnityEngine;

public class Player : Entity, IDamageable
{
    private PlayerInputSet inputActions;
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 18f;
    [SerializeField] private float doubleJumpForce = 16f;
    [SerializeField] private int extraAirJumps = 1;
    [SerializeField] private float coyoteTime = 0.15f;
    [SerializeField] private float jumpBufferTime = 0.15f;
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.3f;
    [SerializeField] private float attackBufferTime = 0.2f;
    [SerializeField] private float wallSlideMaxFallSpeed = -3f;
    [SerializeField] private float skyfallSpeed = 25f;
    [SerializeField] private float skyfallHopForce = 8f;

    public float MoveSpeed => moveSpeed;
    public float JumpForce => jumpForce;
    public float DoubleJumpForce => doubleJumpForce;
    public int ExtraAirJumps => extraAirJumps;
    public float CoyoteTime => coyoteTime;
    public float JumpBufferTime => jumpBufferTime;
    public float DashSpeed => dashSpeed;
    public float DashDuration => dashDuration;
    public float DashCooldown => dashCooldown;
    public float AttackBufferTime => attackBufferTime;
    public float WallSlideMaxFallSpeed => wallSlideMaxFallSpeed;
    public float SkyfallSpeed => skyfallSpeed;
    public float SkyfallHopForce => skyfallHopForce;

    public int airJumpsRemaining;
    public float coyoteTimeCounter;
    public float jumpBufferCounter;
    public float attackBufferCounter;
    public bool dashAvailable = true;
    public float dashCooldownCounter;
    public float bonusCritChance;

    public Vector2 MoveInput { get; private set; }
    public bool JumpInput { get; private set; }
    public bool DashInput { get; private set; }
    public bool AttackInput { get; private set; }
    public bool CounterInput { get; private set; }
    public bool RadianceInput { get; private set; }
    public bool SiphonInput { get; private set; }
    public bool SkyfallInput { get; private set; }

    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_AirState airState { get; private set; }
    public Player_DashState dashState { get; private set; }
    public Player_LandState landState { get; private set; }
    public Player_WallSlideState wallSlideState { get; private set; }
    public Player_WallKickState wallKickState { get; private set; }
    public Player_BasicAttackState basicAttackState { get; private set; }
    public Player_AirAttackState airAttackState { get; private set; }
    public Player_SkyfallState skyfallState { get; private set; }
    public Player_CrouchSlideState crouchSlideState { get; private set; }
    public Player_CounterState counterState { get; private set; }
    public Player_SmiteState smiteState { get; private set; }
    public Player_RadianceState radianceState { get; private set; }
    public Player_DeathState deathState { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        inputActions = new PlayerInputSet();

        idleState = new Player_IdleState(this, stateMachine, "Idle");
        moveState = new Player_MoveState(this, stateMachine, "Move");
        jumpState = new Player_JumpState(this, stateMachine, "JumpFall");
        airState = new Player_AirState(this, stateMachine, "JumpFall");
        dashState = new Player_DashState(this, stateMachine, "Dash");
        landState = new Player_LandState(this, stateMachine, "Land");
        wallSlideState = new Player_WallSlideState(this, stateMachine, "WallSlide");
        wallKickState = new Player_WallKickState(this, stateMachine, "WallKick");
        basicAttackState = new Player_BasicAttackState(this, stateMachine, "BasicAttack");
        airAttackState = new Player_AirAttackState(this, stateMachine, "AirAttack");
        skyfallState = new Player_SkyfallState(this, stateMachine, "SkyfallAttack");
        crouchSlideState = new Player_CrouchSlideState(this, stateMachine, "CrouchSlide");
        counterState = new Player_CounterState(this, stateMachine, "Counter");
        smiteState = new Player_SmiteState(this, stateMachine, "SmiteDash");
        radianceState = new Player_RadianceState(this, stateMachine, "Radiance");
        deathState = new Player_DeathState(this, stateMachine, "Death");
    }

    private void Start()
    {
        GetComponent<Entity_Health>().OnDeath += OnDeath;
        stateMachine.Initialize(idleState);

        inputActions.Enable();

        inputActions.Player.Jump.performed += _ => { JumpInput = true; jumpBufferCounter = jumpBufferTime; };
        inputActions.Player.Jump.canceled += _ => JumpInput = false;
        inputActions.Player.Dash.performed += _ => DashInput = true;
        inputActions.Player.Dash.canceled += _ => DashInput = false;
        inputActions.Player.Attack.performed += _ => { AttackInput = true; attackBufferCounter = attackBufferTime; };
        inputActions.Player.Attack.canceled += _ => AttackInput = false;
        inputActions.Player.Counter.performed += _ => CounterInput = true;
        inputActions.Player.Counter.canceled += _ => CounterInput = false;
        inputActions.Player.Radiance.performed += _ => RadianceInput = true;
        inputActions.Player.Radiance.canceled += _ => RadianceInput = false;
        inputActions.Player.Siphon.performed += _ => SiphonInput = true;
        inputActions.Player.Siphon.canceled += _ => SiphonInput = false;
        inputActions.Player.Skyfall.performed += _ => SkyfallInput = true;
        inputActions.Player.Skyfall.canceled += _ => SkyfallInput = false;
    }

    protected override void Update()
    {
        base.Update();

        MoveInput = inputActions.Player.Move.ReadValue<Vector2>();

        coyoteTimeCounter -= Time.deltaTime;
        jumpBufferCounter -= Time.deltaTime;
        attackBufferCounter -= Time.deltaTime;
        dashCooldownCounter -= Time.deltaTime;

        if (GroundDetected)
        {
            coyoteTimeCounter = coyoteTime;
            dashAvailable = true;
            airJumpsRemaining = extraAirJumps;
        }
    }

    private void OnDestroy()
    {
        inputActions.Disable();
    }

    public void TakeDamage(float amount, DamageType damageType, Vector2 sourcePosition, bool isCrit = false)
    {
        Entity_Health health = GetComponent<Entity_Health>();
        if (health != null)
            health.TakeDamage(amount, damageType, sourcePosition, isCrit);
    }

    private void OnDeath()
    {
        stateMachine.ChangeState(deathState);
    }
}

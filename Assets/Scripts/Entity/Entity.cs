using UnityEngine;

public class Entity : MonoBehaviour
{
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected Transform wallCheck;
    [SerializeField] protected Transform ceilingCheck;
    [SerializeField] protected float groundCheckDistance = 0.3f;
    [SerializeField] protected float wallCheckDistance = 0.5f;
    [SerializeField] protected float ceilingCheckDistance = 0.3f;
    [SerializeField] protected LayerMask whatIsGround;

    public Rigidbody2D Rb { get; private set; }
    public Animator anim { get; private set; }
    public StateMachine stateMachine { get; private set; }
    public int facingDirection { get; private set; } = 1;
    public bool GroundDetected { get; private set; }
    public bool WallDetected { get; private set; }
    public bool CeilingDetected { get; private set; }
    public bool IsDead { get; set; }

    protected virtual void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        stateMachine = new StateMachine();
    }

    protected virtual void Update()
    {
        HandleCollisionDetection();
        if (stateMachine.currentState != null)
            stateMachine.currentState.Update();
    }

    protected virtual void HandleCollisionDetection()
    {
        GroundDetected = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround);
        WallDetected = Physics2D.Raycast(wallCheck.position, Vector2.right * facingDirection, wallCheckDistance, whatIsGround);
        CeilingDetected = Physics2D.Raycast(ceilingCheck.position, Vector2.up, ceilingCheckDistance, whatIsGround);
    }

    public virtual void SetVelocity(float x, float y)
    {
        Rb.linearVelocity = new Vector2(x, y);
        HandleFlip(x);
    }

    public virtual void Flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    protected virtual void HandleFlip(float x)
    {
        if (x > 0 && facingDirection == -1)
            Flip();
        else if (x < 0 && facingDirection == 1)
            Flip();
    }

    public virtual void CallAnimationTrigger()
    {
        stateMachine.currentState.AnimationTrigger();
    }

    protected virtual void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckDistance);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(wallCheck.position, wallCheckDistance);
        }

        if (ceilingCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(ceilingCheck.position, ceilingCheckDistance);
        }
    }
}


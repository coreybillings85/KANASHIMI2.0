public class EntityState
{
    protected Entity entity;
    protected StateMachine stateMachine;
    protected string animBoolName;
    protected float stateTimer;
    protected bool triggerCalled;

    public EntityState(Entity entity, StateMachine stateMachine, string animBoolName)
    {
        this.entity = entity;
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
    }

    public virtual void Enter()
    {
        entity.anim.SetBool(animBoolName, true);
        triggerCalled = false;
    }

    public virtual void Update()
    {
        stateTimer -= UnityEngine.Time.deltaTime;
        entity.anim.SetFloat("yVelocity", entity.Rb.linearVelocity.y);
    }

    public virtual void Exit()
    {
        entity.anim.SetBool(animBoolName, false);
    }

    public virtual void AnimationTrigger()
    {
        triggerCalled = true;
    }
}

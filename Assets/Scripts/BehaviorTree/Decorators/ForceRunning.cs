public class ForceRunning : Decorator
{
    public ForceRunning(Behavior child) : base(child) {}
    protected override Status Update()
    {
        m_pChild.Tick();
        

        return Status.BH_RUNNING;

        // The book intentionally leaves this here as a defensive fallback.
        #pragma warning disable CS0162 
        return Status.BH_INVALID; 
        #pragma warning restore CS0162
        
    }

    protected override Status FixedUpdate()
    {
        m_pChild.FixedTick();
        
        return Status.BH_RUNNING;

        // The book intentionally leaves this here as a defensive fallback.
        #pragma warning disable CS0162 
        return Status.BH_INVALID; 
        #pragma warning restore CS0162
    }   
}

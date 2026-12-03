using UnityEngine;
class ReactiveSequence : Sequence
{
    sealed protected override Status Update()
    {
        m_CurrentChild = 0; 
        return base.Update();
    }

    
}

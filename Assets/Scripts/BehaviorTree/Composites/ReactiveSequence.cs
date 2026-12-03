using UnityEngine;
class ReactiveSequence : Sequence
{
    sealed protected override Status Update()
    {
        m_CurrentChild = 0; // Reset to the start every frame!
        return base.Update();
    }
}

using UnityEngine;

public class ActiveSelector : Selector
{
    private int m_PreviousChildIndex = -1;

    sealed public override void OnInitialize()
    {
        base.OnInitialize(); // Sets m_CurrentChild = 0
        m_PreviousChildIndex = -1;
    }

    sealed protected override Status Update()
    {
        m_PreviousChildIndex = m_CurrentChild;

        m_CurrentChild = 0;

        Status result = base.Update();

        if (m_PreviousChildIndex != -1 && m_PreviousChildIndex != m_CurrentChild)
        {
            if (m_PreviousChildIndex < m_Children.Count)
            {
                m_Children[m_PreviousChildIndex].Abort();
            }
        }

        return result;
    }
}

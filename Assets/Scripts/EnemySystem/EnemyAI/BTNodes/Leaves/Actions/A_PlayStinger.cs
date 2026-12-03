using System.Collections;
using System;
using UnityEngine;
using Unity.VisualScripting;

namespace EnemyBT.Actions
{
    public class PlayStinger : ActionNode
    {

        public PlayStinger() : base()
        {
            
            m_eTickType = TickType.BH_LOGIC;
        }


        sealed protected override Status Update()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.GetAudioLibrary().sfxClips["CreatureStinger"], 1f);
            return Status.BH_SUCCESS;
        }
    }
}
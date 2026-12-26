// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SwitchSreenCharacterAnimatorListner
using System;
using UnityEngine;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public class SwitchSreenCharacterAnimatorListner : MonoBehaviour
    {
        // PORTED_RVA: 0x4820d20
        // PORTED_RVA: 0x481ff48
        public event Action<int> Animate;

        // PORTED_RVA: 0x4822b4c
        public void OnAnimatorIK(int layerIndex)
        {
            Animate?.Invoke(layerIndex);
        }

        // PORTED_RVA: 0x4822b68
        public SwitchSreenCharacterAnimatorListner()
        {
        }
    }
}

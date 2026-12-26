// PORTED_CLASS: Assets.Core.Game.UI.State.StateAnimation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public class StateAnimation : StateElement<Animation, StateAnimationInfo>
    {
        // PORTED_RVA: 0x47febb8
        public void PlayEndFrameState(int state)
        {
            if (state < States.Count)
            {
                States[state].PlayEndFrame(Target);
            }
        }

        // PORTED_RVA: 0x47fec78
        public StateAnimation()
        {
        }
    }
}

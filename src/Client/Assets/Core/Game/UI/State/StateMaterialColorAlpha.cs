// PORTED_CLASS: Assets.Core.Game.UI.State.StateMaterialColorAlpha
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public sealed class StateMaterialColorAlpha : StateElement<MeshRenderer, StateMaterialColorAlphaInfo>
    {
        // PORTED_RVA: 0x4802604
        private void Reset()
        {
            Target = GetComponent<MeshRenderer>();
        }

        // PORTED_RVA: 0x4802668
        public StateMaterialColorAlpha()
        {
        }
    }
}

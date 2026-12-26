// PORTED_CLASS: Assets.Core.Game.UI.State.StateMaterialProperty
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public class StateMaterialProperty : StateElement<MeshRenderer, StateMaterialPropertyBlockInfo>
    {
        // PORTED_RVA: 0x48027a4
        private void Reset()
        {
            Target = GetComponent<MeshRenderer>();
        }

        // PORTED_RVA: 0x4802808
        public StateMaterialProperty()
        {
        }
    }
}

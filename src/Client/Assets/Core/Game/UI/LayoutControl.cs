// PORTED_CLASS: Assets.Core.Game.UI.LayoutControl
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.UI
{
    public class LayoutControl : MonoBehaviour
    {
        [SerializeField]
        private Behaviour[] _layouts;

        // PORTED_RVA: 0x47fcba0
        public void SetLayoutEnable(bool state)
        {
            for (int i = 0; i < _layouts.Length; i++)
            {
                _layouts[i].enabled = state;
            }
        }

        // PORTED_RVA: 0x47fcc08
        public LayoutControl()
        {
        }
    }
}

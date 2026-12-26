// PORTED_CLASS: Assets.Core.Game.UI.State.StateGraphicInfoColor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateGraphicInfoColor : StateInfo<Graphic>
    {
        [SerializeField]
        private Color _color;

        // PORTED_RVA: 0x48001ec
        // PORTED_RVA: 0x48001f8
        public Color Color
        {
            get => _color;
            set => _color = value;
        }

        // PORTED_RVA: 0x4800204
        public override void Apply(Graphic target)
        {
            if (target == null)
            {
                return;
            }

            target.color = _color;
        }

        // PORTED_RVA: 0x4800218
        public override void Take(Graphic target)
        {
            _color = target.color;
        }

        // PORTED_RVA: 0x4800250
        public StateGraphicInfoColor()
        {
        }
    }
}

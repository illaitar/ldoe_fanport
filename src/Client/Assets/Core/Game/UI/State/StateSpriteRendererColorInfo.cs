// PORTED_CLASS: Assets.Core.Game.UI.State.StateSpriteRendererColorInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateSpriteRendererColorInfo : StateInfo<SpriteRenderer>
    {
        [SerializeField]
        private Color _color;

        // PORTED_RVA: 0x4805814
        public override void Apply(SpriteRenderer target)
        {
            target.color = _color;
        }

        // PORTED_RVA: 0x4805834
        public override void Take(SpriteRenderer target)
        {
            _color = target.color;
        }

        // PORTED_RVA: 0x4805860
        public StateSpriteRendererColorInfo()
        {
        }
    }
}

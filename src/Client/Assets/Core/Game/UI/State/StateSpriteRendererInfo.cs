// PORTED_CLASS: Assets.Core.Game.UI.State.StateSpriteRendererInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    [Serializable]
    public class StateSpriteRendererInfo : StateInfo<SpriteRenderer>
    {
        [SerializeField]
        private Sprite _sprite;

        // PORTED_RVA: 0x48058a8
        public override void Apply(SpriteRenderer target)
        {
            target.sprite = _sprite;
        }

        // PORTED_RVA: 0x48058c8
        public override void Take(SpriteRenderer target)
        {
            _sprite = target.sprite;
        }

        // PORTED_RVA: 0x48058f8
        public StateSpriteRendererInfo()
        {
        }
    }
}

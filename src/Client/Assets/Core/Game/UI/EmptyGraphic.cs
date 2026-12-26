// PORTED_CLASS: Assets.Core.Game.UI.EmptyGraphic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class EmptyGraphic : Graphic
    {
        // PORTED_RVA: 0x47fc140
        // PORTED_RVA: 0x47fc148
        public override bool raycastTarget
        {
            get => base.raycastTarget;
            set
            {
                enabled = value;
                base.raycastTarget = value;
            }
        }

        // PORTED_RVA: 0x47fc178
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
        }

        // PORTED_RVA: 0x47fc190
        public EmptyGraphic()
        {
        }
    }
}

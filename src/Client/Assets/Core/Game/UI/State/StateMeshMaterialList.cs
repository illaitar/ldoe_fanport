// PORTED_CLASS: Assets.Core.Game.UI.State.StateMeshMaterialList
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.UI.State
{
    public class StateMeshMaterialList : StateElement<StateMeshMaterialList, StateMeshMaterialListInfo>
    {
        [SerializeField]
        private List<Renderer> _renderers;

        // PORTED_RVA: 0x4804e0c
        public IEnumerable<Renderer> Renderers => _renderers;

        // PORTED_RVA: 0x4804e14
        public void AddRenderer(Renderer newRenderer)
        {
            if (_renderers == null)
            {
                _renderers = new List<Renderer>();
            }

            _renderers.Add(newRenderer);
        }

        // PORTED_RVA: 0x4804f14
        public override void Reset()
        {
            Target = this;
        }

        // PORTED_RVA: 0x4804f58
        public StateMeshMaterialList()
        {
        }
    }
}

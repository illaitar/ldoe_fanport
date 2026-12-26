// PORTED_CLASS: Kefir.Runtime.UI.GraphicBake.GraphicBakeGroup
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Kefir.Runtime.UI.GraphicBake
{
    public class GraphicBakeGroup : Graphic
    {
        [SerializeField]
        private List<Graphic> _graphics = new List<Graphic>();

        // PORTED_RVA: 0x88abf04
        public List<Graphic> Graphics => _graphics;

        // PORTED_RVA: 0x88ac2a8
        public GraphicBakeGroup()
        {
        }

        // PORTED_RVA: 0x88abf0c
        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            GraphicBakeUtility.Collect(transform, _graphics, vertexHelper);
        }

        // PORTED_RVA: 0x88ac298
        public void Apply()
        {
            SetAllDirty();
        }
    }
}

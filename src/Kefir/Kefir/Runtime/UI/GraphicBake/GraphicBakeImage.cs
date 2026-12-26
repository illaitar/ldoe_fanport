// PORTED_CLASS: Kefir.Runtime.UI.GraphicBake.GraphicBakeImage
using UnityEngine;
using UnityEngine.UI;

namespace Kefir.Runtime.UI.GraphicBake
{
    public class GraphicBakeImage : Image, IGraphicBakeTarget
    {
        // PORTED_RVA: 0x88ac354
        public RectTransform RectTransform => rectTransform;

        // PORTED_RVA: 0x88ac35c
        public bool Enable => enabled;

        // PORTED_RVA: 0x88ac374
        public GraphicBakeImage()
        {
        }

        // PORTED_RVA: 0x88ac364
        public void GetVertices(VertexHelper vertexHelper)
        {
            OnPopulateMesh(vertexHelper);
        }
    }
}

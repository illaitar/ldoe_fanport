// PORTED_CLASS: Kefir.Runtime.UI.GraphicBake.IGraphicBakeTarget
using UnityEngine;
using UnityEngine.UI;

namespace Kefir.Runtime.UI.GraphicBake
{
    public interface IGraphicBakeTarget
    {
        RectTransform RectTransform { get; }
        bool Enable { get; }
        void GetVertices(VertexHelper vertexHelper);
    }
}

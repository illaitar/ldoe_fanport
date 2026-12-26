// PORTED_CLASS: Kefir.Unity.AtlasPacker.Runtime.ITextureProvider
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Kefir.Unity.AtlasPacker.Runtime
{
    public interface ITextureProvider
    {
        Texture2D GetTexture(int width, int height, GraphicsFormat format);
    }
}

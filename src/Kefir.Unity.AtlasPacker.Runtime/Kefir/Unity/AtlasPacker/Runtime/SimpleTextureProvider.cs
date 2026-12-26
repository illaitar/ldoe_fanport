// PORTED_CLASS: Kefir.Unity.AtlasPacker.Runtime.SimpleTextureProvider
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Kefir.Unity.AtlasPacker.Runtime
{
    public class SimpleTextureProvider : ITextureProvider
    {
        // PORTED_RVA: 0x8c504ec
        public SimpleTextureProvider()
        {
        }

        // PORTED_RVA: 0x8c51f60
        public Texture2D GetTexture(int width, int height, GraphicsFormat format)
        {
            return new Texture2D(width, height, format, TextureCreationFlags.DontInitializePixels | TextureCreationFlags.DontUploadUponCreate);
        }
    }
}

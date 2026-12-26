// PORTED_CLASS: Kefir.DynamicIcons.IPhotoBooth`1
using UnityEngine;

namespace Kefir.DynamicIcons
{
    public interface IPhotoBooth<TDescriptor>
    {
        void Shot(TDescriptor descriptor, Texture2D destination, bool allowCompression = true);
    }
}

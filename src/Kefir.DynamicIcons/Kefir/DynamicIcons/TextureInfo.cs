// PORTED_CLASS: Kefir.DynamicIcons.TextureInfo
using System;
using UnityEngine;

namespace Kefir.DynamicIcons
{
    [Serializable]
    public struct TextureInfo
    {
        // PORTED_RVA: 0x88aeb50
        // PORTED_RVA: 0x88aeb58
        public int Size { get; set; }

        // PORTED_RVA: 0x88aeb60
        // PORTED_RVA: 0x88aeb68
        public TextureFormat Format { get; set; }
    }
}

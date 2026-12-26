// PORTED_CLASS: DigitalOpus.MB.Core.MB_BlendShape2CombinedMap
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB_BlendShape2CombinedMap : MonoBehaviour
    {
        public SerializableSourceBlendShape2Combined srcToCombinedMap;

        // PORTED_RVA: 0x8d19974
        public SerializableSourceBlendShape2Combined GetMap()
        {
            if (srcToCombinedMap == null)
            {
                srcToCombinedMap = new SerializableSourceBlendShape2Combined();
            }
            return srcToCombinedMap;
        }

        // PORTED_RVA: 0x8d199ec
        public MB_BlendShape2CombinedMap()
        {
        }
    }
}

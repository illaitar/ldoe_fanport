// PORTED_CLASS: DigitalOpus.MB.Core.MB3_Comment
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_Comment : MonoBehaviour
    {
        [Multiline]
        public string comment;

        // PORTED_RVA: 0x8cd80b4
        public MB3_Comment()
        {
        }
    }
}

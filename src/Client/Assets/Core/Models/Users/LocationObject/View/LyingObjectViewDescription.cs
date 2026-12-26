// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.View.LyingObjectViewDescription
using System.Collections.Generic;
using System.Diagnostics;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject.View
{
    public class LyingObjectViewDescription : LocationObjectViewDescription
    {
        // PORTED_RVA: 0x608421c
        public string Addressable { get; }

        // PORTED_RVA: 0x6084224
        public LyingObjectViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Addressable = descrNode.GetString("addressable", "");
        }

        // PORTED_RVA: 0x60842c0
        [Conditional("UNITY_EDITOR")]
        private void DebugAddressables()
        {
        }
    }
}

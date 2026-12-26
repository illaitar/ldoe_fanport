// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.CheckMarkObjectComponentDescription
using System.Collections.Generic;
using System.Diagnostics;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class CheckMarkObjectComponentDescription : LocationObjectTriggerComponentDescription
    {
        // PORTED_RVA: 0x5faf004
        public string PrefabAddressables { get; }

        // PORTED_RVA: 0x5faf00c
        public CheckMarkObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PrefabAddressables = descrNode.GetString("prefab_addressables", string.Empty);
        }

        // PORTED_RVA: 0x5faf0a8
        [Conditional("UNITY_EDITOR")]
        private void DebugAddressables()
        {
        }
    }
}

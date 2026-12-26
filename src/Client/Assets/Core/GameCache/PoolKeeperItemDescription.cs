// PORTED_CLASS: Assets.Core.GameCache.PoolKeeperItemDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.GameCache
{
    public class PoolKeeperItemDescription : Description
    {
        // PORTED_RVA: 0x5b5649c
        public string AddressablesPath { get; }

        // PORTED_RVA: 0x5b564a4
        public PoolKeeperItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AddressablesPath = descrNode.GetString("addressables_path", "");
        }

        // PORTED_RVA: 0x5b56544
        private void DebugAddressables()
        {
        }
    }
}

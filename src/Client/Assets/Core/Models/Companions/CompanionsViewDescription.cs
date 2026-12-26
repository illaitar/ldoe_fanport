// PORTED_CLASS: Assets.Core.Models.Companions.CompanionsViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionsViewDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly Dictionary<string, CompanionViewDescription> _companions;

        // PORTED_RVA: 0x44f9504
        public CompanionsViewDescription(IDictionary<string, object> descrNode) : base(string.Empty, descrNode)
        {
            _companions = new Dictionary<string, CompanionViewDescription>();
            IDictionary<string, object> companionsNode = descrNode.TryGetNode("companions");
            if (companionsNode == null)
            {
                return;
            }

            foreach (string key in companionsNode.Keys)
            {
                _companions.Add(key, new CompanionViewDescription(key, companionsNode.GetNode(key)));
            }
        }

        // PORTED_RVA: 0x44f9944
        public bool TryGet(string companionId, out CompanionViewDescription view)
        {
            return _companions.TryGetValue(companionId, out view);
        }
    }
}

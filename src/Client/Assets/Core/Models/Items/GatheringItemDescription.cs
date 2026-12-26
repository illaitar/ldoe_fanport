// PORTED_CLASS: Assets.Core.Models.Items.GatheringItemDescription
using System.Collections.Generic;
using Assets.Core.Models.Tool;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Items
{
    public class GatheringItemDescription : WeaponItemDescription
    {
        private readonly ToolDescription _toolDescription;

        // PORTED_RVA: 0x5d540f4
        public ToolDescription ToolDescription => _toolDescription;

        // PORTED_RVA: 0x5d540fc
        public GatheringItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _toolDescription = References.Instance.Tools[descrNode.GetString("tool")];
        }
    }
}

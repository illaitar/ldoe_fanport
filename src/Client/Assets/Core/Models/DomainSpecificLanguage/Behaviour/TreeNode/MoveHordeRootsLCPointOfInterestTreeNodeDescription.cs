// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.MoveHordeRootsLCPointOfInterestTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class MoveHordeRootsLCPointOfInterestTreeNodeDescription : MoveToPointOfInterestTreeNodeDescriptionBase<MoveHordeRootsLCPointOfInterestTreeNode>
    {
        // PORTED_RVA: 0x4697d1c
        public string HordeRootsComponentId { get; }

        // PORTED_RVA: 0x4697d24
        public MoveHordeRootsLCPointOfInterestTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            HordeRootsComponentId = descrNode.GetString("horde_roots_component_id", string.Empty);
        }
    }
}

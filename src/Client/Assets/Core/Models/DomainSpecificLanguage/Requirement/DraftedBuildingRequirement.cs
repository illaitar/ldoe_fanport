// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DraftedBuildingRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Builder.Building.Views;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DraftedBuildingRequirement : Requirement
    {
        private readonly HashSet<string> _buildings;

        // PORTED_RVA: 0x4759488
        public DraftedBuildingRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _buildings = descrNode.GetHashSetString("buildings");
        }

        // PORTED_RVA: 0x4759524
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            StructureView draftedStructure = entity.Context.ModelView.BuilderModeModelView.DraftedStructure;
            if (draftedStructure == null)
            {
                return false;
            }
            return _buildings.Contains(draftedStructure.Id);
        }
    }
}

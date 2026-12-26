// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.WorkbenchHasFreeSkipsRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class WorkbenchHasFreeSkipsRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x477fa68
        public WorkbenchHasFreeSkipsRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x477facc
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Characters.CharacterModel character = entity.Get<global::Assets.Core.Models.Characters.CharacterModel>("character");
            if (character.UseTarget.Item is global::Assets.Core.Models.Builder.Building.WorkbenchFurnitureBuilding workbench)
            {
                return workbench.Workbench.GetFreeSkipsCount() > 0;
            }
            return false;
        }
    }
}

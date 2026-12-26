// PORTED_CLASS: Assets.Core.Manager.ModelViews.SkillButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class SkillButtonModelState : ButtonModelState
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x584a134
        public string IconId { get; }

        // PORTED_RVA: 0x584a13c
        public SkillButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IconId = descrNode.GetString("icon", "");
            _requirement = References.Instance.Requirements[descrNode.GetString("requirement_id", "true_requirement")].Requirement;
        }

        // PORTED_RVA: 0x584a304
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return _requirement.Check(character, context.StandardArguments);
        }
    }
}

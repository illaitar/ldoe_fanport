// PORTED_CLASS: Assets.Core.Manager.ModelViews.SwitchBaseButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class SwitchBaseButtonModelState : ButtonModelState
    {
        private readonly IRequirement _requirement;
        private readonly IRequirement _animationRequirement;

        // PORTED_RVA: 0x584e7ec
        public string IconId { get; }

        // PORTED_RVA: 0x584e7f4
        public IRequirement AnimationRequirement => _animationRequirement;

        // PORTED_RVA: 0x584e7fc
        public SwitchBaseButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IconId = descrNode.GetString("icon", "");
            _requirement = References.Instance.Requirements[descrNode.GetString("requirement_id", "true_requirement")].Requirement;
            _animationRequirement = References.Instance.Requirements[descrNode.GetString("animation_requirement_id", "false_requirement")].Requirement;
        }

        // PORTED_RVA: 0x584eab4
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return _requirement.Check(character, context.StandardArguments);
        }
    }
}

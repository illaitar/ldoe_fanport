// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TrophyRoadPremiumRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TrophyRoadPremiumRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly bool _isPlus;

        // PORTED_RVA: 0x477e060
        public TrophyRoadPremiumRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _isPlus = global::Extensions.RawNodeExtension.GetBool(descrNode, "is_plus");
        }

        // PORTED_RVA: 0x477e0f8
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            (bool hasPremium, bool isPlus, _) = entity.Context.Player.TrophyRoad.GetRawPremiumData();
            return hasPremium && isPlus == _isPlus;
        }
    }
}

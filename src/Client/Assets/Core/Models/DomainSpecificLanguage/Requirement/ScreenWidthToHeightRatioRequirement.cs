// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ScreenWidthToHeightRatioRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ScreenWidthToHeightRatioRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RoomRequirement
    {
        private readonly float _minWidthToHeightRatio;
        private readonly float _maxWidthToHeightRatio;

        // PORTED_RVA: 0x4777344
        public ScreenWidthToHeightRatioRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _minWidthToHeightRatio = global::Extensions.RawNodeExtension.GetFloat(descrNode, "min_width_to_height_ratio");
            _maxWidthToHeightRatio = global::Extensions.RawNodeExtension.GetFloat(descrNode, "max_width_to_height_ratio");
        }

        // PORTED_RVA: 0x47773e0
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            float ratio = (float)global::UnityEngine.Screen.width / (float)global::UnityEngine.Screen.height;
            return ratio > _minWidthToHeightRatio && ratio < _maxWidthToHeightRatio;
        }
    }
}

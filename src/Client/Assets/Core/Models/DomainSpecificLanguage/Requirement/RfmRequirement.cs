// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RfmRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class RfmRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly global::System.Collections.Generic.HashSet<string> _rfmCategories;

        // PORTED_RVA: 0x4776a24
        public RfmRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _rfmCategories = global::Extensions.RawNodeExtension.GetHashSetString(descrNode, "rfm_categories");
        }

        // PORTED_RVA: 0x4776abc
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Rfm.RfmModel rfmModel = entity.Get<global::Assets.Core.Models.Rfm.RfmModel>("rfm");
            return rfmModel != null && _rfmCategories.Contains(rfmModel.CurrentGroupId);
        }
    }
}

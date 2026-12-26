// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ResourceAmountRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ResourceAmountRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _amount;

        // PORTED_RVA: 0x4775e38
        public string Resource { get; }

        // PORTED_RVA: 0x4775e40
        public ResourceAmountRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resource = global::Extensions.RawNodeExtension.GetString(descrNode, "resource", string.Empty);
            _amount = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(
                global::Extensions.RawNodeExtension.GetValue(descrNode, "amount", (object)0));
        }

        // PORTED_RVA: 0x4776018
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Resources.IResource resource = GetResource(entity, arguments);
            return resource.GetAmount() >= _amount.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x4776178
        protected virtual global::Assets.Core.Models.Resources.IResource GetResource(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return entity.Get<global::Assets.Core.Models.Resources.IResourceCollection>("resources")[Resource];
        }
    }
}

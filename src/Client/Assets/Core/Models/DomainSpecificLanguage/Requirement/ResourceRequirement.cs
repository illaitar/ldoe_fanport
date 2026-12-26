// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ResourceRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ResourceRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _resource;
        protected readonly global::Extensions.DoublePrivate _amount;

        // PORTED_RVA: 0x47762d0
        public string ResourceId => _resource;

        // PORTED_RVA: 0x47762d8
        public ResourceRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = global::Extensions.RawNodeExtension.GetString(descrNode, "resource", string.Empty);
            _amount = new global::Extensions.DoublePrivate(global::Extensions.RawNodeExtension.GetFloat(descrNode, "amount"));
        }

        // PORTED_RVA: 0x4776400
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Resources.IResource resource = GetResource(entity, arguments);
            if (resource == null)
            {
                return false;
            }
            return resource.GetAmount() >= _amount.GetValue();
        }

        // PORTED_RVA: 0x4776650
        private void DebugResource(global::Assets.Core.Models.Resources.IResource resource)
        {
        }

        // PORTED_RVA: 0x47764dc
        protected global::Assets.Core.Models.Resources.IResource GetResource(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Resources.IResourceCollection resources = entity.Get<global::Assets.Core.Models.Resources.IResourceCollection>("resources");
            return resources.TryGetValue(_resource, out global::Assets.Core.Models.Resources.IResource resource) ? resource : null;
        }
    }
}

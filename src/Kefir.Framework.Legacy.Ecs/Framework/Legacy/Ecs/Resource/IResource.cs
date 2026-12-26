// PORTED_CLASS: Framework.Legacy.Ecs.Resource.IResource
namespace Framework.Legacy.Ecs.Resource
{
    public interface IResource : global::Framework.Legacy.Ecs.Model.IDescribedModel<global::Framework.Legacy.Ecs.Resource.IResourceDescription>, global::Framework.Legacy.Ecs.Model.IModel, global::Framework.Legacy.Core.Property.IProperty, global::Framework.Legacy.Core.Identified.IIdentified, global::Framework.Legacy.Core.Described.IDescribed<global::Framework.Legacy.Ecs.Resource.IResourceDescription>
    {
        event global::Framework.Legacy.Ecs.Resource.ResourceChangedHandler AmountChanged;
        long Amount { get; set; }
    }
}

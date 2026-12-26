// PORTED_CLASS: Framework.Legacy.Ecs.String.IString
namespace Framework.Legacy.Ecs.String
{
    public interface IString : global::Framework.Legacy.Ecs.Model.IDescribedModel<global::Framework.Legacy.Ecs.String.IStringDescription>, global::Framework.Legacy.Ecs.Model.IModel, global::Framework.Legacy.Core.Property.IProperty, global::Framework.Legacy.Core.Identified.IIdentified, global::Framework.Legacy.Core.Described.IDescribed<global::Framework.Legacy.Ecs.String.IStringDescription>
    {
        event global::Framework.Legacy.Ecs.String.StringChangedHandler StringChanged;
        string Value { get; }
    }
}

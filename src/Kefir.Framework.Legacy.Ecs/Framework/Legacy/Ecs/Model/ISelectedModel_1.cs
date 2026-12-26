// PORTED_CLASS: Framework.Legacy.Ecs.Model.ISelectedModel`1
namespace Framework.Legacy.Ecs.Model
{
    public interface ISelectedModel<T> : global::Framework.Legacy.Ecs.Model.IModel, global::Framework.Legacy.Core.Property.IProperty, global::Framework.Legacy.Core.Identified.IIdentified where T : class, global::Framework.Legacy.Core.Identified.IIdentified
    {
        event global::Framework.Legacy.Ecs.Model.SelectedChangedHandler<T> ValueChanged;
        T Value { get; }
    }
}

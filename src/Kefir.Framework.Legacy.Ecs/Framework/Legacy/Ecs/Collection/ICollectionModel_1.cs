// PORTED_CLASS: Framework.Legacy.Ecs.Collection.ICollectionModel`1
namespace Framework.Legacy.Ecs.Collection
{
    public interface ICollectionModel<T> : global::System.Collections.Generic.IEnumerable<T>, global::System.Collections.IEnumerable, global::Framework.Legacy.Core.Collection.IDictionaryCollection<T>, global::Framework.Legacy.Ecs.Model.IModel, global::Framework.Legacy.Core.Property.IProperty, global::Framework.Legacy.Core.Identified.IIdentified where T : global::Framework.Legacy.Ecs.Model.IModel
    {
        event global::Framework.Legacy.Ecs.Collection.KeyModelsHandler<T> Added;
        event global::Framework.Legacy.Ecs.Collection.KeyModelsHandler<T> Removed;
        int Count { get; }
    }
}

// PORTED_CLASS: Framework.Legacy.Ecs.Collection.IModels`1
namespace Framework.Legacy.Ecs.Collection
{
    public interface IModels<T> : global::Framework.Legacy.Core.Collection.IReadOnlyCollection<T>, global::System.Collections.Generic.IEnumerable<T>, global::System.Collections.IEnumerable, global::Framework.Legacy.Core.Collection.IDictionaryCollection<T>, global::Framework.Legacy.Core.Collection.IListCollection<T>, global::Framework.Legacy.Core.Collection.IIndexedCollection, global::Framework.Legacy.Ecs.Model.IModel, global::Framework.Legacy.Core.Property.IProperty, global::Framework.Legacy.Core.Identified.IIdentified where T : global::Framework.Legacy.Ecs.Model.IModel
    {
    }
}

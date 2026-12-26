// PORTED_CLASS: Framework.Legacy.Ecs.Entity.IEntity
namespace Framework.Legacy.Ecs.Entity
{
    public interface IEntity : global::Framework.Legacy.Ecs.Model.IDescribedModel<global::Framework.Legacy.Ecs.Entity.IEntityDescription>, global::Framework.Legacy.Ecs.Model.IModel, global::Framework.Legacy.Core.Property.IProperty, global::Framework.Legacy.Core.Identified.IIdentified, global::Framework.Legacy.Core.Described.IDescribed<global::Framework.Legacy.Ecs.Entity.IEntityDescription>
    {
        global::Framework.Legacy.Ecs.EntityContext.IEntityContext Context { get; }
        T Get<T>(string key) where T : global::Framework.Legacy.Ecs.Model.IModel;
        bool TryGet<T>(string key, out T property) where T : global::Framework.Legacy.Ecs.Model.IModel;
    }
}

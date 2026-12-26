// PORTED_CLASS: Framework.Legacy.Ecs.SubConfig.ISubConfig
namespace Framework.Legacy.Ecs.SubConfig
{
    public interface ISubConfig
    {
        void Factory(global::Framework.Legacy.Core.Factories.IRegisterFactories factories);
        void Decoder(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Core.Decoder.IDecoder> factory);
        void Encoder(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Core.Encoder.IEncoder> factory);
        void Strategy(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Ecs.Strategy.IStrategy> factory);
        void EntityDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Ecs.Entity.IEntityDescription> factory);
        void Entity(global::Framework.Legacy.Core.Factory.IDescribedFactory<global::Framework.Legacy.Ecs.Entity.IEntity, global::Framework.Legacy.Ecs.EntityContext.IEntityContext> factory);
        void SystemDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Ecs.System.ISystemDescription> factory);
        void System(global::Framework.Legacy.Core.Factory.IDescribedFactory<global::Framework.Legacy.Ecs.System.ISystem, global::Framework.Legacy.Ecs.EntityContext.IEntityContext> factory);
        void UpdateSystem(global::Framework.Legacy.Core.Factory.IDescribedFactory<global::Framework.Legacy.Ecs.System.IUpdateSystem, global::Framework.Legacy.Ecs.EntityContext.IEntityContext> factory);
        void Seed(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Ecs.Seed.ISeed> factory);
        void RandomDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Ecs.Random.IRandomDescription> factory);
        void ResourceDescription(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Ecs.Resource.IResourceDescription> factory);
        void Resource(global::Framework.Legacy.Ecs.Factory.ITypedModelFactory<global::Framework.Legacy.Ecs.Resource.IResource> factory);
    }
}

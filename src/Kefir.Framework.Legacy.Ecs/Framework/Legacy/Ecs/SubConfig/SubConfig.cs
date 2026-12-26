// PORTED_CLASS: Framework.Legacy.Ecs.SubConfig.SubConfig
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Factories;
using Framework.Legacy.Core.Factory;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Factory;
using Framework.Legacy.Ecs.Random;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Ecs.Seed;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Ecs.System;

namespace Framework.Legacy.Ecs.SubConfig
{
    public abstract class SubConfig : ISubConfig
    {
        // PORTED_RVA: 0x88f4a60
        protected SubConfig()
        {
        }

        // PORTED_RVA: 0x88f5de0
        public virtual void Factory(IRegisterFactories factories)
        {
        }

        // PORTED_RVA: 0x88f5de4
        public virtual void Decoder(ITypedDescriptionFactory<IDecoder> factory)
        {
        }

        // PORTED_RVA: 0x88f5de8
        public virtual void Encoder(ITypedDescriptionFactory<IEncoder> factory)
        {
        }

        // PORTED_RVA: 0x88f5dec
        public virtual void Strategy(ITypedDescriptionFactory<IStrategy> factory)
        {
        }

        // PORTED_RVA: 0x88f5df0
        public virtual void EntityDescription(ITypedDescriptionFactory<IEntityDescription> factory)
        {
        }

        // PORTED_RVA: 0x88f5df4
        public virtual void Entity(IDescribedFactory<IEntity, IEntityContext> factory)
        {
        }

        // PORTED_RVA: 0x88f5df8
        public virtual void SystemDescription(ITypedDescriptionFactory<ISystemDescription> factory)
        {
        }

        // PORTED_RVA: 0x88f5dfc
        public virtual void System(IDescribedFactory<ISystem, IEntityContext> factory)
        {
        }

        // PORTED_RVA: 0x88f5e00
        public virtual void UpdateSystem(IDescribedFactory<IUpdateSystem, IEntityContext> factory)
        {
        }

        // PORTED_RVA: 0x88f5e04
        public virtual void Seed(ITypedDescriptionFactory<ISeed> factory)
        {
        }

        // PORTED_RVA: 0x88f5e08
        public virtual void RandomDescription(ITypedDescriptionFactory<IRandomDescription> factory)
        {
        }

        // PORTED_RVA: 0x88f5e0c
        public virtual void ResourceDescription(ITypedDescriptionFactory<IResourceDescription> factory)
        {
        }

        // PORTED_RVA: 0x88f5e10
        public virtual void Resource(ITypedModelFactory<IResource> factory)
        {
        }
    }
}

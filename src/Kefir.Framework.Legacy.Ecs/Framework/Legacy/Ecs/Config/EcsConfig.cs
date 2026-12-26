// PORTED_CLASS: Framework.Legacy.Ecs.Config.EcsConfig
using System.Collections.Generic;
using Framework.Legacy.Core.Config;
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
using Framework.Legacy.Ecs.SubConfig;
using Framework.Legacy.Ecs.System;

namespace Framework.Legacy.Ecs.Config
{
    public class EcsConfig : CompositeConfig<ISubConfig>
    {
        // PORTED_RVA: 0x88f8828
        public EcsConfig(IEnumerable<ISubConfig> configs)
            : base(configs)
        {
        }

        // PORTED_RVA: 0x88f8880
        public override void Factory(IRegisterFactories factories)
        {
            TypedDescriptionFactory<IDecoder> decoderFactory = new TypedDescriptionFactory<IDecoder>();
            factories.Register(decoderFactory);
            Decoder(decoderFactory);

            TypedDescriptionFactory<IEncoder> encoderFactory = new TypedDescriptionFactory<IEncoder>();
            factories.Register(encoderFactory);
            Encoder(encoderFactory);

            TypedDescriptionFactory<IStrategy> strategyFactory = new TypedDescriptionFactory<IStrategy>();
            factories.Register(strategyFactory);
            Strategy(strategyFactory);

            TypedDescriptionFactory<IEntityDescription> entityDescriptionFactory = new TypedDescriptionFactory<IEntityDescription>();
            factories.Register(entityDescriptionFactory);
            EntityDescription(entityDescriptionFactory);

            DescribedFactory<IEntity, IEntityContext> entityFactory = new DescribedFactory<IEntity, IEntityContext>();
            factories.Register(encoderFactory);
            Entity(entityFactory);

            TypedDescriptionFactory<ISystemDescription> systemDescriptionFactory = new TypedDescriptionFactory<ISystemDescription>();
            factories.Register(systemDescriptionFactory);
            SystemDescription(systemDescriptionFactory);

            DescribedFactory<ISystem, IEntityContext> systemFactory = new DescribedFactory<ISystem, IEntityContext>();
            factories.Register(systemFactory);
            System(systemFactory);

            DescribedFactory<IUpdateSystem, IEntityContext> updateSystemFactory = new DescribedFactory<IUpdateSystem, IEntityContext>();
            factories.Register(updateSystemFactory);
            UpdateSystem(updateSystemFactory);

            TypedDescriptionFactory<ISeed> seedFactory = new TypedDescriptionFactory<ISeed>();
            factories.Register(seedFactory);
            Seed(seedFactory);

            TypedDescriptionFactory<IRandomDescription> randomDescriptionFactory = new TypedDescriptionFactory<IRandomDescription>();
            factories.Register(randomDescriptionFactory);
            RandomDescription(randomDescriptionFactory);

            TypedDescriptionFactory<IResourceDescription> resourceDescriptionFactory = new TypedDescriptionFactory<IResourceDescription>();
            factories.Register(resourceDescriptionFactory);
            ResourceDescription(resourceDescriptionFactory);

            TypedModelFactory<IResource> resourceFactory = new TypedModelFactory<IResource>();
            factories.Register(resourceFactory);
            Resource(resourceFactory);

            foreach (ISubConfig config in _configs)
            {
                config.Factory(factories);
            }
        }

        // PORTED_RVA: 0x88f9574
        private void Decoder(ITypedDescriptionFactory<IDecoder> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.Decoder(factory);
            }
        }

        // PORTED_RVA: 0x88f9898
        private void Encoder(ITypedDescriptionFactory<IEncoder> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.Encoder(factory);
            }
        }

        // PORTED_RVA: 0x88f9bbc
        private void Strategy(ITypedDescriptionFactory<IStrategy> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.Strategy(factory);
            }
        }

        // PORTED_RVA: 0x88f9ee0
        private void EntityDescription(ITypedDescriptionFactory<IEntityDescription> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.EntityDescription(factory);
            }
        }

        // PORTED_RVA: 0x88fa204
        private void Entity(IDescribedFactory<IEntity, IEntityContext> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.Entity(factory);
            }
        }

        // PORTED_RVA: 0x88fa528
        private void SystemDescription(ITypedDescriptionFactory<ISystemDescription> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.SystemDescription(factory);
            }
        }

        // PORTED_RVA: 0x88fa84c
        private void System(IDescribedFactory<ISystem, IEntityContext> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.System(factory);
            }
        }

        // PORTED_RVA: 0x88fab70
        private void UpdateSystem(IDescribedFactory<IUpdateSystem, IEntityContext> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.UpdateSystem(factory);
            }
        }

        // PORTED_RVA: 0x88fae94
        private void Seed(ITypedDescriptionFactory<ISeed> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.Seed(factory);
            }
        }

        // PORTED_RVA: 0x88fb1b8
        private void RandomDescription(ITypedDescriptionFactory<IRandomDescription> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.RandomDescription(factory);
            }
        }

        // PORTED_RVA: 0x88fb4dc
        private void ResourceDescription(ITypedDescriptionFactory<IResourceDescription> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.ResourceDescription(factory);
            }
        }

        // PORTED_RVA: 0x88fb800
        private void Resource(ITypedModelFactory<IResource> factory)
        {
            foreach (ISubConfig config in _configs)
            {
                config.Resource(factory);
            }
        }
    }
}

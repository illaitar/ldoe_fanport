// PORTED_CLASS: Models.Factory.EntityFactory
using System;
using Framework.Legacy.Core.Factory;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;

namespace Models.Factory
{
    public class EntityFactory : RegisterFactory<IEntity, Tuple<string, IEntityDescription, IEntityContext>>, IEntityFactory, IRegisterFactory<IEntity, Tuple<string, IEntityDescription, IEntityContext>>, IFactory<IEntity, Tuple<string, IEntityDescription, IEntityContext>>
    {
        // PORTED_RVA: 0x8c13e00
        protected override string GetType(Tuple<string, IEntityDescription, IEntityContext> argument)
        {
            return argument.Item2.Id;
        }

        // PORTED_RVA: 0x8c13eb0
        public EntityFactory()
        {
        }
    }
}

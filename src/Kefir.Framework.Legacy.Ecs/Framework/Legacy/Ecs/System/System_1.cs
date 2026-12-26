// PORTED_CLASS: Framework.Legacy.Ecs.System.System`1
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;

namespace Framework.Legacy.Ecs.System
{
    public abstract class System<T> : Described<T>, ISystem, IIdentified where T : ISystemDescription
    {
        protected readonly IEntityContext _context;

        // PORTED_RVA: 0x7b9e164
        protected System(string id, T description, IEntityContext context)
            : base(id, description)
        {
            _context = context;
        }

        public abstract void Add(IEntity entity);
        public abstract void Remove(IEntity entity);
    }
}

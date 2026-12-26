// PORTED_CLASS: Framework.Legacy.Ecs.System.UpdateSystem`1
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Tick;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;

namespace Framework.Legacy.Ecs.System
{
    public abstract class UpdateSystem<T> : System<T>, IUpdateSystem, ISystem, IIdentified where T : ISystemDescription
    {
        protected readonly ICollection<IEntity> _entities = new HashSet<IEntity>();
        private readonly ICollection<Action> _commands = new List<Action>();

        // PORTED_RVA: 0x7cf0514
        protected UpdateSystem(string id, T description, IEntityContext context)
            : base(id, description, context)
        {
        }

        // PORTED_RVA: 0x7cf0624
        // PORTED_RVA: 0x69c14e4
        // PORTED_RVA: 0x69c14ec
        public override void Add(IEntity entity)
        {
            _commands.Add(() => _entities.Add(entity));
        }

        // PORTED_RVA: 0x7cf076c
        // PORTED_RVA: 0x69c3e80
        // PORTED_RVA: 0x69c3e88
        public override void Remove(IEntity entity)
        {
            _commands.Add(() => _entities.Remove(entity));
        }

        // PORTED_RVA: 0x7cf08b4
        public void Update(ITick tick)
        {
            foreach (Action command in _commands)
            {
                command();
            }
            _commands.Clear();
            Tick(tick);
        }

        protected abstract void Tick(ITick tick);
    }
}

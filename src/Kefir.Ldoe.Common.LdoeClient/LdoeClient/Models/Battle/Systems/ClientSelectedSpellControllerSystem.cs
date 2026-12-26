// PORTED_CLASS: LdoeClient.Models.Battle.Systems.ClientSelectedSpellControllerSystem
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.System;
using Framework.Legacy.Ecs.Timers;
using Models.Model.SelectedSpellCastController;
using Models.Model.Spell;
using Models.SpellCastController;

namespace LdoeClient.Models.Battle.Systems
{
    public class ClientSelectedSpellControllerSystem : System<ClientSelectedSpellControllerSystemDescription>
    {
        private readonly ITimers _timers;

        // PORTED_RVA: 0x8a0bd74
        public ClientSelectedSpellControllerSystem(string id, ClientSelectedSpellControllerSystemDescription description, IEntityContext context)
            : base(id, description, context)
        {
            _timers = context.Timers;
        }

        // PORTED_RVA: 0x8a1ae14
        public override void Add(IEntity entity)
        {
            ISelectedSpell selectedSpell = GetSelectedSpell(entity);
            ISelectedSpellCastController controller = GetSelectedSpellCastController(entity);
            controller.Value = new ClientSpellCastController(selectedSpell, _timers);
        }

        // PORTED_RVA: 0x8a1b0b4
        public override void Remove(IEntity entity)
        {
            GetSelectedSpellCastController(entity).Value = null;
        }

        // PORTED_RVA: 0x8a1af14
        private ISelectedSpell GetSelectedSpell(IEntity entity)
        {
            return entity.Get<ISelectedSpell>("sp");
        }

        // PORTED_RVA: 0x8a1afe4
        private ISelectedSpellCastController GetSelectedSpellCastController(IEntity entity)
        {
            return entity.Get<ISelectedSpellCastController>("spell_cast_controller");
        }
    }
}

// PORTED_CLASS: Models.SpellCastController.ClientSpellCastController
using Framework.Legacy.Ecs.Timers;
using Models.Model.Spell;

namespace Models.SpellCastController
{
    public class ClientSpellCastController : SpellCastController
    {
        // PORTED_RVA: 0x8ae9948
        public override bool IsClient => true;

        // PORTED_RVA: 0x8ae9950
        public override bool IsPrecastState => _selectedSpell.IsClientPrecastState(_timers.Now);

        // PORTED_RVA: 0x8ae9a70
        public override bool IsCastState => _selectedSpell.IsClientCastState(_timers.Now);

        // PORTED_RVA: 0x8ae9b90
        public override bool IsPostcastState => _selectedSpell.IsClientPostcastState(_timers.Now);

        // PORTED_RVA: 0x8ae9eb4
        public override long TimePastCastTs => _selectedSpell.ClientTimePastCastTs(_timers.Now);

        // PORTED_RVA: 0x8ae9900
        public ClientSpellCastController(ISelectedSpell selectedSpell, ITimers timers)
            : base(selectedSpell, timers)
        {
        }

        // PORTED_RVA: 0x8ae9cb0
        public override bool IsPrecastStateStartNow(long now)
        {
            return _selectedSpell.IsClientPrecastStateStartNow(now);
        }

        // PORTED_RVA: 0x8ae9d5c
        public override bool IsCastStateStartNow(long now)
        {
            return _selectedSpell.IsClientCastStateStartNow(now);
        }

        // PORTED_RVA: 0x8ae9e08
        public override bool IsCastStateFirstTickStartNow(long now)
        {
            return _selectedSpell.IsClientCastStateFirstTickStartNow(now);
        }
    }
}

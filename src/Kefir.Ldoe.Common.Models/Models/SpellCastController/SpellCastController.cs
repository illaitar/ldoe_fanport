// PORTED_CLASS: Models.SpellCastController.SpellCastController
using Framework.Legacy.Ecs.Timers;
using Models.Model.Spell;

namespace Models.SpellCastController
{
    public abstract class SpellCastController : ISpellCastController
    {
        protected readonly ISelectedSpell _selectedSpell;
        protected readonly ITimers _timers;

        // PORTED_RVA: 0x8ae9fd4
        public ISpellDescription SpellDescription => _selectedSpell.SpellDescription;

        // PORTED_RVA: 0x8aea078
        public bool IsActive => !_selectedSpell.IsCompleted && !_selectedSpell.IsInterrupted && _selectedSpell.SpellDescription != null;

        public abstract bool IsClient { get; }

        public abstract bool IsPrecastState { get; }

        public abstract bool IsCastState { get; }

        public abstract bool IsPostcastState { get; }

        public abstract long TimePastCastTs { get; }

        // PORTED_RVA: 0x8ae9904
        protected SpellCastController(ISelectedSpell selectedSpell, ITimers timers)
        {
            _selectedSpell = selectedSpell;
            _timers = timers;
        }

        public abstract bool IsPrecastStateStartNow(long now);

        public abstract bool IsCastStateStartNow(long now);

        public abstract bool IsCastStateFirstTickStartNow(long now);

        // PORTED_RVA: 0x8aea200
        public void MarkInterrupt()
        {
            _selectedSpell.MarkInterrupt();
        }
    }
}

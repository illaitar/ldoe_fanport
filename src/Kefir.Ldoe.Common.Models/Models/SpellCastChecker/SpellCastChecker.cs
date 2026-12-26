// PORTED_CLASS: Models.SpellCastChecker.SpellCastChecker
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Utility.Logger;
using Models.Maths;
using Models.Model.CharacterDescription;
using Models.Model.Spell;
using Models.Model.SpellFilter;
using Models.Model.Spells;
using Models.SpellCastController;

namespace Models.SpellCastChecker
{
    public abstract class SpellCastChecker : ISpellCastChecker
    {
        private readonly ILogger _logger;

        // PORTED_RVA: 0x8aea2d4
        protected SpellCastChecker(ILogger logger)
        {
            _logger = logger;
        }

        // PORTED_RVA: 0x8aeadcc
        public bool CheckCommon(IEntity entity, ISpellDescription newSpellDescription, ISpellCastController spellCastController)
        {
            ICharacterDescription characterDescription = GetCharacterDescription(entity);
            if (!characterDescription.CheckSpell(newSpellDescription))
            {
                _logger.Debug("!characterDescription.CheckSpell(spellDescription)");
                return false;
            }
            if (characterDescription.IsDead(entity) || characterDescription.IsStunned(entity))
            {
                _logger.Debug("characterDescription.IsDead(entity) || characterDescription.IsStunned(entity)");
                return false;
            }
            if (spellCastController.IsPrecastState || spellCastController.IsCastState || spellCastController.IsPostcastState)
            {
                _logger.Debug("spellCastController.IsPrecastState || spellCastController.IsCastState || spellCastController.IsPostcastState");
                return false;
            }
            if (!newSpellDescription.CheckCooldown(entity, spellCastController.IsClient))
            {
                _logger.Debug("!newSpellDescription.CheckCooldown(entity, spellCastController.IsClient)");
                return false;
            }
            ISpells spells = GetSpells(entity);
            if (!newSpellDescription.Available && !spells.Check(newSpellDescription))
            {
                _logger.Debug("!newSpellDescription.Available && !spells.Check(newSpellDescription)");
                return false;
            }
            if (!characterDescription.IsPlayer)
            {
                return true;
            }
            ISpellFilters spellFilters = GetSpellFilters(entity);
            if (!spellFilters.Check(newSpellDescription))
            {
                _logger.Debug("!spellFilters.Check(newSpellDescription)");
                return false;
            }
            bool canCastInStealth = newSpellDescription.CanCastInStealth;
            bool canCastWithoutStealth = newSpellDescription.CanCastWithoutStealth;
            if (canCastInStealth && canCastWithoutStealth)
            {
                return true;
            }
            bool isInStealth = characterDescription.IsInStealth(entity);
            if ((canCastInStealth || !isInStealth) && (canCastWithoutStealth || isInStealth))
            {
                return true;
            }
            _logger.Debug("wrong stealth state");
            return false;
        }

        public abstract bool CheckAir(IEntity entity, ISpellDescription newSpellDescription);

        public abstract bool CheckUid(IEntity entity, ISpellDescription newSpellDescription, int targetUid);

        public abstract bool CheckPoint(IEntity entity, ISpellDescription newSpellDescription, Vector2D point);

        public abstract bool CheckInventorySlotUid(IEntity entity, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId);

        public abstract bool CheckInventorySlotPoint(IEntity entity, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId);

        // PORTED_RVA: 0x8aeb3dc
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
        }

        // PORTED_RVA: 0x8aeb524
        private ISpells GetSpells(IEntity entity)
        {
            return entity.Get<ISpells>("spells");
        }

        // PORTED_RVA: 0x8aeb5f4
        private ISpellFilters GetSpellFilters(IEntity entity)
        {
            return entity.Get<ISpellFilters>("spell_filters");
        }
    }
}

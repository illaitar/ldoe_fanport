// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DamageAreaStaticSlowLocationAction
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DamageAreaStaticSlowLocationAction : DamageAreaStaticLocationAction
    {
        private readonly float _slowValue;
        private readonly int _decreaseDurabilityValue;
        private readonly int _damageValue;
        private readonly IDictionary<CharacterModel, bool> _charactersSlowed = new Dictionary<CharacterModel, bool>();

        // PORTED_RVA: 0x4547a08
        public DamageAreaStaticSlowLocationAction(DamageAreaStaticSlowLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _slowValue = (float)_context.References.Amounts[description.SlowAmountId].Amount.Generate(_context.Player);
            _decreaseDurabilityValue = (int)_context.References.Amounts[description.DecreaseDurabilityAmountId].Amount.Generate(_context.Player);
            _damageValue = (int)_context.References.Amounts[description.DamageAmountId].Amount.Generate(_context.Player);
        }

        // PORTED_RVA: 0x4547e08
        protected override void Tick()
        {
            base.Tick();
            IEnumerable<CharacterModel> filtered = Description.DamageAvatarsFilter.GetFilteredOutCharacters(AttackHelper.GetAllCharacters(_context.LocationModel));
            foreach (CharacterModel character in filtered.Where(CheckDistance))
            {
                Damage(character, _damageValue);
                character.ChangeArmorDurability(-_decreaseDurabilityValue);
                SetCharacterSlowing(character, true);
            }

            foreach (CharacterModel character in filtered.Where(character => !CheckDistance(character)))
            {
                SetCharacterSlowing(character, false);
            }
        }

        // PORTED_RVA: 0x4548460
        private void SetCharacterSlowing(CharacterModel character, bool newSlowedValue)
        {
            bool current = _charactersSlowed.TryGetValue(character, out bool value) && value;
            if (current != newSlowedValue)
            {
                if (newSlowedValue)
                {
                    character.IncSpeedTrapState(_slowValue);
                    _charactersSlowed[character] = true;
                }
                else
                {
                    character.DecSpeedTrapState();
                    _charactersSlowed[character] = false;
                }
            }
        }

        // PORTED_RVA: 0x4548644
        protected override void Completed()
        {
            base.Completed();
            foreach (CharacterModel character in _charactersSlowed.Keys)
            {
                character.DecSpeedTrapState();
            }
            _charactersSlowed.Clear();
        }
    }
}

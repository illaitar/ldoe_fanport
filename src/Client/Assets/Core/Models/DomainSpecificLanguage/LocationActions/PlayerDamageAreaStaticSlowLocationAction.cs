// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PlayerDamageAreaStaticSlowLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PlayerDamageAreaStaticSlowLocationAction : PlayerDamageAreaStaticLocationAction
    {
        private readonly float _slowValue;
        private readonly int _decreaseDurabilityValue;
        private readonly int _damageValue;
        private bool _playerSlowed;

        // PORTED_RVA: 0x458bc28
        public PlayerDamageAreaStaticSlowLocationAction(PlayerDamageAreaStaticSlowLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _slowValue = (float)_context.References.Amounts[description.SlowAmountId].Amount.Generate(_context.Player);
            _decreaseDurabilityValue = (int)_context.References.Amounts[description.DecreaseDurabilityAmountId].Amount.Generate(_context.Player);
            _damageValue = (int)_context.References.Amounts[description.DamageAmountId].Amount.Generate(_context.Player);
        }

        // PORTED_RVA: 0x458bfdc
        protected override void Tick()
        {
            base.Tick();
            if (CheckDistance())
            {
                DamagePlayer(_damageValue);
                PlayerCharacter.ChangeArmorDurability(-_decreaseDurabilityValue);
                if (!_playerSlowed)
                {
                    PlayerCharacter.IncSpeedTrapState(_slowValue);
                    _playerSlowed = true;
                }

                return;
            }

            ClearPlayerSlowing();
        }

        // PORTED_RVA: 0x458c064
        private void ClearPlayerSlowing()
        {
            if (_playerSlowed)
            {
                PlayerCharacter.DecSpeedTrapState();
                _playerSlowed = false;
            }
        }

        // PORTED_RVA: 0x458c094
        protected override void Completed()
        {
            base.Completed();
            ClearPlayerSlowing();
        }
    }
}

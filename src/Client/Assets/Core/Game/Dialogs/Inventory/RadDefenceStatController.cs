// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.RadDefenceStatController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class RadDefenceStatController
    {
        private const float DURATION = 1f;
        private readonly global::Assets.Core.Models.Users.Player _player;
        private readonly global::Client.UI.Common.ResourceView.StatLabelComponent _radDefenceLabel;
        private float _timer = 1f;
        private global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _defenceAmount;
        private double _currentAmount;

        // PORTED_RVA: 0x506da84
        public RadDefenceStatController(global::Assets.Core.Models.Users.Player player, string radDefenceAmountId, global::Client.UI.Common.ResourceView.StatLabelComponent radDefenceLabel)
        {
            _player = player;
            _defenceAmount = _player.References.Amounts[radDefenceAmountId].Amount;
            _radDefenceLabel = radDefenceLabel;
        }

        // PORTED_RVA: 0x506dbb8
        public void Init()
        {
            _currentAmount = _defenceAmount.Generate(_player);
        }

        // PORTED_RVA: 0x506dc6c
        public void UpdateRadDefence()
        {
            _timer -= global::UnityEngine.Time.deltaTime;
            if (_timer > 0f)
            {
                return;
            }
            _timer = DURATION;
            UpdateValue();
        }

        // PORTED_RVA: 0x506dcb8
        private void UpdateValue()
        {
            double amount = _defenceAmount.Generate(_player);
            if (global::System.Math.Abs(amount - _currentAmount) > 0.01)
            {
                _radDefenceLabel.SetIntAnimationAmount((int)amount, amount - _currentAmount > 0.0);
                _currentAmount = amount;
            }
        }

        // PORTED_RVA: 0x506ddf4
        public void Dispose()
        {
        }
    }
}

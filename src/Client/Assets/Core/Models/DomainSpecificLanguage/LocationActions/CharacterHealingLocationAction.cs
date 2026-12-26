// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterHealingLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterHealingLocationAction : LocationActionBase<CharacterHealingLocationActionDescription>
    {
        private int _intervalCounter;
        private double _timer;
        private IResource _health;
        private IPlayerPerkSlot _playerPerkSlotLeft;
        private IPlayerPerkSlot _playerPerkSlotRight;

        // PORTED_RVA: 0x4534d4c
        public CharacterHealingLocationAction(
            CharacterHealingLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _health = owner.GetProperty<IResourceCollection>("stats")["health"];
            _playerPerkSlotLeft = context.Player.PerkSlots["left"];
            _playerPerkSlotRight = context.Player.PerkSlots["right"];
        }

        // PORTED_RVA: 0x4534f90
        private void OnHealthChanged(IResource resource, double oldValue, double newValue)
        {
            if (newValue <= 0.0)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4534ffc
        protected override void OnInit()
        {
            _playerPerkSlotLeft.Set += OnPerkSet;
            _playerPerkSlotRight.Set += OnPerkSet;
            _health.AmountChanged += OnHealthChanged;
        }

        // PORTED_RVA: 0x4535238
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x453523c
        protected override void Disposed()
        {
            _playerPerkSlotLeft.Set -= OnPerkSet;
            _playerPerkSlotRight.Set -= OnPerkSet;
            _health.AmountChanged -= OnHealthChanged;
        }

        // PORTED_RVA: 0x453547c
        private void OnPerkSet(IPlayerPerkSlot playerPerkSlot, string s)
        {
            Complete();
        }

        // PORTED_RVA: 0x45354c4
        public override void Update(double deltaTime)
        {
            _timer += deltaTime;
            if (_timer < Description.HealingInterval * _intervalCounter)
            {
                return;
            }

            double health = _health.GetAmount();
            if (health > 0.0)
            {
                _health.SetAmount(health + Description.HealthAmount);
            }

            _intervalCounter++;
            if (_timer >= Description.HealingCount * Description.HealingInterval)
            {
                Complete();
            }
        }
    }
}

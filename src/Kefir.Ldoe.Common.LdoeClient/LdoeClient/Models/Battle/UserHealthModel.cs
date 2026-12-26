// PORTED_CLASS: LdoeClient.Models.Battle.UserHealthModel
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Fields;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle
{
    public class UserHealthModel : HealthModel
    {
        private readonly ILongField _maxHealth;

        // PORTED_RVA: 0x8a19060
        public event MaxHealthValueChangedHandler MaxHealthValueChanged;

        // PORTED_RVA: 0x8a19204
        protected override int BaseMax => (int)_maxHealth.Value;

        // PORTED_RVA: 0x8a192ac
        public override int MaxHealth => (int)_maxHealth.Value;

        // PORTED_RVA: 0x8a19198
        public UserHealthModel(IEntity entity, ICharacterDescription characterDescription, IResourceField health, ILongField maxHealth)
            : base(entity, characterDescription, health)
        {
            _maxHealth = maxHealth;
        }

        // PORTED_RVA: 0x8a191c4
        private void MaxHealthOnValueChanged(string entityid, long oldValue, long newValue)
        {
            if (oldValue != newValue)
            {
                _currentMax = (int)newValue;
                SetCurrentProgress();
                MaxHealthValueChanged?.Invoke(_currentMax);
            }
        }

        // PORTED_RVA: 0x8a19354
        public override void AddListeners()
        {
            _maxHealth.ValueChanged += MaxHealthOnValueChanged;
            base.AddListeners();
        }

        // PORTED_RVA: 0x8a1944c
        public override void RemoveListeners()
        {
            _maxHealth.ValueChanged -= MaxHealthOnValueChanged;
            base.RemoveListeners();
        }
    }
}

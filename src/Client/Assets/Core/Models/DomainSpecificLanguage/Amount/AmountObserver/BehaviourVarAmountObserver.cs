// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.BehaviourVarAmountObserver
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public sealed class BehaviourVarAmountObserver : AmountObserver<IAmount>
    {
        private readonly CharacterModel _characterModel;

        // PORTED_RVA: 0x47ef188
        public BehaviourVarAmountObserver(IEntity entity, IAmount amount)
            : base(entity, amount)
        {
            _characterModel = (CharacterModel)entity;
        }

        // PORTED_RVA: 0x47ef238
        public override void Attach()
        {
            _characterModel.BehaviourVarChanged += OnBehaviourVarChanged;
        }

        // PORTED_RVA: 0x47ef2c8
        public override void Detach()
        {
            _characterModel.BehaviourVarChanged -= OnBehaviourVarChanged;
        }

        // PORTED_RVA: 0x47ef358
        private void OnBehaviourVarChanged()
        {
            CallChanged();
        }
    }
}

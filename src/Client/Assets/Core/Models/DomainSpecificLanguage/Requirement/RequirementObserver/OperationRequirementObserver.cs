// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.OperationRequirementObserver
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class OperationRequirementObserver : RequirementObserver<OperationRequirement>
    {
        private readonly IAmountObserver _first;
        private readonly IAmountObserver _second;
        private bool _completed;
        private readonly IAmount _firstAmount;
        private readonly IAmount _secondAmount;

        // PORTED_RVA: 0x47b7978
        public OperationRequirementObserver(IEntity entity, OperationRequirement requirement)
            : base(entity, requirement)
        {
            _firstAmount = _requirement.First;
            _secondAmount = _requirement.Second;
            _first = FactoryManager.Factory.Build<IAmountObserver>(_firstAmount.Type, entity, _firstAmount);
            _second = FactoryManager.Factory.Build<IAmountObserver>(_secondAmount.Type, entity, _secondAmount);
        }

        // PORTED_RVA: 0x47b7cf4
        protected override void OnAttach()
        {
            _first.Changed += OnAmountChanged;
            _second.Changed += OnAmountChanged;
            _first.Attach();
            _second.Attach();
            _completed = CheckCompleted();
        }

        // PORTED_RVA: 0x47b7f48
        private bool CheckCompleted()
        {
            return _requirement.Operation.Check(_firstAmount.Generate(_entity), _secondAmount.Generate(_entity));
        }

        // PORTED_RVA: 0x47b80fc
        private void OnAmountChanged(IAmountObserver observer)
        {
            bool completed = CheckCompleted();
            if (_completed != completed)
            {
                if (completed)
                {
                    CallCompleted();
                }
                else
                {
                    CallIncompleted();
                }
            }
            _completed = completed;
        }

        // PORTED_RVA: 0x47b818c
        protected override void OnDetach()
        {
            _first.Detach();
            _second.Detach();
            _first.Changed -= OnAmountChanged;
            _second.Changed -= OnAmountChanged;
        }
    }
}

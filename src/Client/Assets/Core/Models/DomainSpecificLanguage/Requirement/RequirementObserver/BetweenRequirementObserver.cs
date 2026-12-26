// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BetweenRequirementObserver
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class BetweenRequirementObserver : RequirementObserver<BetweenRequirement>
    {
        private readonly IList<IAmountObserver> _observers = new List<IAmountObserver>();
        private bool _completed;

        // PORTED_RVA: 0x4785d78
        public BetweenRequirementObserver(IEntity entity, BetweenRequirement requirement) : base(entity, requirement)
        {
            AddObserver(_requirement.Value);
            AddObserver(_requirement.Min);
            AddObserver(_requirement.Max);
        }

        // PORTED_RVA: 0x47860b4
        protected override void OnAttach()
        {
            foreach (IAmountObserver observer in _observers)
            {
                observer.Changed += OnAmountChanged;
                observer.Attach();
            }
            _completed = _requirement.Check(_entity);
        }

        // PORTED_RVA: 0x478649c
        protected override void OnDetach()
        {
            foreach (IAmountObserver observer in _observers)
            {
                observer.Detach();
                observer.Changed -= OnAmountChanged;
            }
        }

        // PORTED_RVA: 0x4785e6c
        private void AddObserver(IAmount amount)
        {
            if (amount == null)
            {
                return;
            }
            _observers.Add(FactoryManager.Factory.Build<IAmountObserver>(amount.Type, _entity, amount));
        }

        // PORTED_RVA: 0x4786868
        private void OnAmountChanged(IAmountObserver observer)
        {
            bool completed = _requirement.Check(_entity);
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
    }
}

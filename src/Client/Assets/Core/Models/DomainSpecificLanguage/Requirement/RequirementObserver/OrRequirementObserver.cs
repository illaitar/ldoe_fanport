// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.OrRequirementObserver
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class OrRequirementObserver : RequirementObserver<OrRequirement>
    {
        private IList<IRequirementObserver> _requirementObservers;
        private bool _isOrRequirementCompleted;

        // PORTED_RVA: 0x47b83d4
        public OrRequirementObserver(IEntity entity, OrRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b8434
        protected override void OnAttach()
        {
            _isOrRequirementCompleted = ThereIsTrueRequirement();
            _requirementObservers = new List<IRequirementObserver>();
            foreach (IRequirement requirement in _requirement.Requirements)
            {
                IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, _entity, requirement);
                observer.Completed += OnRequirementCompleted;
                observer.Incompleted += OnRequirementIncompleted;
                observer.Changed += OnRequirementChanged;
                observer.Attach();
                _requirementObservers.Add(observer);
            }
        }

        // PORTED_RVA: 0x47b8bc4
        private bool ThereIsTrueRequirement()
        {
            return _requirement.Requirements.Any(requirement => requirement.Check(_entity, _entity.Context.Arguments));
        }

        // PORTED_RVA: 0x47b8c6c
        private void OnRequirementCompleted(IRequirementObserver observer)
        {
            if (!_isOrRequirementCompleted)
            {
                _isOrRequirementCompleted = true;
                CallCompleted();
            }
        }

        // PORTED_RVA: 0x47b8cd0
        private void OnRequirementIncompleted(IRequirementObserver observer)
        {
            if (_isOrRequirementCompleted && !ThereIsTrueRequirement())
            {
                _isOrRequirementCompleted = false;
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47b8d3c
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            CallChanged(this);
        }

        // PORTED_RVA: 0x47b8d88
        protected override void OnDetach()
        {
            foreach (IRequirementObserver observer in _requirementObservers)
            {
                observer.Completed -= OnRequirementCompleted;
                observer.Incompleted -= OnRequirementIncompleted;
                observer.Changed -= OnRequirementChanged;
                observer.Detach();
            }
            _requirementObservers.Clear();
        }
    }
}

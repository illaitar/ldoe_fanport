// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.AndRequirementObserver
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class AndRequirementObserver : RequirementObserver<AndRequirement>
    {
        private IList<IRequirementObserver> _requirementObservers;
        private bool _isAndRequirementCompleted;

        // PORTED_RVA: 0x4783aa8
        public AndRequirementObserver(IEntity entity, AndRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x4783b08
        protected override void OnAttach()
        {
            _isAndRequirementCompleted = AreAllRequirementsTrue();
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

        // PORTED_RVA: 0x47842a4
        private bool AreAllRequirementsTrue()
        {
            return _requirement.Requirements.All(requirement => requirement.Check(_entity, _entity.Context.Arguments));
        }

        // PORTED_RVA: 0x478434c
        private void OnRequirementCompleted(IRequirementObserver observer)
        {
            if (!_isAndRequirementCompleted && AreAllRequirementsTrue())
            {
                _isAndRequirementCompleted = true;
                CallChanged(this);
                CallCompleted();
            }
        }

        // PORTED_RVA: 0x47843bc
        private void OnRequirementIncompleted(IRequirementObserver observer)
        {
            if (_isAndRequirementCompleted)
            {
                _isAndRequirementCompleted = false;
                CallChanged(this);
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x478441c
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            CallChanged(this);
        }

        // PORTED_RVA: 0x4784468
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

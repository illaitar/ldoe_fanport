// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ProducerIsActiveRequirementObserver
using Assets.Core.Models.Entity;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class ProducerIsActiveRequirementObserver : RequirementObserver<ProducerIsActiveRequirement>
    {
        private readonly ProducerManager _producerManager;

        // PORTED_RVA: 0x47bd880
        public ProducerIsActiveRequirementObserver(IEntity entity, ProducerIsActiveRequirement requirement)
            : base(entity, requirement)
        {
            _producerManager = _entity.Context.ProducerManager;
        }

        // PORTED_RVA: 0x47bd96c
        protected override void OnAttach()
        {
            _producerManager.OnStarted += OnProducerStarted;
            _producerManager.OnStopped += OnProducerOutcome;
            _producerManager.OnCompleted += OnProducerOutcome;
            _producerManager.OnFailed += OnProducerOutcome;
        }

        // PORTED_RVA: 0x47bdac0
        protected override void OnDetach()
        {
            _producerManager.OnStarted -= OnProducerStarted;
            _producerManager.OnStopped -= OnProducerOutcome;
            _producerManager.OnCompleted -= OnProducerOutcome;
            _producerManager.OnFailed -= OnProducerOutcome;
        }

        // PORTED_RVA: 0x47bdc14
        private void OnProducerStarted(ProducerHandle handle, Producer producer)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47bdc5c
        private void OnProducerOutcome(ProducerOutcomeEvent evt)
        {
            UpdateCompletedState();
        }
    }
}

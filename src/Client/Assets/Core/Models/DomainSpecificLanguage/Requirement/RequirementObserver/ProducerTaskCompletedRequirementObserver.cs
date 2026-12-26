// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ProducerTaskCompletedRequirementObserver
using System.Linq;
using Assets.Core.Models.Entity;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class ProducerTaskCompletedRequirementObserver : RequirementObserver<ProducerTaskCompletedRequirement>
    {
        private readonly ProducerManager _producerManager;
        private Producer _producer;

        // PORTED_RVA: 0x47bdca4
        public ProducerTaskCompletedRequirementObserver(IEntity entity, ProducerTaskCompletedRequirement requirement)
            : base(entity, requirement)
        {
            _producerManager = _entity.Context.ProducerManager;
        }

        // PORTED_RVA: 0x47bdd90
        protected override void OnAttach()
        {
            _producerManager.OnStarted += OnProducerStarted;
            _producerManager.OnStopped += OnProducerLifecycleEnded;
            _producerManager.OnCompleted += OnProducerLifecycleEnded;
            _producerManager.OnFailed += OnProducerLifecycleEnded;
            Producer producer = _producerManager.GetRunning(_requirement.ProducerId).FirstOrDefault();
            if (producer != null)
            {
                AttachProducer(producer);
            }
        }

        // PORTED_RVA: 0x47be07c
        protected override void OnDetach()
        {
            _producerManager.OnStarted -= OnProducerStarted;
            _producerManager.OnStopped -= OnProducerLifecycleEnded;
            _producerManager.OnCompleted -= OnProducerLifecycleEnded;
            _producerManager.OnFailed -= OnProducerLifecycleEnded;
            DetachProducer();
        }

        // PORTED_RVA: 0x47be328
        private void OnProducerStarted(ProducerHandle handle, Producer producer)
        {
            if (producer.Id != _requirement.ProducerId)
            {
                return;
            }
            AttachProducer(producer);
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47be3b8
        private void OnProducerLifecycleEnded(ProducerOutcomeEvent evt)
        {
            if (evt.DescriptionId != _requirement.ProducerId)
            {
                return;
            }
            if (_requirement.IsSatisfiedBySnapshot(evt.Snapshot))
            {
                CallCompleted();
            }
            else
            {
                UpdateCompletedState();
            }
            DetachProducer();
        }

        // PORTED_RVA: 0x47bdf28
        private void AttachProducer(Producer producer)
        {
            if (producer == null)
            {
                return;
            }
            DetachProducer();
            _producer = producer;
            _producer.OnTaskCompleted += OnTaskChanged;
            _producer.OnTaskStateChanged += OnTaskChanged;
            _producer.OnCompleted += OnProducerCompleted;
        }

        // PORTED_RVA: 0x47be1d8
        private void DetachProducer()
        {
            if (_producer == null)
            {
                return;
            }
            _producer.OnTaskCompleted -= OnTaskChanged;
            _producer.OnTaskStateChanged -= OnTaskChanged;
            _producer.OnCompleted -= OnProducerCompleted;
            _producer = null;
        }

        // PORTED_RVA: 0x47be474
        private void OnTaskChanged(Producer producer, ProducerTask task)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47be4bc
        private void OnProducerCompleted(Producer producer)
        {
            if (_requirement.IsSatisfiedByInstance(producer))
            {
                CallCompleted();
            }
            else
            {
                UpdateCompletedState();
            }
        }
    }
}

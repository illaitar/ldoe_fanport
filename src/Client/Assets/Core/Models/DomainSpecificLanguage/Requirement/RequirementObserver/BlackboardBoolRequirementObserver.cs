// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.BlackboardBoolRequirementObserver
using System.Linq;
using Assets.Core.Models.Entity;
using Kefir.Blackboard;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class BlackboardBoolRequirementObserver : RequirementObserver<BlackboardBoolRequirement>
    {
        private readonly string _producerId;
        private readonly string _key;
        private ProducerManager _producerManager;
        private BlackboardVariable _variable;

        // PORTED_RVA: 0x4786910
        public BlackboardBoolRequirementObserver(IEntity entity, BlackboardBoolRequirement requirement) : base(entity, requirement)
        {
            _producerId = requirement.ProducerId;
            _key = requirement.Key;
        }

        // PORTED_RVA: 0x4786998
        protected override void OnAttach()
        {
            _producerManager = _entity.Context.ProducerManager;
            if (_producerManager != null)
            {
                _producerManager.OnStarted += OnProducerStarted;
                _producerManager.OnCompleted += OnProducerFinished;
                _producerManager.OnFailed += OnProducerFinished;
                _producerManager.OnStopped += OnProducerFinished;
            }
            BindVariable(ResolveContext());
        }

        // PORTED_RVA: 0x4786e88
        protected override void OnDetach()
        {
            if (_producerManager != null)
            {
                _producerManager.OnStarted -= OnProducerStarted;
                _producerManager.OnCompleted -= OnProducerFinished;
                _producerManager.OnFailed -= OnProducerFinished;
                _producerManager.OnStopped -= OnProducerFinished;
                _producerManager = null;
            }
            UnbindVariable();
        }

        // PORTED_RVA: 0x47870b0
        private void OnProducerStarted(ProducerHandle handle, Producer producer)
        {
            if (!IsTargetProducer(producer))
            {
                return;
            }
            BindVariable(producer.Context);
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478715c
        private void OnProducerFinished(ProducerOutcomeEvent evt)
        {
            if (!IsTargetDescription(evt.DescriptionId))
            {
                return;
            }
            UnbindVariable();
            if (_requirement.IsSatisfiedBySnapshot(evt.Snapshot))
            {
                CallCompleted();
                return;
            }
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478712c
        private bool IsTargetProducer(Producer producer)
        {
            if (producer == null)
            {
                return false;
            }
            string id = producer.Id;
            if (string.IsNullOrEmpty(_producerId))
            {
                return false;
            }
            return id == _producerId;
        }

        // PORTED_RVA: 0x478720c
        private bool IsTargetDescription(string descriptionId)
        {
            if (string.IsNullOrEmpty(_producerId))
            {
                return false;
            }
            return descriptionId == _producerId;
        }

        // PORTED_RVA: 0x4786b8c
        private IProducerContext ResolveContext()
        {
            if (_producerManager == null || string.IsNullOrEmpty(_producerId))
            {
                return _entity.Context.Arguments?.Get<IProducerContext>("producer_context");
            }
            return _producerManager.GetRunning(_producerId).FirstOrDefault()?.Context;
        }

        // PORTED_RVA: 0x4786d44
        private void BindVariable(IProducerContext context)
        {
            BlackboardVariable variable = context?.GetVariable(_key);
            if (variable == _variable)
            {
                return;
            }
            UnbindVariable();
            if (variable == null)
            {
                return;
            }
            _variable = variable;
            _variable.OnChanged += OnVariableChanged;
        }

        // PORTED_RVA: 0x4787000
        private void UnbindVariable()
        {
            if (_variable == null)
            {
                return;
            }
            _variable.OnChanged -= OnVariableChanged;
            _variable = null;
        }

        // PORTED_RVA: 0x4787254
        private void OnVariableChanged(BlackboardVariable variable)
        {
            UpdateCompletedState();
        }
    }
}

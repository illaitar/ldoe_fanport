// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BlackboardBoolRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BlackboardBoolRequirement : Requirement
    {
        private readonly string _producerId;
        private readonly string _key;
        private readonly bool _value;

        // PORTED_RVA: 0x477fc88
        public string ProducerId => _producerId;

        // PORTED_RVA: 0x477fc90
        public string Key => _key;

        // PORTED_RVA: 0x477fc98
        public BlackboardBoolRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _producerId = descrNode.GetString("producer_id", "");
            _key = descrNode.GetString("key", "");
            _value = descrNode.GetBool("value", false);
        }

        // PORTED_RVA: 0x477fdbc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (string.IsNullOrEmpty(_producerId))
            {
                IProducerContext producerContext = arguments?.Get<IProducerContext>("producer_context");
                if (producerContext == null)
                {
                    return false;
                }
                return producerContext.Get<bool>(_key) == _value;
            }
            ProducerManager producerManager = entity?.Context?.ProducerManager;
            if (producerManager == null)
            {
                return false;
            }
            foreach (Producer producer in producerManager.GetRunningProducers(_producerId))
            {
                if (IsSatisfiedByInstance(producer))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4780044
        public bool IsSatisfiedByInstance(Producer producer)
        {
            if (producer == null)
            {
                return false;
            }
            if (!producer.Context.ContainsKey(_key))
            {
                return false;
            }
            return producer.Context.Get<bool>(_key) == _value;
        }

        // PORTED_RVA: 0x47801b8
        public bool IsSatisfiedBySnapshot(ProducerFinalSnapshot snapshot)
        {
            if (snapshot == null || snapshot.Context == null)
            {
                return false;
            }
            if (!snapshot.Context.ContainsKey(_key))
            {
                return false;
            }
            return snapshot.Context.Get<bool>(_key) == _value;
        }
    }
}

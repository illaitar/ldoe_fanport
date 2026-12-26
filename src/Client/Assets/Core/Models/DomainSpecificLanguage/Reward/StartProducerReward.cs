// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StartProducerReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class StartProducerReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _producerId;
        private readonly IReadOnlyDictionary<string, object> _overrides;
        private readonly string _scopeToken;
        private readonly bool _hasScope;
        private readonly ProducerScopeKind _scope;

        // PORTED_RVA: 0x4739058
        public StartProducerReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _producerId = descrNode.GetString("producer_id", string.Empty);
            _overrides = ProducerOverridesParser.Parse(descrNode);
            _scopeToken = descrNode.GetString("scope", string.Empty);
            _hasScope = ProducerScopeKinds.TryParse(_scopeToken, out _scope);
        }

        // PORTED_RVA: 0x4739160
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (!_hasScope)
            {
                string message = string.IsNullOrEmpty(_scopeToken)
                    ? "поле scope пустое, ожидалось одно из: caller, location, global"
                    : "scope '" + _scopeToken + "' неизвестен, ожидалось одно из: caller, location, global";
                logFunc(this, message);
            }

            return _hasScope;
        }

        // PORTED_RVA: 0x4739228
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (_hasScope && entity.Context.ProducerScopes != null)
            {
                IProducerContext producerContext = arguments?.Get<IProducerContext>("producer_context", null);
                ProducerScope callerScope = producerContext != null ? producerContext.Scope : default;
                if (entity.Context.ProducerScopes.TryResolve(_scope, callerScope, entity.Context.Location, "start_producer '" + _producerId + "'", out ProducerScope scope))
                {
                    entity.Context.ProducerManager.Start(_producerId, scope, new ProducerStartArgs(_overrides));
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}

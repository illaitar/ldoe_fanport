// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.BlackboardDataSerializationPolicy
using Kefir.Blackboard;
using Kefir.Blackboard.Serialization;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public sealed class BlackboardDataSerializationPolicy : IBlackboardSerializationPolicy
    {
        private readonly BlackboardData _data;
        private readonly Blackboard _current;

        // PORTED_RVA: 0x4675b94
        public BlackboardDataSerializationPolicy(BlackboardData data, Blackboard current)
        {
            _data = data;
            _current = current;
        }

        // PORTED_RVA: 0x4675bd8
        public bool ShouldSerialize(string key)
        {
            if (!_data.TryGetEntryKind(key, out _))
            {
                return true;
            }

            if (!_data.IsSerializable(key))
            {
                return false;
            }

            return !_data.MatchesDefault(key, _current);
        }
    }
}

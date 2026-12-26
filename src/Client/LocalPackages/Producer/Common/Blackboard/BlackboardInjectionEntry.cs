// PORTED_CLASS: LocalPackages.Producer.Common.Blackboard.BlackboardInjectionEntry
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour;
using Extensions;
using Kefir.Blackboard;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.Blackboard
{
    public sealed class BlackboardInjectionEntry
    {
        public const string JsonKey = "blackboard";
        private const string _sourceKey = "source";
        private readonly string _key;
        private readonly string _typeKey;
        private readonly string _source;
        private readonly bool _hasSource;
        private readonly IDictionary<string, object> _valueNode;

        // PORTED_RVA: 0x44d84dc
        public string Key => _hasSource ? _source : _key;

        // PORTED_RVA: 0x44d84f8
        public string TypeKey => _typeKey;

        // PORTED_RVA: 0x44d8500
        public bool HasSource => _hasSource;

        // PORTED_RVA: 0x44d8508
        public IDictionary<string, object> ValueNode => _valueNode;

        // PORTED_RVA: 0x44d8510
        public BlackboardInjectionEntry(IDictionary<string, object> data)
        {
            _key = data.GetString("key", string.Empty);
            _typeKey = data.GetString("type", string.Empty);
            _source = data.GetString(_sourceKey, string.Empty);
            _hasSource = !string.IsNullOrEmpty(_source);
            _valueNode = data;
        }

        // PORTED_RVA: 0x44d8640
        public void ApplyTo(CharacterModel character, IProducerContext context)
        {
            Apply(character, () => context.GetRawValue(_source));
        }

        // PORTED_RVA: 0x44d8888
        public void ApplyTo(CharacterModel character, global::Kefir.Blackboard.Blackboard source)
        {
            Apply(character, () =>
            {
                if (source != null && source.TryGetBoxed(_source, out object value))
                {
                    return (value, value != null ? value.GetType() : null);
                }

                return (null, null);
            });
        }

        // PORTED_RVA: 0x44d872c
        private void Apply(CharacterModel character, Func<(object, Type)> resolveSource)
        {
            string key = Key;
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            BlackboardSerializer serializer = BlackboardSerializer.Default;
            global::Kefir.Blackboard.Blackboard target = character.Blackboard;
            bool applied;
            if (_hasSource)
            {
                (object value, Type type) = resolveSource();
                applied = serializer.Registry.TrySetBoxed(type, value, key, target, BlackboardScope.Persistent);
            }
            else
            {
                applied = serializer.TryApplyEntry(_typeKey, _valueNode, key, target, BlackboardScope.Persistent);
            }

            if (!applied)
            {
                _ = _hasSource ? ("источник '" + _source + "'") : ("тип '" + _typeKey + "'");
            }
        }
    }
}

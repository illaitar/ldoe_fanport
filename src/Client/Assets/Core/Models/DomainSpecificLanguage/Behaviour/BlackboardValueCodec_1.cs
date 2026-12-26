// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.BlackboardValueCodec`1
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Kefir.Blackboard;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public sealed class BlackboardValueCodec<T> : IBlackboardValueCodec
    {
        private readonly Action<ISerializeWriter, T> _write;
        private readonly Func<IDictionary<string, object>, T> _read;

        // PORTED_RVA: 0x80d5244
        public BlackboardValueCodec(Action<ISerializeWriter, T> write, Func<IDictionary<string, object>, T> read)
        {
            _write = write;
            _read = read;
        }

        // PORTED_RVA: 0x80d5288
        public void Write(ISerializeWriter writer, BlackboardVariable variable)
        {
            _write(writer, ((BlackboardVariable<T>)variable).Value);
        }

        // PORTED_RVA: 0x80d5348
        public void ReadInto(IDictionary<string, object> entryNode, Blackboard target, string key, BlackboardScope scope)
        {
            target.SetValue(key, _read(entryNode), scope);
        }
    }
}

// PORTED_CLASS: LdoeClient.Callbacks.ClanSearchCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class ClanSearchCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly string _name;
        private readonly Action<string, IValue> _complete;
        private readonly Action<IValue> _fail;

        // PORTED_RVA: 0x8a8443c
        public ClanSearchCallbacks(string name, Action<string, IValue> complete, Action<IValue> fail)
        {
            _name = name;
            _complete = complete;
            _fail = fail;
        }

        // PORTED_RVA: 0x8a8449c
        public override void Ack(IValue value)
        {
            _complete(_name, value);
        }

        // PORTED_RVA: 0x8a844c8
        public override void Fail(IValue value)
        {
            _fail(value);
        }
    }
}

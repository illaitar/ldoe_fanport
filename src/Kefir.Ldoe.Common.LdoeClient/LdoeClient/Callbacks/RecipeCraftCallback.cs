// PORTED_CLASS: LdoeClient.Callbacks.RecipeCraftCallback
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class RecipeCraftCallback : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly string _recipe;
        private readonly Action<string> _ackCallback;
        private readonly Action _failCallback;

        // PORTED_RVA: 0x8a861c0
        public RecipeCraftCallback(string recipe, Action<string> ackCallback, Action failCallback)
        {
            _recipe = recipe;
            _ackCallback = ackCallback;
            _failCallback = failCallback;
        }

        // PORTED_RVA: 0x8a86220
        public override void Ack(IValue value)
        {
            _ackCallback(_recipe);
        }

        // PORTED_RVA: 0x8a86244
        public override void Fail(IValue value)
        {
            _failCallback();
        }
    }
}

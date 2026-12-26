// PORTED_CLASS: LdoeClient.Callbacks.DelayFrameCallbacks
using System;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Battle;

namespace LdoeClient.Callbacks
{
    public class DelayFrameCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly ITickModel _tickModel;
        private readonly Action<IValue> _complete;
        private readonly Action<IValue> _fail;
        private IValue result;
        private bool isSuccess;

        // PORTED_RVA: 0x8a844e8
        public DelayFrameCallbacks(ITickModel tickModel, Action<IValue> complete, Action<IValue> fail)
        {
            _tickModel = tickModel;
            _complete = complete;
            _fail = fail;
        }

        // PORTED_RVA: 0x8a84548
        public override void Ack(IValue value)
        {
            _tickModel.Tick -= OnTick;
            _tickModel.Tick += OnTick;
            result = value;
            isSuccess = true;
        }

        // PORTED_RVA: 0x8a846e4
        public override void Fail(IValue value)
        {
            _tickModel.Tick -= OnTick;
            _tickModel.Tick += OnTick;
            result = value;
            isSuccess = false;
        }

        // PORTED_RVA: 0x8a8487c
        private void OnTick()
        {
            _tickModel.Tick -= OnTick;
            if (isSuccess)
            {
                _complete(result);
            }
            else
            {
                _fail(result);
            }
        }
    }
}

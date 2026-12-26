// PORTED_CLASS: LdoeClient.Callbacks.ChatMessageCallbacks`1
using System;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Chat;

namespace LdoeClient.Callbacks
{
    public class ChatMessageCallbacks<T> : Framework.Legacy.Core.Callbacks.Callbacks where T : IChatModel
    {
        private readonly T _chatModel;
        private readonly string _message;
        private readonly Action<T, string, IValue> _ack;
        private readonly Action<T, IValue> _fail;

        // PORTED_RVA: 0x8140384
        public ChatMessageCallbacks(T chatModel, string message, Action<T, string, IValue> ack, Action<T, IValue> fail)
        {
            _chatModel = chatModel;
            _message = message;
            _ack = ack;
            _fail = fail;
        }

        // PORTED_RVA: 0x81403f8
        public override void Ack(IValue value)
        {
            _ack(_chatModel, _message, value);
        }

        // PORTED_RVA: 0x8140424
        public override void Fail(IValue value)
        {
            _fail(_chatModel, value);
        }
    }
}

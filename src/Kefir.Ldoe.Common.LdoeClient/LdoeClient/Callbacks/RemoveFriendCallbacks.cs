// PORTED_CLASS: LdoeClient.Callbacks.RemoveFriendCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class RemoveFriendCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly Action<string> _fail;
        private readonly Action _ack;

        // PORTED_RVA: 0x8a86310
        public RemoveFriendCallbacks(Action ack, Action<string> fail)
        {
            _ack = ack;
            _fail = fail;
        }

        // PORTED_RVA: 0x8a86354
        public override void Ack(IValue value)
        {
            _ack?.Invoke();
        }

        // PORTED_RVA: 0x8a86370
        public override void Fail(IValue value)
        {
            string error;
            switch (value.AsString())
            {
                case "wrong_params":
                case "connecting":
                    error = "sync_add_friend_error";
                    break;
                case "not_friend":
                    error = "sync_remove_friend_not_friend";
                    break;
                default:
                    error = "sync_add_friend_error";
                    break;
            }

            _fail?.Invoke(error);
        }
    }
}

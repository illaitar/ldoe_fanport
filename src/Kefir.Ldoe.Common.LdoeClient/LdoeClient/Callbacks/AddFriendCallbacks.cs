// PORTED_CLASS: LdoeClient.Callbacks.AddFriendCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class AddFriendCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly string _name;
        private readonly Action<string> _complete;
        private readonly Action<string> _fail;

        // PORTED_RVA: 0x8a82f3c
        public AddFriendCallbacks(string name, Action<string> complete, Action<string> fail)
        {
            _name = name;
            _complete = complete;
            _fail = fail;
        }

        // PORTED_RVA: 0x8a82f9c
        public override void Ack(IValue value)
        {
            _complete?.Invoke(_name);
        }

        // PORTED_RVA: 0x8a82fbc
        public override void Fail(IValue value)
        {
            string error;
            switch (value.AsString())
            {
                case "self_name_required":
                case "renaming":
                case "self_uid":
                case "service_error":
                    error = "sync_add_friend_error";
                    break;
                case "target_limit":
                    error = "sync_add_friend_target_limit";
                    break;
                case "already_friend":
                    error = "sync_add_friend_already";
                    break;
                case "not_found":
                    error = "sync_error_not_found";
                    break;
                case "already_requested":
                case "already_has":
                    error = "sync_add_friend_already_requested";
                    break;
                case "wrong_params":
                    error = "sync_add_friend_invalid_name";
                    break;
                case "self_limit":
                    error = "sync_add_friend_self_limit";
                    break;
                default:
                    error = "sync_add_friend_offline";
                    break;
            }

            _fail?.Invoke(error);
        }
    }
}

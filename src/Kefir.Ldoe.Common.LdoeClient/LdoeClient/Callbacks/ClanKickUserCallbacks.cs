// PORTED_CLASS: LdoeClient.Callbacks.ClanKickUserCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class ClanKickUserCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly Action _ack;
        private readonly Action<string> _fail;

        // PORTED_RVA: 0x8a841fc
        public ClanKickUserCallbacks(Action ack, Action<string> fail)
        {
            _ack = ack;
            _fail = fail;
        }

        // PORTED_RVA: 0x8a84240
        public override void Ack(IValue value)
        {
            _ack?.Invoke();
        }

        // PORTED_RVA: 0x8a8425c
        public override void Fail(IValue value)
        {
            string error;
            switch (value.AsString())
            {
                case "clan_required":
                    error = "sync_error_clan_required";
                    break;
                case "member_not_exist":
                    error = "sync_error_target_not_exist";
                    break;
                case "not_allowed":
                    error = "sync_error_not_allowed";
                    break;
                case "not_in_clan":
                    error = "sync_error_not_in_clan";
                    break;
                default:
                    error = "sync_add_friend_error";
                    break;
            }

            _fail?.Invoke(error);
        }
    }
}

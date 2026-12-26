// PORTED_CLASS: LdoeClient.Callbacks.ClanInviteUserCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class ClanInviteUserCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly string _name;
        private readonly Action<string> _complete;
        private readonly Action<string> _fail;

        // PORTED_RVA: 0x8a83d00
        public ClanInviteUserCallbacks(string name, Action<string> complete, Action<string> fail)
        {
            _name = name;
            _complete = complete;
            _fail = fail;
        }

        // PORTED_RVA: 0x8a83d60
        public override void Ack(IValue value)
        {
            _complete?.Invoke(_name);
        }

        // PORTED_RVA: 0x8a83d80
        public override void Fail(IValue value)
        {
            string error;
            switch (value.AsString())
            {
                case "limit":
                case "enter_cooldown":
                    error = "sync_clan_request_limit";
                    break;
                case "down":
                    error = "sync_error_player_offline";
                    break;
                case "not_in_clan":
                    error = "sync_error_not_in_clan";
                    break;
                case "already_invited":
                    error = "sync_clan_player_already_invited_description";
                    break;
                case "wrong_params":
                    error = "sync_error_invite_wrong_params";
                    break;
                case "not_found":
                    error = "sync_error_not_found";
                    break;
                case "already_in_clan":
                    error = "sync_error_not_exist";
                    break;
                case "not_allowed":
                    error = "sync_error_not_allowed";
                    break;
                case "clan_required":
                case "wrong_target":
                case "deleted":
                case "cooldown":
                default:
                    error = "sync_add_friend_error";
                    break;
            }

            _fail?.Invoke(error);
        }
    }
}

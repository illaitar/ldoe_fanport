// PORTED_CLASS: LdoeClient.Callbacks.ClanApproveRequestCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class ClanApproveRequestCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly string _name;
        private readonly Action<string> _complete;
        private readonly Action<string, string> _fail;

        // PORTED_RVA: 0x8a835ec
        public ClanApproveRequestCallbacks(string name, Action<string> complete, Action<string, string> fail)
        {
            _name = name;
            _complete = complete;
            _fail = fail;
        }

        // PORTED_RVA: 0x8a8364c
        public override void Ack(IValue value)
        {
            _complete(_name);
        }

        // PORTED_RVA: 0x8a83670
        public override void Fail(IValue value)
        {
            string error;
            switch (value.AsString())
            {
                case "clan_required":
                    error = "sync_error_clan_required";
                    break;
                case "not_in_clan":
                    error = "sync_error_not_in_clan";
                    break;
                case "members_max":
                    error = "sync_error_members_max";
                    break;
                case "not_exist":
                    error = "sync_error_approve_not_exist";
                    break;
                case "not_allowed":
                    error = "sync_error_not_allowed";
                    break;
                default:
                    error = "sync_add_friend_error";
                    break;
            }

            _fail(_name, error);
        }
    }
}

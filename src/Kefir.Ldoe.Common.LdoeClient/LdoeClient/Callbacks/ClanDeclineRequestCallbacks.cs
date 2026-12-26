// PORTED_CLASS: LdoeClient.Callbacks.ClanDeclineRequestCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class ClanDeclineRequestCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        // PORTED_RVA: 0x8a83888
        // PORTED_RVA: 0x8a83924
        public event Action Acked;

        // PORTED_RVA: 0x8a839c0
        // PORTED_RVA: 0x8a83a70
        public event Action<string> Failed;

        // PORTED_RVA: 0x8a83b20
        public override void Ack(IValue value)
        {
            Acked?.Invoke();
        }

        // PORTED_RVA: 0x8a83b3c
        public override void Fail(IValue value)
        {
            string error;
            switch (value.AsString())
            {
                case "clan_required":
                    error = "sync_error_clan_required";
                    break;
                case "not_in_clan":
                case "members_max":
                case "request_not_exist":
                case "not_allowed":
                default:
                    error = "sync_add_friend_error";
                    break;
            }

            Failed?.Invoke(error);
        }

        // PORTED_RVA: 0x8a83cf8
        public ClanDeclineRequestCallbacks()
        {
        }
    }
}

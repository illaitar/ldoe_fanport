// PORTED_CLASS: Assets.Core.Game.Battle.Utils.TsNowSynchronization
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Framework.Legacy.Core.Callbacks;
using Models.Message;

namespace Assets.Core.Game.Battle.Utils
{
    public class TsNowSynchronization
    {
        // PORTED_RVA: 0x4a4eb64
        public static void SyncTsNow(GameManager manager)
        {
            manager?.RequestManager?.BtlConnection?.UdpHost?.SendMessage(new PingMessage(), new NoCallbacks());
        }

        // PORTED_RVA: 0x4a4ece8
        public TsNowSynchronization()
        {
        }
    }
}

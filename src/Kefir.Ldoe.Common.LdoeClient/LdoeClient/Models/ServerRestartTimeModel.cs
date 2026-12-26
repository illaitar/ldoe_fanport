// PORTED_CLASS: LdoeClient.Models.ServerRestartTimeModel
using System;

namespace LdoeClient.Models
{
    public class ServerRestartTimeModel : IServerRestartTimeModel
    {
        private long _restartTs;

        // PORTED_RVA: 0x8948b68
        public event Action<long> ChangeRestartTime;

        // PORTED_RVA: 0x8948cfc
        public long RestartTs => _restartTs;

        // PORTED_RVA: 0x8948d04
        public bool IsRestartTime { get; private set; }

        // PORTED_RVA: 0x8948cc8
        public void SetRestartTime(long time)
        {
            _restartTs = time;
            ChangeRestartTime?.Invoke(time);
            IsRestartTime = true;
        }

        // PORTED_RVA: 0x8948d14
        public ServerRestartTimeModel()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Save.CheckSaveRewritingModel
using Assets.Core.Manager;

namespace Assets.Core.Models.Save
{
    public sealed class CheckSaveRewritingModel
    {
        private readonly CryptoManager _cryptoManager;
        private const double WaitPauseTime = 30000d;
        private bool _pause;
        private double _pauseTs;

        // PORTED_RVA: 0x5c0a918
        public bool Paused => _pause;

        // PORTED_RVA: 0x5c0a920
        public CheckSaveRewritingModel(CryptoManager cryptoManager)
        {
            _cryptoManager = cryptoManager;
        }

        // PORTED_RVA: 0x5c0a950
        public void GamePaused(double ts)
        {
            if (!_pause)
            {
                _pauseTs = ts;
                _pause = true;
            }
        }

        // PORTED_RVA: 0x5c0a96c
        public void GameResume()
        {
            _pause = false;
        }

        // PORTED_RVA: 0x5c0a974
        public bool CheckToRestartApplication(double syncBlobVersion)
        {
            return (_cryptoManager.LastBlobSaveVersion ?? syncBlobVersion) < syncBlobVersion;
        }

        // PORTED_RVA: 0x5c0a9ec
        public bool CheckNeedReloadSingleScene(double currentTs)
        {
            return currentTs - _pauseTs > WaitPauseTime;
        }
    }
}

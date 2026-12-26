// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatsUploadPolicy
namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsGameStatsUploadPolicy
    {
        private readonly float _intervalSeconds;
        private float _lastUploadTime = float.NegativeInfinity;

        // PORTED_RVA: 0x588d4d4
        public GpgsGameStatsUploadPolicy(float intervalSeconds)
        {
            _intervalSeconds = intervalSeconds;
        }

        // PORTED_RVA: 0x588d504
        public bool TryUpload(float time)
        {
            if (time - _lastUploadTime < _intervalSeconds)
            {
                return false;
            }

            _lastUploadTime = time;
            return true;
        }
    }
}

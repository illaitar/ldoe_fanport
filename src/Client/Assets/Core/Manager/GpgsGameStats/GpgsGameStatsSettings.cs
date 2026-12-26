// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatsSettings
using Extensions;

namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsGameStatsSettings
    {
        // PORTED_RVA: 0x588d3ac
        public bool Enabled { get; }

        // PORTED_RVA: 0x588d3b4
        public bool UploadOnPause { get; }

        // PORTED_RVA: 0x588d3bc
        public float UploadIntervalSeconds { get; }

        // PORTED_RVA: 0x588d3c4
        public int PendingQueueLimit { get; }

        // PORTED_RVA: 0x588d3cc
        public GpgsGameStatsSettings(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Enabled = descrNode.GetBool("enabled", false);
            UploadOnPause = descrNode.GetBool("upload_on_pause", false);
            UploadIntervalSeconds = descrNode.GetFloat("upload_interval_seconds", 300f);
            PendingQueueLimit = descrNode.GetInt("pending_queue_limit", 200);
        }
    }
}

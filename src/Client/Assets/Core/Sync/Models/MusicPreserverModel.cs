// DISABLED_SCOPE: Sync music preserver model (safe no-op, ABI preserved)
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Sync.Models
{
    public class MusicPreserverModel
    {
        public string CurrentMusic { get; set; }

        public void Clear()
        {
            CurrentMusic = null;
        }

        public MusicPreserverModel()
        {
        }
    }
}

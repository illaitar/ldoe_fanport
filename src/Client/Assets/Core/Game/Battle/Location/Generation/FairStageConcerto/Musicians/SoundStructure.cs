// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians.SoundStructure
using System.Linq;

namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians
{
    [global::System.Serializable]
    public class SoundStructure
    {
        public string TrackName;
        public global::UnityEngine.AnimationCurve Curve;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Musicians.RhythmGrid> RhythmGrid;

        // PORTED_RVA: 0x4b6faec
        public string GetAnimationKey(float playTime)
        {
            RhythmGrid rhythmGrid = RhythmGrid.FirstOrDefault(grid => playTime >= grid.BeginTime && playTime < grid.EndTime);
            return rhythmGrid != null ? rhythmGrid.AnimationKey.ToString() : "Stop";
        }

        // PORTED_RVA: 0x4b6fc80
        public SoundStructure()
        {
        }
    }
}

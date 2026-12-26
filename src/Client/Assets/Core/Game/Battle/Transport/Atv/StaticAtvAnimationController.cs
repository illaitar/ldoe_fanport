// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Atv.StaticAtvAnimationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Atv
{
    public class StaticAtvAnimationController : global::Assets.Core.Game.Battle.Transport.Atv.AtvAnimationController
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Renderer _leftTrack;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Renderer _rightTrack;

        // PORTED_RVA: 0x4a6a06c
        protected override void OnInit()
        {
            base.OnInit();
            UpdateTrackMaterial(_leftTrack, _dynamicParameters.LeftTrackTextureOffset);
            UpdateTrackMaterial(_rightTrack, _dynamicParameters.RightTrackTextureOffset);
        }

        // PORTED_RVA: 0x4a6a0bc
        public StaticAtvAnimationController()
        {
        }
    }
}

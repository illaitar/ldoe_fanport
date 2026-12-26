// PORTED_CLASS: Assets.Core.Game.Battle.Location.MovingObjects.FlareContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MovingObjects
{
    public class FlareContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.ParticleSystem Bullet;
        public global::UnityEngine.ParticleSystem Hitting;
        public global::UnityEngine.ParticleSystem HittingFire;
        public global::UnityEngine.ParticleSystem MissFire;
        public global::UnityEngine.Transform CurrrenTransform;

        // PORTED_RVA: 0x4ac695c
        public FlareContainer()
        {
        }
    }
}

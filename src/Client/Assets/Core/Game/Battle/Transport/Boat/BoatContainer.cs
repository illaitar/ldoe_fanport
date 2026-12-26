// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Boat.BoatContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Boat
{
    public sealed class BoatContainer : global::Assets.Core.Game.Battle.Transport.StaticTransportContainer
    {
        public global::UnityEngine.Transform DriverPlace;

        // PORTED_RVA: 0x4a656f0
        public override void PlayRideSfx(float stopDelay)
        {
            RideSfx.Play(true);
            StartCoroutine(StopRideSfx(stopDelay));
        }

        // PORTED_RVA: 0x4a6573c
        private global::System.Collections.IEnumerator StopRideSfx(float stopDelay)
        {
            yield return new global::UnityEngine.WaitForSeconds(stopDelay);
            RideSfx.Stop(true);
        }

        // PORTED_RVA: 0x4a657e0
        public override void Dispose()
        {
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x4a657e8
        public BoatContainer()
        {
        }
    }
}

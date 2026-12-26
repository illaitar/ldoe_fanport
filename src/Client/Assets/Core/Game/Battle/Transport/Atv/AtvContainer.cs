// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Atv.AtvContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Atv
{
    public sealed class AtvContainer : global::Assets.Core.Game.Battle.Transport.StaticTransportContainer
    {
        public global::Assets.Core.Game.Battle.Transport.Motorcycle.GetOnTransportPointController GetOnTransportPointController;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Transport.Atv.TransportInventoryUsePointController[] InventoryPoints;

        // PORTED_RVA: 0x4a66358
        public override void PlayRideSfx(float stopDelay)
        {
            RideSfx.Play(true);
            StartCoroutine(StopRideSfx(stopDelay));
        }

        // PORTED_RVA: 0x4a663a4
        private global::System.Collections.IEnumerator StopRideSfx(float stopDelay)
        {
            yield return new global::UnityEngine.WaitForSeconds(stopDelay);
            RideSfx.Stop(true);
        }

        // PORTED_RVA: 0x4a66448
        public override void Dispose()
        {
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x4a66450
        public AtvContainer()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Battle.Transport.TransportChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public class TransportChecker : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Transport.TransportRendererController RendererController;
        [global::UnityEngine.SpaceAttribute]
        public string ViewKey;
        public string TextureKey;

        // PORTED_RVA: 0x4a55998
        public void Update()
        {
            if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Space))
            {
                RendererController.SetTransportView(ViewKey, TextureKey);
            }
        }

        // PORTED_RVA: 0x4a55a3c
        public TransportChecker()
        {
        }
    }
}

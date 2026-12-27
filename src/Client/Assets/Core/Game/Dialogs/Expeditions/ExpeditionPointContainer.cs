// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionPointContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionPointContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _state;
        // PORTED_RVA: 0x5188700
        public void SetActive(bool isActive) => global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_root, isActive);

        // PORTED_RVA: 0x518870c
        public void SetState(int state) => _state.State = state;

        // PORTED_RVA: 0x5188728
        public ExpeditionPointContainer() { }
    }
}

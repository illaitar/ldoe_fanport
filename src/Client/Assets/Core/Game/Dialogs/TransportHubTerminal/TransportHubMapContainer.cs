// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubMapContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.UI.State;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubMapContainer : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _mapRect;
        [SerializeField]
        private RectTransform _pointRect;
        [SerializeField]
        private StateGroup _unlockPointerState;
        [SerializeField]
        private GameObject _pointerGO;

        // PORTED_RVA: 0x4dd0c54
        public RectTransform MapRect => _mapRect;

        // PORTED_RVA: 0x4dd0c5c
        public RectTransform PointRect => _pointRect;

        // PORTED_RVA: 0x4dd0c64
        public void SetUnlockPointerState(bool state)
        {
            _unlockPointerState.State = state ? 1 : 0;
        }

        // PORTED_RVA: 0x4dd0c84
        public void SetPointerActive(bool active)
        {
            _pointerGO.SetSafeActive(active);
        }

        // PORTED_RVA: 0x4dd0c90
        public TransportHubMapContainer()
        {
        }
    }
}

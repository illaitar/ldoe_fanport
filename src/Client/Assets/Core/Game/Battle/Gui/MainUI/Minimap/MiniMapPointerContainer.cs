// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MiniMapPointerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public class MiniMapPointerContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _miniMapPointerGo;
        [SerializeField]
        private RectTransform _miniMapPointer;
        [SerializeField]
        private StateGroup _state;

        // PORTED_RVA: 0x4cd373c
        public void SetActivePointer(bool isActive)
        {
            _miniMapPointerGo.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x4cd3748
        public void SetPointerRotation(Vector2 direction)
        {
            _miniMapPointer.rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.up, direction) + 45f);
        }

        // PORTED_RVA: 0x4cd355c
        public void SetPointerState(int state)
        {
            _state.State = state;
        }

        // PORTED_RVA: 0x4cd39f4
        public MiniMapPointerContainer()
        {
        }
    }
}

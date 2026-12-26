// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MiniMapPointOfInterestAreaContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public class MiniMapPointOfInterestAreaContainer : MonoBehaviour
    {
        [SerializeField]
        private Transform _transform;
        [SerializeField]
        private StateGroup _zoneGroup;

        // PORTED_RVA: 0x4cd2230
        public void SetType(MiniMapPointOfInterestPointerContainer.StateType stateType)
        {
            _zoneGroup.State = (int)stateType;
        }

        // PORTED_RVA: 0x4cd2b4c
        public void SetCompleted(bool value)
        {
            if (value)
            {
                _zoneGroup.State = (int)MiniMapPointOfInterestPointerContainer.StateType.Completed;
            }
        }

        // PORTED_RVA: 0x4cd2218
        public void SetPosition(Vector3 position)
        {
            _transform.position = position;
        }

        // PORTED_RVA: 0x4cd21f8
        public void SetSize(float size)
        {
            _transform.localScale = new Vector3(size, size, 1f);
        }

        // PORTED_RVA: 0x4cd2b74
        public MiniMapPointOfInterestAreaContainer()
        {
        }
    }
}

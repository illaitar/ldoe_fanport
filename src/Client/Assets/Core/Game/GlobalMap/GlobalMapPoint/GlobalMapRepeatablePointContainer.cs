// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.GlobalMapRepeatablePointContainer
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class GlobalMapRepeatablePointContainer : GlobalMapEventPointContainer
    {
        [SerializeField]
        private StateGroup _layoutViewState;

        // PORTED_RVA: 0x4858d60
        public override void SetDefaultViewState(bool isDefault)
        {
            _layoutViewState.State = isDefault ? 1 : 0;
        }

        // PORTED_RVA: 0x4858d80
        public GlobalMapRepeatablePointContainer()
        {
        }
    }
}

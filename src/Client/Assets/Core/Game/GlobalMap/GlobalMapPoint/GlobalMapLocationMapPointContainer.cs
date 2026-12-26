// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.GlobalMapLocationMapPointContainer
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.TimerView.View;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public sealed class GlobalMapLocationMapPointContainer : CachedGlobalMapPointContainer
    {
        [Header("Location Specific")]
        [SerializeField]
        private TimerView _timer;

        [SerializeField]
        private CustomText _caption;

        [SerializeField]
        private StateElementBase _locationState;

        // PORTED_RVA: 0x4857310
        public ITimerView Timer => _timer;

        // PORTED_RVA: 0x4857318
        public void SetCaption(string term)
        {
            _caption.text = LocalizationManager.GetTermTranslation(term);
        }

        // PORTED_RVA: 0x48573bc
        public void SetLocationState(GlobalMapEventPointContainer.LocationState state)
        {
            _locationState.State = (int)state;
        }

        // PORTED_RVA: 0x48573d8
        public GlobalMapLocationMapPointContainer()
        {
        }
    }
}

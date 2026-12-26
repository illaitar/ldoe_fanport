// PORTED_CLASS: Assets.Core.Game.Dialogs.DeferredCall
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class DeferredCall
    {
        private readonly VisualElement _owner;
        private IVisualElementScheduledItem _item;
        private bool _isRequested;

        // PORTED_RVA: 0x4d3eb24
        // PORTED_RVA: 0x4d3eb2c
        public IDeferredCallHandler Handler { get; set; }

        // PORTED_RVA: 0x4d3eaf4
        public DeferredCall(VisualElement owner)
        {
            _owner = owner;
        }

        // PORTED_RVA: 0x4d3eb34
        public void Request()
        {
            _isRequested = true;
            if (_item == null)
            {
                _item = _owner.schedule.Execute(OnExecute).Every(0L);
            }
            _item.Resume();
        }

        // PORTED_RVA: 0x4d3ed40
        public void Cancel()
        {
            _isRequested = false;
            _item?.Pause();
        }

        // PORTED_RVA: 0x4d3edf0
        private void OnExecute()
        {
            _isRequested = false;
            Handler?.OnDeferredCall(this);
            if (!_isRequested)
            {
                _item.Pause();
            }
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Dialogs.FrameTick
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class FrameTick
    {
        private readonly VisualElement _owner;
        private IVisualElementScheduledItem _item;

        // PORTED_RVA: 0x4d3f874
        // PORTED_RVA: 0x4d3f87c
        public IFrameTickHandler Handler { get; set; }

        // PORTED_RVA: 0x4d3f844
        public FrameTick(VisualElement owner)
        {
            _owner = owner;
        }

        // PORTED_RVA: 0x4d3f884
        public void Start()
        {
            if (_item == null)
            {
                _item = _owner.schedule.Execute(OnTick).Every(0L);
            }

            _item.Resume();
        }

        // PORTED_RVA: 0x4d3fa84
        public void Stop()
        {
            _item?.Pause();
        }

        // PORTED_RVA: 0x4d3fb30
        private void OnTick(TimerState state)
        {
            Handler?.OnFrameTick(this, state);
        }
    }
}

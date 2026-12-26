// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.AbstractDpadProducer
using Assets.Core.Sync.Controllers;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public abstract class AbstractDpadProducer : IDpadProducer, IEnabledController
    {
        private bool _isEnable;

        // PORTED_RVA: 0x4ce5b40
        public bool IsEnable => _isEnable;

        public abstract void Add(Vector2 dpadDir, float speed);
        public abstract void Reset();
        public abstract void Stop();

        // PORTED_RVA: 0x4ce5b2c
        public void Enable()
        {
            _isEnable = true;
        }

        // PORTED_RVA: 0x4ce5b38
        public virtual void Disable()
        {
            _isEnable = false;
        }

        // PORTED_RVA: 0x4ce5b48
        protected AbstractDpadProducer()
        {
            _isEnable = true;
        }
    }
}

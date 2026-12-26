// PORTED_CLASS: Assets.Core.Manager.ModelViews.TransportModeModelView
using System;

namespace Assets.Core.Manager.ModelViews
{
    public class TransportModeModelView
    {
        // PORTED_RVA: 0x5854810
        // PORTED_RVA: 0x58548c0
        public event Action<bool, bool> OnModeChange;

        // PORTED_RVA: 0x5854970
        // PORTED_RVA: 0x5854978
        public bool IsAciveMode { get; private set; }

        // PORTED_RVA: 0x5854980
        public void SetMode(bool state)
        {
            bool prevState = IsAciveMode;
            if (prevState != state)
            {
                IsAciveMode = state;
                OnModeChange?.Invoke(prevState, state);
            }
        }

        // PORTED_RVA: 0x58549c8
        public void CallCloseTransportMode(bool prevState)
        {
            OnModeChange?.Invoke(prevState, IsAciveMode);
        }

        // PORTED_RVA: 0x58549ec
        public void Dispose()
        {
            OnModeChange = null;
        }

        // PORTED_RVA: 0x58549f8
        public TransportModeModelView()
        {
        }
    }
}

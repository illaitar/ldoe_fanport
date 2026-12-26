// PORTED_CLASS: Assets.Core.Manager.ModelViews.SystemEventsModelView
using System;

namespace Assets.Core.Manager.ModelViews
{
    public class SystemEventsModelView
    {
        // PORTED_RVA: 0x584ed48
        // PORTED_RVA: 0x584ede4
        public event Action OnApplicationPaused;

        // PORTED_RVA: 0x584ee80
        // PORTED_RVA: 0x584ef1c
        public event Action OnPauseRestartScene;

        // PORTED_RVA: 0x584efb8
        public void ApplicationPaused()
        {
            OnApplicationPaused?.Invoke();
        }

        // PORTED_RVA: 0x584efd4
        public void PauseRestartScene()
        {
            OnPauseRestartScene?.Invoke();
        }

        // PORTED_RVA: 0x584eff0
        public SystemEventsModelView()
        {
        }
    }
}

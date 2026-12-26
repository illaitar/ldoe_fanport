// PORTED_CLASS: Assets.Core.Manager.ModelViews.FishingDialogModelView
using System;

namespace Assets.Core.Manager.ModelViews
{
    public class FishingDialogModelView
    {
        // PORTED_RVA: 0x583ef48
        public event Action OnPushRod;

        // PORTED_RVA: 0x583f080
        public event Action OnReleaseRod;

        // PORTED_RVA: 0x583f1b8
        public bool Pushed { get; private set; }

        // PORTED_RVA: 0x583f1c8
        public void PushRod()
        {
            Pushed = true;
            OnPushRod?.Invoke();
        }

        // PORTED_RVA: 0x583f1ec
        public void ReleaseRod()
        {
            Pushed = false;
            OnReleaseRod?.Invoke();
        }

        // PORTED_RVA: 0x583f20c
        public FishingDialogModelView()
        {
        }
    }
}

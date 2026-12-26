// PORTED_CLASS: Assets.Core.Manager.ModelViews.NativeReturnModel
using System;

namespace Assets.Core.Manager.ModelViews
{
    public class NativeReturnModel
    {
        // PORTED_RVA: 0x58414cc
        // PORTED_RVA: 0x5841568
        private event Action OnNativeReturn;

        // PORTED_RVA: 0x5841604
        public void AddListener(Action action)
        {
            OnNativeReturn += action;
        }

        // PORTED_RVA: 0x5841608
        public void RemoveListener(Action action)
        {
            OnNativeReturn -= action;
        }

        // PORTED_RVA: 0x584160c
        public void NativeReturn()
        {
            OnNativeReturn?.Invoke();
        }

        // PORTED_RVA: 0x583f910
        public NativeReturnModel()
        {
        }
    }
}

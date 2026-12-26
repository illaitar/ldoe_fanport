// PORTED_CLASS: Assets.ThirdParty.IDFAPlugin.IdfaModelView
using System;

namespace Assets.ThirdParty.IDFAPlugin
{
    public class IdfaModelView
    {
        public event Action OnShow;

        // PORTED_RVA: 0x53cf580
        public void Show()
        {
            OnShow?.Invoke();
        }

        // PORTED_RVA: 0x53cf59c
        public IdfaModelView()
        {
        }
    }
}

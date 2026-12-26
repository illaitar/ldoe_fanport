// PORTED_CLASS: I2.Loc.ILocalizeTargetDescriptor
using System;

namespace I2.Loc
{
    public abstract class ILocalizeTargetDescriptor
    {
        public string Name;
        public int Priority;

        public abstract bool CanLocalize(Localize cmp);
        public abstract ILocalizeTarget CreateTarget(Localize cmp);
        public abstract Type GetTargetType();

        // PORTED_RVA: 0x8c8d47c
        protected ILocalizeTargetDescriptor()
        {
        }
    }
}

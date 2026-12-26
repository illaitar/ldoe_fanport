// PORTED_CLASS: I2.Loc.LocalizeTargetDesc`1
using System;
using UnityEngine;

namespace I2.Loc
{
    public abstract class LocalizeTargetDesc<T> : ILocalizeTargetDescriptor where T : ILocalizeTarget
    {
        // PORTED_RVA: 0x7456374
        public override ILocalizeTarget CreateTarget(Localize cmp)
        {
            return ScriptableObject.CreateInstance<T>();
        }

        // PORTED_RVA: 0x7456384
        public override Type GetTargetType()
        {
            return typeof(T);
        }

        // PORTED_RVA: 0x74563bc
        protected LocalizeTargetDesc()
        {
        }
    }
}

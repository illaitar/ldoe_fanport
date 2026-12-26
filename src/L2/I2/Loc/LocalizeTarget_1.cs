// PORTED_CLASS: I2.Loc.LocalizeTarget`1
using UnityEngine;

namespace I2.Loc
{
    public abstract class LocalizeTarget<T> : ILocalizeTarget where T : Object
    {
        public T mTarget;

        // PORTED_RVA: 0x74563c4
        public override bool IsValid(Localize cmp)
        {
            if (mTarget != null)
            {
                Component component = mTarget as Component;
                if (component != null && component.gameObject != cmp.gameObject)
                {
                    mTarget = null;
                }
            }
            if (mTarget == null)
            {
                mTarget = cmp.GetComponent<T>();
            }
            return mTarget != null;
        }

        // PORTED_RVA: 0x7456580
        protected LocalizeTarget()
        {
        }
    }
}

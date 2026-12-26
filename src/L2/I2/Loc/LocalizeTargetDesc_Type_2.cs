// PORTED_CLASS: I2.Loc.LocalizeTargetDesc_Type`2
using UnityEngine;

namespace I2.Loc
{
    public class LocalizeTargetDesc_Type<T, G> : LocalizeTargetDesc<G> where T : Object where G : LocalizeTarget<T>
    {
        // PORTED_RVA: 0x7456230
        public override bool CanLocalize(Localize cmp)
        {
            return cmp.GetComponent<T>() != null;
        }

        // PORTED_RVA: 0x74562b4
        public override ILocalizeTarget CreateTarget(Localize cmp)
        {
            T component = cmp.GetComponent<T>();
            if (component == null)
            {
                return null;
            }
            G val = ScriptableObject.CreateInstance<G>();
            val.mTarget = component;
            return val;
        }

        // PORTED_RVA: 0x745636c
        public LocalizeTargetDesc_Type()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Any.PrefabInstanceVariantSelector.PrefabVariantCondition
using UnityEngine;

namespace Assets.Core.Any.PrefabInstanceVariantSelector
{
    public abstract class PrefabVariantCondition : ScriptableObject
    {
        public abstract bool Check();

        // PORTED_RVA: 0x5340fc0
        protected PrefabVariantCondition()
        {
        }
    }
}

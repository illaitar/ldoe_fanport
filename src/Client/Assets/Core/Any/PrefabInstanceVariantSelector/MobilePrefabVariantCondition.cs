// PORTED_CLASS: Assets.Core.Any.PrefabInstanceVariantSelector.MobilePrefabVariantCondition
using UnityEngine;

namespace Assets.Core.Any.PrefabInstanceVariantSelector
{
    [CreateAssetMenu(fileName = "MobilePrefabVariant", menuName = "ScriptableObjects/PrefabVariant/Mobile")]
    public class MobilePrefabVariantCondition : PrefabVariantCondition
    {
        // PORTED_RVA: 0x5340fb0
        public override bool Check()
        {
            return true;
        }

        // PORTED_RVA: 0x5340fb8
        public MobilePrefabVariantCondition()
        {
        }
    }
}

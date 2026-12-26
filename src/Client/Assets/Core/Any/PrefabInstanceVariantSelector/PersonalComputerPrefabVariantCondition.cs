// PORTED_CLASS: Assets.Core.Any.PrefabInstanceVariantSelector.PersonalComputerPrefabVariantCondition
using UnityEngine;

namespace Assets.Core.Any.PrefabInstanceVariantSelector
{
    [CreateAssetMenu(fileName = "PersonalComputerPrefabVariantCondition", menuName = "ScriptableObjects/PrefabVariant/PersonalComputer")]
    public class PersonalComputerPrefabVariantCondition : PrefabVariantCondition
    {
        // PORTED_RVA: 0x5340fc8
        public override bool Check()
        {
            return false;
        }

        // PORTED_RVA: 0x5340fd0
        public PersonalComputerPrefabVariantCondition()
        {
        }
    }
}

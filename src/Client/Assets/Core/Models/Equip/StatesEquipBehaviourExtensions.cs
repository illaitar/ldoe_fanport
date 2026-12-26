// PORTED_CLASS: Assets.Core.Models.Equip.StatesEquipBehaviourExtensions
namespace Assets.Core.Models.Equip
{
    public static class StatesEquipBehaviourExtensions
    {
        // PORTED_RVA: 0x6864d0c
        public static bool ExtractEquipBehaviour<TEquipBehaviour>(this IEquipBehaviour behaviour, out TEquipBehaviour extractedBehaviour)
            where TEquipBehaviour : class
        {
            if (behaviour is TEquipBehaviour typed)
            {
                extractedBehaviour = typed;
                return true;
            }

            if (behaviour is CompositeEquipBehaviour composite)
            {
                foreach (IEquipBehaviour subBehaviour in composite.Behaviours)
                {
                    if (subBehaviour.ExtractEquipBehaviour(out extractedBehaviour))
                    {
                        return true;
                    }
                }
            }

            extractedBehaviour = null;
            return false;
        }
    }
}

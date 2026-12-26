// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.WorkbenchRecipeRewardStackContext
using System.Collections.Generic;
using Assets.Core.Models.WeaponSlots;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.Builder.Workbench
{
    public readonly struct WorkbenchRecipeRewardStackContext
    {
        // PORTED_RVA: 0x5ea81f0
        public int Amount { get; }

        // PORTED_RVA: 0x5ea81f8
        public string StackId { get; }

        // PORTED_RVA: 0x5ea8200
        public IEither<Unit, float> DurabilityModifier { get; }

        // PORTED_RVA: 0x5ea8208
        public IEither<Unit, IEnumerable<KeyValuePair<string, WeaponSlot>>> Slots { get; }

        // PORTED_RVA: 0x5e9c12c
        public WorkbenchRecipeRewardStackContext(string stackId, int amount)
        {
            StackId = stackId;
            Amount = amount;
            DurabilityModifier = new Left<Unit, float>(Unit.unit);
            Slots = new Left<Unit, IEnumerable<KeyValuePair<string, WeaponSlot>>>(Unit.unit);
        }

        // PORTED_RVA: 0x5ea8210
        public WorkbenchRecipeRewardStackContext(string stackId, int amount, float durabilityModifier)
        {
            StackId = stackId;
            Amount = amount;
            DurabilityModifier = new Right<Unit, float>(durabilityModifier);
            Slots = new Left<Unit, IEnumerable<KeyValuePair<string, WeaponSlot>>>(Unit.unit);
        }

        // PORTED_RVA: 0x5ea5a84
        public WorkbenchRecipeRewardStackContext(
            string stackId,
            int amount,
            float durabilityModifier,
            IEnumerable<KeyValuePair<string, WeaponSlot>> slots)
        {
            StackId = stackId;
            Amount = amount;
            DurabilityModifier = new Right<Unit, float>(durabilityModifier);
            Slots = new Right<Unit, IEnumerable<KeyValuePair<string, WeaponSlot>>>(slots);
        }
    }
}

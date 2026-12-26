// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.WeaponWorkbenchRecipeDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponSlots;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class WeaponWorkbenchRecipeDescription : WorkbenchRecipeDescription
    {
        private readonly Dictionary<string, string> _modulesSubstitution;
        private readonly bool _ignoreModulesSubstitutionCheck;

        // PORTED_RVA: 0x5ea4ca8
        public WeaponWorkbenchRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _modulesSubstitution = descrNode.GetDictionaryStringString("modules_substitution");
            _ignoreModulesSubstitutionCheck = descrNode.GetBool("ignore_modules_substitution_check", false);
        }

        // PORTED_RVA: 0x5ea4d60
        public override bool CheckInput(References references, IInventoryStack inputStack)
        {
            if (_ignoreModulesSubstitutionCheck)
            {
                return true;
            }

            if (_modulesSubstitution.Count == 0)
            {
                return true;
            }

            if (inputStack.Id != _rewardStack.Item1)
            {
                return true;
            }

            if (inputStack is WeaponInventoryStack weaponStack
                && weaponStack.Id == GetWeaponStackId(references))
            {
                return HasModulesToSubstitute(weaponStack);
            }

            return true;
        }

        // PORTED_RVA: 0x5ea509c
        private bool HasModulesToSubstitute(WeaponInventoryStack weaponStack)
        {
            foreach (KeyValuePair<string, WeaponSlot> slotPair in weaponStack.Slots)
            {
                if (_modulesSubstitution.TryGetValue(slotPair.Value.CurrentModule.Id, out string replacement)
                    && replacement != slotPair.Value.CurrentModule.Id)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5ea5408
        public override void Make(IEntity player, IWorkbench workbench)
        {
            WeaponInventoryStack weaponStack = GetWeaponStack(
                GetWeaponStackId(player.Context.References),
                workbench.InputInventories);
            if (weaponStack == null)
            {
                return;
            }

            float durabilityRatio = (float)weaponStack.Durability / weaponStack.GetMaximumDurability();
            IInventoryStack rewardStack = InnerGetRewardStack(
                player.Context.References,
                new WorkbenchRecipeRewardStackContext(
                    _rewardStack.Item1,
                    _rewardStack.Item2.GetValue(),
                    durabilityRatio,
                    GetFilteredModules(player.Context.References, weaponStack.Slots)));
            PayPrice(player, workbench);
            _reward.Award(workbench, player.Context.Arguments);
            workbench.OutputInventories.Add(rewardStack);
        }

        // PORTED_RVA: 0x5ea59d4
        private IEnumerable<KeyValuePair<string, WeaponSlot>> GetFilteredModules(
            References references,
            IEnumerable<KeyValuePair<string, WeaponSlot>> slots)
        {
            var weaponModules = references.WeaponModules;
            foreach (KeyValuePair<string, WeaponSlot> slotPair in slots)
            {
                if (_modulesSubstitution.TryGetValue(slotPair.Value.CurrentModule.Id, out string newModuleId))
                {
                    slotPair.Value.SetModule(weaponModules[newModuleId]);
                }

                yield return slotPair;
            }
        }

        // PORTED_RVA: 0x5ea4edc
        private string GetWeaponStackId(References refs)
        {
            foreach (ValueTuple<string, IntPrivate> price in _price)
            {
                if (refs.StackDescriptions[price.Item1] is WeaponInventoryStackDescription)
                {
                    return price.Item1;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5ea58dc
        private static WeaponInventoryStack GetWeaponStack(string weaponStackId, IInventories inventories)
        {
            if (weaponStackId == null)
            {
                return null;
            }

            return inventories.GetStacksById<WeaponInventoryStack>(weaponStackId).FirstOrDefault();
        }

        // PORTED_RVA: 0x5ea5bc4
        protected override IInventoryStack InnerGetRewardStack(
            References references,
            WorkbenchRecipeRewardStackContext rewardStackContext)
        {
            InventoryStackDescription descr = references.StackDescriptions[rewardStackContext.StackId];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(
                descr.Type,
                new object[]
                {
                    rewardStackContext.StackId,
                    descr,
                    new Dictionary<string, object>(),
                });
            WeaponInventoryStack weaponStack = (WeaponInventoryStack)stack;

            IEnumerable<KeyValuePair<string, WeaponSlot>> modules = rewardStackContext.Slots.IsRight
                ? rewardStackContext.Slots.AsRight
                : GetFilteredModules(references, GetSlots(references));

            float durabilityMod = rewardStackContext.DurabilityModifier.IsRight
                ? rewardStackContext.DurabilityModifier.AsRight
                : 1f;

            int targetDurability = Math.Max(1, (int)(durabilityMod * weaponStack.Durability));
            weaponStack.ChangeAmount(_rewardStack.Item2.GetValue());
            weaponStack.SetDurability(targetDurability);
            weaponStack.SetModules(modules);
            return weaponStack;
        }

        // PORTED_RVA: 0x5ea60e0
        private IEnumerable<KeyValuePair<string, WeaponSlot>> GetSlots(References references)
        {
            InventoryStackDescription descr = references.StackDescriptions[_rewardStack.Item1];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(
                descr.Type,
                new object[]
                {
                    _rewardStack.Item1,
                    descr,
                    new Dictionary<string, object>(),
                });
            return stack is WeaponInventoryStack weaponStack
                ? weaponStack.Slots
                : Array.Empty<KeyValuePair<string, WeaponSlot>>();
        }
    }
}

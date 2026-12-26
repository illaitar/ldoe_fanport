// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseCharacterSelectionChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseCharacterSelectionChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6055030
        public UseCharacterSelectionChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606a70c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (!CheckIsDead(target) || CheckUseAfterDeath(context, target))
            {
                return CheckUse(context, owner, target);
            }
            return false;
        }

        // PORTED_RVA: 0x606a89c
        protected virtual bool CheckUse(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            if (!CheckIsDead(target))
            {
                return false;
            }
            return CheckInventory((CharacterModel)target);
        }

        // PORTED_RVA: 0x606a918
        protected bool CheckInventory(CharacterModel character)
        {
            for (int i = 0; i < character.Inventories.InventoryParts.Count; i++)
            {
                IInventory inventory = character.Inventories.InventoryParts[i];
                for (int j = 0; j < inventory.Cells.Count; j++)
                {
                    if (!inventory.Cells[j].IsEmpty())
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x606a780
        protected bool CheckIsDead(ILocationObject target)
        {
            return ((CharacterModel)target).IsDead;
        }

        // PORTED_RVA: 0x606a7f0
        protected bool CheckUseAfterDeath(BattleContext context, ILocationObject target)
        {
            CharacterModel character = (CharacterModel)target;
            return context.References.AvatarsView[character.AvatarDescription.Id].UseAfterDeath;
        }
    }
}

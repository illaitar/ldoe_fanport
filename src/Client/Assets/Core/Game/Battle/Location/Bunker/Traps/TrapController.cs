// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Traps.TrapController
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Traps;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle.Location.Bunker.Traps
{
    public abstract class TrapController : ControllerBase
    {
        protected GameManager Manager;
        protected IRequirement Requirement;
        protected LocationModel Location;
        protected BattleController BattleController;
        protected bool Inited;

        // PORTED_RVA: 0x4b8ac64
        public virtual void Init(GameManager manager, BattleController battleController, LocationModel location, TrapDescription trapDescription, string requirementId)
        {
            Location = location;
            Manager = manager;
            BattleController = battleController;
            Inited = true;
            if (!string.IsNullOrEmpty(requirementId))
            {
                Requirement = Manager.References.Requirements[requirementId].Requirement;
            }
        }

        // PORTED_RVA: 0x4b872dc
        protected static bool CheckEquipToProtect(IInventories equipInventory, IList<string> equipsToFind, out IDictionary<string, IInventoryStack> foundEquips)
        {
            foundEquips = new Dictionary<string, IInventoryStack>();
            foreach (IInventory inventoryPart in equipInventory.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        string id = cell.Stack.Id;
                        if (equipsToFind.Contains(id) && !foundEquips.ContainsKey(id) && (!(cell.Stack is IDurabilityInventoryStack durabilityInventoryStack) || durabilityInventoryStack.Durability > 0))
                        {
                            foundEquips.Add(id, cell.Stack);
                        }
                    }
                }
            }
            return foundEquips.Count > 0;
        }

        // PORTED_RVA: 0x4b87b50
        protected bool EquipReceiveDamage(CharacterModel character, int equipDamage, IList<string> equipList, IDictionary<string, IInventoryStack> characterEquips, bool equipFlg)
        {
            if (characterEquips == null)
            {
                return false;
            }
            bool flag = false;
            foreach (KeyValuePair<string, IInventoryStack> characterEquip in characterEquips)
            {
                if (characterEquip.Value is IDurabilityInventoryStack durabilityInventoryStack)
                {
                    durabilityInventoryStack.ChangeDurability(-equipDamage);
                    if (durabilityInventoryStack.Durability <= 0)
                    {
                        character.Equip.RemoveStack(durabilityInventoryStack);
                        flag = true;
                    }
                }
            }
            if (flag)
            {
                equipFlg = CheckEquipToProtect(character.Equip, equipList, out characterEquips);
            }
            return equipFlg;
        }

        // PORTED_RVA: 0x4b88004
        protected void CharacterReceiveDamage(CharacterModel character, int damageAmount, string sourceLabel = default)
        {
            if (!character.IsDead)
            {
                character.Hit(damageAmount, CachedTransform.position, BaseElementalAttackDescription.Instance, null, 0, null, HitSource.Trap, false, null, sourceLabel);
            }
        }

        // PORTED_RVA: 0x4b88430
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4b8add4
        protected TrapController()
        {
        }
    }
}

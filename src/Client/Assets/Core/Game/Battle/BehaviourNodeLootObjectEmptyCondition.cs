// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeLootObjectEmptyCondition
using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeLootObjectEmptyCondition : TypedDescription, IBehaviourConditionDescription
    {
        // PORTED_RVA: 0x4a4773c
        public BehaviourNodeLootObjectEmptyCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
        }

        // PORTED_RVA: 0x4a477c0
        public bool Check(Player player)
        {
            if (BehaviourNodeDialogHelper.TryGetCurrentDialog(player, string.Empty, out DialogController dialog) &&
                dialog is LootDialog lootDialog)
            {
                return !lootDialog.ThereIsLoot;
            }

            return false;
        }
    }
}

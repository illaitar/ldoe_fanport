// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TakeDragBoxChestChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TakeDragBoxChestChecker : LocationObjectCheckerBase
    {
        private const string InventoryIsFullStr = "ui_notify_inventory_is_full";

        // PORTED_RVA: 0x6068030
        public TakeDragBoxChestChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6068034
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel characterModel = (CharacterModel)owner;
            LootObjectModel lootObjectModel = (LootObjectModel)target;
            if (!lootObjectModel.Inventories.IsEmpty() && characterModel.DragBox.IsEmpty())
            {
                return true;
            }
            AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation(InventoryIsFullStr, true, 0, true, false, null, null, true), 100, "bad");
            return false;
        }
    }
}

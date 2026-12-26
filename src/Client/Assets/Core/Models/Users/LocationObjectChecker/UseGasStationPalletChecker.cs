// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseGasStationPalletChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseGasStationPalletChecker : LocationObjectCheckerBase
    {
        protected readonly string _notification;

        // PORTED_RVA: 0x606b628
        public UseGasStationPalletChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _notification = descrNode.GetString("notification", "ui_notify_pallet_box");
        }

        // PORTED_RVA: 0x606b6c4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            LocationObjectModel targetModel = (LocationObjectModel)target;
            CharacterModel character = (CharacterModel)owner;
            IInventoryCell cell = character.DragBox.InventoryParts[0].Cells[0];
            List<string> associationKeys = context.References.ContentViews[targetModel.Description.Id].ParamsNode.GetStringList("association_keys");
            if (!cell.IsEmpty() && associationKeys.Contains(cell.Stack.Id))
            {
                return true;
            }
            AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation(_notification, true, 0, true, false, null, null, true), 100, "bad");
            return false;
        }
    }
}

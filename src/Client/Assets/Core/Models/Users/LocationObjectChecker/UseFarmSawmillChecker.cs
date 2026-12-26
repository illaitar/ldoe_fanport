// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseFarmSawmillChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseFarmSawmillChecker : UseAcidBathChecker
    {
        protected override string SimpleUseStr
        {
            // PORTED_RVA: 0x606ae0c
            get => "ui_farm_cutter_simple_use";
        }

        // PORTED_RVA: 0x606ae4c
        public UseFarmSawmillChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606ae50
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            WorkbenchFurnitureBuilding building = (WorkbenchFurnitureBuilding)target;
            IInventories inputInventories = building.Workbench.InputInventories;
            IInventories outputInventories = building.Workbench.OutputInventories;
            CharacterModel character = (CharacterModel)owner;
            if (character.DragBox.IsEmpty())
            {
                if (building.Workbench.Working || !outputInventories.IsEmpty())
                {
                    return true;
                }
                Arguments.Arguments simpleArgs = new Arguments.Arguments();
                simpleArgs.AddString("message", LocalizationManager.GetTermTranslation(SimpleUseStr, true, 0, true, false, null, null, true));
                simpleArgs.AddString("type", "bad");
                reasoner.AddReason(1000, "simple_notify", simpleArgs);
                return false;
            }
            if (inputInventories.IsEmpty() && outputInventories.IsEmpty())
            {
                return true;
            }
            Arguments.Arguments arguments = new Arguments.Arguments();
            string term = !outputInventories.IsEmpty() ? NeedLootStr : BusyUseStr;
            arguments.AddString("message", LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true));
            arguments.AddString("type", "bad");
            reasoner.AddReason(1000, "simple_notify", arguments);
            return false;
        }
    }
}

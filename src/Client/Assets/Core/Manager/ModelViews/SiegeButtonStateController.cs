// PORTED_CLASS: Assets.Core.Manager.ModelViews.SiegeButtonStateController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public sealed class SiegeButtonStateController : UseButtonStateControllerBase<UseSiegeButtonModelState>
    {
        // PORTED_RVA: 0x58497fc
        public SiegeButtonStateController(UseSiegeButtonModelState state, UseContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }

        // PORTED_RVA: 0x5849884
        protected override Sprite GetIcon(ILocationObject locationObject)
        {
            IBuilding building = (IBuilding)locationObject;
            string stackId = "";
            if (building.FindDestructTool(_characterModel, Context.LocationModel, out IInventoryStack toolStack, out _))
            {
                stackId = toolStack.Id;
            }
            else
            {
                IReadOnlyDictionary<string, IntPrivate> destructTools = building.Description.DestructTools.Get(Context.LocationModel);
                if (destructTools != null && destructTools.Count > 0)
                {
                    stackId = destructTools.Keys.First();
                }
            }

            return _battleController.Manager.LoadManager.GetSprite(GetDestroyIcon(building, stackId));
        }

        // PORTED_RVA: 0x5849c50
        private string GetDestroyIcon(IBuilding building, string stackId)
        {
            if (!string.IsNullOrEmpty(stackId) &&
                _battleController.Manager.References.ToolsView.TryGetValue(stackId, out ToolViewDescription toolView) &&
                !string.IsNullOrEmpty(toolView.Icon))
            {
                return toolView.Icon;
            }

            if (building is GradableBuilding gradableBuilding &&
                gradableBuilding.GradeIndex == gradableBuilding.GradableBuildingDescription.Grades.Count - 1)
            {
                return "UI/Icon_Use";
            }

            return "UI/Icon_Axe";
        }

        // PORTED_RVA: 0x5849e84
        protected override bool GetAvailable(ILocationObject newitem)
        {
            return State.CheckTarget(Context, newitem);
        }
    }
}

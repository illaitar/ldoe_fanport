// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseAcidBathLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseAcidBathLocationActionView : LocationActionView<UseAcidBathLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly DragBoxOpenStructureController _structureController;

        // PORTED_RVA: 0x465c540
        public UseAcidBathLocationActionView(GameManager manager, BattleController battleController, UseAcidBathLocationAction action)
            : base(manager, battleController, action)
        {
            _structureController = (DragBoxOpenStructureController)BattleController.BuilderController.GetBuildingController(Action.Furniture, Action.Furniture.X, Action.Furniture.Y);
            Action.ShowAcidBathDialog += OnShowAcidBathDialog;
        }

        // PORTED_RVA: 0x465c70c
        private void OnShowAcidBathDialog()
        {
            if (!BattleController.IsHome && !Action.Furniture.Workbench.OutputInventories.IsEmpty())
            {
                StructureView structureView = Manager.References.FurnitureViews[Action.Furniture.Id];
                Dictionary<string, object> lootParams = new Dictionary<string, object>
                {
                    { "inventories", Action.Furniture.Workbench.OutputInventories },
                    { "title_icon", structureView.LootTitleSprite },
                    { "title_label", LocalizationManager.GetTermTranslation(structureView.Name) },
                    { "loot_source", structureView.AnalyticsTag }
                };
                Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("loot", lootParams));
                Manager.SoundManager.PlaySound(structureView.LootSound);
                return;
            }

            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "workbench", Action.Furniture.Workbench },
                { "uid", Action.Furniture.Guid },
                { "furniture_structure_controller", Action.Furniture },
                { "location", Action.Context.LocationModel.Id }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("circular_saw_workbench_dialog", dialogParams));
        }

        // PORTED_RVA: 0x465ccc0
        protected override void OnActionComplete(ILocationAction action)
        {
            Detach();
        }

        // PORTED_RVA: 0x465ccc4
        private void Detach()
        {
            Action.ShowAcidBathDialog -= OnShowAcidBathDialog;
        }

        // PORTED_RVA: 0x465cd54
        protected override void OnDispose()
        {
            Detach();
            base.OnDispose();
        }
    }
}

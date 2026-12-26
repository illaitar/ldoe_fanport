// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.TutorialDialog.PossibleItemsTutorialSubDialogPageController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;

namespace Client.Game.Dialogs.OverlayDialogs.TutorialDialog
{
    public sealed class PossibleItemsTutorialSubDialogPageController : BaseTutorialSubDialogController<PossibleItemsTutorialSubDialogView>
    {
        private readonly ICollection<object> _stackIds;

        // PORTED_RVA: 0x5123aec
        public PossibleItemsTutorialSubDialogPageController(GameManager manager, PossibleItemsTutorialSubDialogView view, ICollection<object> stackIds)
            : base(manager, view)
        {
            _stackIds = stackIds;
        }

        // PORTED_RVA: 0x5123b68
        protected override void OnActivate()
        {
            InitSets();
        }

        // PORTED_RVA: 0x5123b6c
        private void InitSets()
        {
            for (int i = 0; i < _view.ViewList.Count; i++)
            {
                _view.ViewList[i].gameObject.SetSafeActive(false);
            }

            if (_stackIds == null)
            {
                return;
            }

            Descriptions<InventoryStackDescription> inventoryStacks = _manager.Player.References.InventoryStacks;
            int index = 0;
            foreach (object stackId in _stackIds)
            {
                if (inventoryStacks.TryGetValue(stackId.ToString(), out InventoryStackDescription description))
                {
                    RewardCell cell = _view.ViewList[index];
                    cell.gameObject.SetSafeActive(true);
                    cell.Init(_manager, GetInfo(description.Id));
                    cell.Draw();
                    index++;
                }
            }
        }

        // PORTED_RVA: 0x5123fa4
        private SingleRewardInfo GetInfo(string id)
        {
            InventoryStackView view = _manager.References.InventoryStackViews[id];
            InventoryStackDescription description = _manager.References.InventoryStacks[id];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, id, description, EmptyRaw.Default);
            SingleRewardInfo info = new SingleRewardInfo(view.Id, view.Sprite, 1d, view.Name, view.Description);
            info.SetInventoryStack(stack);
            return info;
        }
    }
}

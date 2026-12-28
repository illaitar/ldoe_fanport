// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxDogLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Pets.NewPuppy;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Users;
using Client.Helpers;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxDogLogic : InboxItemLogic<ShopInboxItem>
    {
        // PORTED_RVA: 0x496170c
        public InboxDogLogic(GameManager gameManager, DogInboxItem inboxItem, InboxItemContainer itemContainer)
            : base(gameManager, inboxItem, itemContainer)
        {
        }

        // PORTED_RVA: 0x496177c
        protected override void OnDraw()
        {
            ShopInboxItemDescription inboxItemDescription = _gameManager.References.ShopInboxItemsDescription.Items[_inboxItem.Description.Id];
            InventoryStackView stackView = _gameManager.References.InventoryStackViews[inboxItemDescription.StackId];
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(stackView.Sprite);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.SetTerm(stackView.Name);
        }

        // PORTED_RVA: 0x49618dc
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x4961964
        protected override void OnOpenDialog()
        {
            if (!_inboxItem.Check(_gameManager.Player))
            {
                return;
            }

            _gameManager.SoundManager.PlaySound("sounds_other_take_loot");
            Player player = _gameManager.Player;
            Arguments args = Arguments.GetFromPool();
            args.AddEntity("location", _gameManager.LocationsManager.Current);

            if (!_gameManager.Player.GlobalMapMovement.InsideHomeLocation)
            {
                _itemContainer.LabelNotifyController.Show(LocalizationManager.GetTermTranslation("lock_home_return_to"));
                return;
            }

            if (!UpgradeBuildingHelper.TryGetBuildingsOrNextGrade(_gameManager.References, _gameManager.LocationsManager.Current, "workbench_dog_enclosure", out IList<IFurnitureBuilding> buildings))
            {
                _itemContainer.LabelNotifyController.Show(string.Format(
                    LocalizationManager.GetTermTranslation("ui_pet_enclosure_is_not_built"),
                    LocalizationManager.GetTermTranslation("inventory_stack_view_buildingsite_dog_enclosure_name")));
                return;
            }

            if (!player.References.Requirements["dog_enclosure_has_free_space"].Requirement.Check(_gameManager.Player, args))
            {
                _itemContainer.LabelNotifyController.Show(string.Format(
                    LocalizationManager.GetTermTranslation("ui_pet_enclosure_is_full"),
                    LocalizationManager.GetTermTranslation("inventory_stack_view_buildingsite_dog_enclosure_name")));
                return;
            }

            PetWorkbench workbench = buildings[0].Get<PetWorkbench>("workbench");
            InventoryStackDescription stackDescription = _gameManager.References.InventoryStacks[_inboxItem.Description.StackId];
            PetBoxInventoryStack petBoxStack = (PetBoxInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, _inboxItem.Description.StackId, stackDescription, EmptyRaw.Default);
            InventoriesAddInfo addInfo = workbench.AddChildPet(_gameManager, petBoxStack);
            if (!addInfo.Result)
            {
                return;
            }

            ChildPetInventoryStack childStack = (ChildPetInventoryStack)addInfo.AddedCellInfo.Cell.Stack;
            NewPuppyDialogController dialog = _gameManager.ModelView.DialogsModel.OverlayDialogs.Get<NewPuppyDialogController>("new_puppy");
            dialog.Show();
            dialog.SetNewPuppy(childStack);
            _inboxItem.Take(_gameManager.Player);
        }
    }
}

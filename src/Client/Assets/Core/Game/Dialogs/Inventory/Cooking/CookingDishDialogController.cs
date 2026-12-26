// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishDialogController
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishDialogController : DialogController
    {
        [SerializeField]
        private CookingDishDialogContainer _container;
        private string _currentRecipeId;
        private KitchenWorkbench _kitchenWorkbench;
        private CookingDishMenuController _menuController;
        private readonly Selection<KitchenWorkbenchRecipeDescription> _recipeSelection = new Selection<KitchenWorkbenchRecipeDescription>();
        private CookingDishController _dishController;

        // PORTED_RVA: 0x50fbff0
        public override string DialogId => "kitchen_cooking";

        // PORTED_RVA: 0x50fc030
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50fc034
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50fc04c
        protected override void OnShow()
        {
            IBuilding targetObject = GetParam<IBuilding>("target_object");
            BattleContext battleContext = GetParam<BattleContext>("battle_context");
            _kitchenWorkbench = targetObject.GetProperty<KitchenWorkbench>("workbench");
            string buildingId = targetObject.UId;
            string locationId = battleContext.LocationModel.Id;
            _menuController = new CookingDishMenuController(Manager, _kitchenWorkbench, _recipeSelection, _container);
            _menuController.Activate();
            _dishController = new CookingDishController(Manager, _container.DishContainer, _kitchenWorkbench, _recipeSelection, buildingId, locationId);
            _dishController.Activate();
            SetActiveCameraDrag(false);
            _container.Root.SetActive(true);
            _container.CloseButton.onClick.AddListener(CloseDialog);
        }

        // PORTED_RVA: 0x50fc4a4
        protected override void OnHide()
        {
            InnerDispose();
            _container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x50fc598
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50fc5a0
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50fc4d4
        private void InnerDispose()
        {
            _container.CloseButton.onClick.RemoveListener(CloseDialog);
            _dishController?.Deactivate();
            _menuController?.Deactivate();
        }

        // PORTED_RVA: 0x50fc5a4
        public CookingDishDialogController()
        {
        }
    }
}

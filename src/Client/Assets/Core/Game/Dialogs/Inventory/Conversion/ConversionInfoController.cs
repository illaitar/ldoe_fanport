// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.ConversionInfoController
using System.Linq;
using Assets.Core.Game;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion
{
    public class ConversionInfoController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public ConversionInfoContainer Container;
        private GameManager _manager;
        private InventoryViewModel _inventoryViewModel;
        private string _rewardStackId;

        // PORTED_RVA: 0x513603c
        public void Init(GameManager manager, InventoryViewModel inventoryViewModel)
        {
            _manager = manager;
            _inventoryViewModel = inventoryViewModel;
        }

        // PORTED_RVA: 0x5134b54
        public void UpdateResultInfo(IInventory materialInventory, IInventoryCell resultCell, IWorkbench workbench)
        {
            bool active = false;
            if (!materialInventory.IsEmpty() || materialInventory.Cells.Count == 0)
            {
                if (resultCell.IsEmpty())
                {
                    IWorkbenchRecipeDescription recipe = workbench.Recipe;
                    if (recipe == null)
                    {
                        foreach (string id in workbench.Description.Recipes.Keys.OrderByDescending(id => _manager.References.WorkbenchRecipes[id].Price.Count))
                        {
                            IWorkbenchRecipeDescription candidate = _manager.References.WorkbenchRecipes[id];
                            if (candidate.CheckToWork(_manager.Player)
                                && candidate.CheckPrice(materialInventory)
                                && candidate.Price.All(price => workbench.InputInventories.GetStacksById(price.Item1).All(stack => candidate.CheckInput(_manager.References, stack))))
                            {
                                recipe = candidate;
                                break;
                            }
                        }
                    }

                    if (recipe != null)
                    {
                        InventoryStackView stackView = _manager.References.InventoryStackViews[recipe.RewardStack.Item1];
                        IEither<Unit, IInventoryStack> rewardStack = recipe.GetRecipeRewardStack(_manager.References);
                        _rewardStackId = recipe.RewardStack.Item1;
                        Container.ResultIcon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
                        Container.ResultIcon.SetNativeSize();
                        if (rewardStack.IsRight)
                        {
                            WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, rewardStack.AsRight)
                                .Draw(Container, _manager.LoadManager.GetSprite);
                        }
                        active = true;
                    }
                }
            }

            Container.ResultIcon.enabled = active;
            Container.RaycastTarget.enabled = active;
            if (!active)
            {
                Container.SetElementalModifierActive(false);
            }
            enabled = active;
        }

        // PORTED_RVA: 0x513607c
        public void OnPointerDown(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(_rewardStackId, Container.RootTransform.position, new Vector3(0f, 40f, 0f));
        }

        // PORTED_RVA: 0x51360ec
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5136118
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x513611c
        public ConversionInfoController()
        {
        }
    }
}

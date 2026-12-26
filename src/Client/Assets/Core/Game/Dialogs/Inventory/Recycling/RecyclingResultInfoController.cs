// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingResultInfoController
namespace Assets.Core.Game.Dialogs.Inventory.Recycling
{
    public class RecyclingResultInfoController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.RectTransform RootTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image ResultIcon;
        public global::UnityEngine.UI.Image RaycastTarget;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel _inventoryViewModel;
        private string _text;
        private string _caption;
        private int _cellIndex;
        private global::Assets.Core.Models.Builder.Workbench.IWorkbench _workbench;
        private bool _initialized;

        // PORTED_RVA: 0x50a81dc
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench, int cellIndex)
        {
            _manager = manager;
            _workbench = workbench;
            _inventoryViewModel = inventoryViewModel;
            _cellIndex = cellIndex;
            _initialized = true;
        }

        // PORTED_RVA: 0x50a8f7c
        public void UpdateResultInfo()
        {
            if (!_initialized)
            {
                return;
            }
            bool hasInfo = false;
            if (!_workbench.InputInventories.IsEmpty()
                && _workbench.OutputInventories.InventoryParts[0].Cells[_cellIndex].IsEmpty()
                && _workbench.Recipe != null)
            {
                var recipeDescr = _manager.References.WorkbenchRecipes.Get<global::Assets.Core.Models.Builder.Workbench.RecyclingWorkbenchRecipeDescription>(_workbench.Recipe.Id);
                if (_cellIndex < recipeDescr.OutputStacks.Count)
                {
                    var stackView = _manager.References.InventoryStackViews[recipeDescr.OutputStacks[_cellIndex]];
                    _caption = stackView.Name;
                    _text = stackView.Description;
                    ResultIcon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
                    ResultIcon.SetNativeSize();
                    hasInfo = true;
                }
            }
            ResultIcon.enabled = hasInfo;
            RaycastTarget.enabled = hasInfo;
            enabled = hasInfo;
        }

        // PORTED_RVA: 0x50ac110
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.ShowTooltip(
                global::I2.Loc.LocalizationManager.GetTranslation(_caption),
                global::I2.Loc.LocalizationManager.GetTranslation(_text),
                RootTransform.position,
                global::UnityEngine.Vector2.zero,
                true);
        }

        // PORTED_RVA: 0x50ac17c
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x50ac1a8
        public override void Dispose()
        {
            _initialized = false;
        }

        // PORTED_RVA: 0x50ac1b0
        public RecyclingResultInfoController()
        {
        }
    }
}

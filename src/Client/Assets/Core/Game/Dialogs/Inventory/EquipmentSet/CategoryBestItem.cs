// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.CategoryBestItem
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Equip;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public sealed class CategoryBestItem : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private CategoryBestItemContainer _container;
        private GameManager _manager;
        private Selection<SetDescription> _equipmentSetSelection;
        private string _stackTag;
        private Sprite _defaultSprite;
        private IDurabilityInventoryStack _stack;
        private static readonly Color32 NormalColor = new Color32(0x27, 0x61, 0x61, 0xff);
        private static readonly Color32 BrokenColor = new Color32(0xa3, 0x2d, 0x21, 0xff);
        private const float BrokenTrigger = 0.25f;

        // PORTED_RVA: 0x50e1510
        public void Init(GameManager manager, Selection<SetDescription> equipmentSetSelection, string stackTag, string defaultSprite)
        {
            _container.Root.SetSafeActive(true);
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _equipmentSetSelection = equipmentSetSelection;
            _stackTag = stackTag;
            _defaultSprite = _manager.LoadManager.GetSprite(defaultSprite);
            UpdateSprite(_equipmentSetSelection.Item);
            Attach();
        }

        // PORTED_RVA: 0x50e172c
        private void Attach()
        {
            _equipmentSetSelection.Selected += OnEquipmentSetSelected;
        }

        // PORTED_RVA: 0x50e17d0
        private void Detach()
        {
            _equipmentSetSelection.Selected -= OnEquipmentSetSelected;
        }

        // PORTED_RVA: 0x50e1874
        private void OnEquipmentSetSelected(Selection<SetDescription> self, SetDescription oldItem, SetDescription newItem)
        {
            UpdateSprite(newItem);
        }

        // PORTED_RVA: 0x50e1628
        private void UpdateSprite(SetDescription set)
        {
            Sprite sprite = GetAppropriateSpriteForSet(set);
            _container.Image.sprite = sprite != null ? sprite : _defaultSprite;
        }

        // PORTED_RVA: 0x50e187c
        private Sprite GetAppropriateSpriteForSet(SetDescription set)
        {
            if (set == null)
            {
                return _defaultSprite;
            }
            string stackId = set.GetAppropriateStack(_stackTag);
            if (stackId != null)
            {
                return _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[stackId].Sprite);
            }
            return _defaultSprite;
        }

        // PORTED_RVA: 0x50e1930
        public void UpdateStack(IInventoryStack stack)
        {
            _stack = stack as IDurabilityInventoryStack;
            _container.AlphaState.State = _stack != null ? 1 : 0;
            UpdateDurability(_stack != null);
        }

        // PORTED_RVA: 0x50e19e0
        private void UpdateDurability(bool active)
        {
            _container.DurabilityGO.SetSafeActive(active);
            if (!active)
            {
                return;
            }
            _container.DurabilityGO.SetSafeActive(true);
            float fill = (float)_stack.Durability / _stack.GetMaximumDurability();
            _container.DurabilityBar.SetPreparedColor(fill < BrokenTrigger ? BrokenColor : NormalColor);
            _container.DurabilityBar.fillAmount = Mathf.Clamp01(fill);
        }

        // PORTED_RVA: 0x50e1c14
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _container.Root.SetSafeActive(false);
            Detach();
        }

        // PORTED_RVA: 0x50e1c80
        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            if (!InitedController || _equipmentSetSelection.Item == null)
            {
                return;
            }
            string stackId = _equipmentSetSelection.Item.GetAppropriateStack(_stackTag);
            if (stackId == null)
            {
                return;
            }
            _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(stackId, _container.Transform.position, Vector3.zero, false);
        }

        // PORTED_RVA: 0x50e1d9c
        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            if (!InitedController)
            {
                return;
            }
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x50e1ddc
        public CategoryBestItem()
        {
        }
    }
}

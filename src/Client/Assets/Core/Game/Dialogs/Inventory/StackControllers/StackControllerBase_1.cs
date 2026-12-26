// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.StackControllerBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryCell;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public abstract class StackControllerBase<T> : IStackController, Common.ReactCore.IController where T : IInventoryStack
    {
        protected InventoryStackView InventoryStackView;
        protected Sprite Icon;
        protected readonly GameManager Manager;
        protected readonly InventoryViewModel InventoryViewModel;
        protected readonly InventoryCellContainer Container;
        private readonly EntityContext _entityContext;
        private readonly IStackTagsViewController _tagViewController;

        // PORTED_RVA: 0x7b5de44
        public Sprite BackgroundSprite { get; }

        // PORTED_RVA: 0x7b5de4c
        public Color BackgroundSpriteColor { get; }

        // PORTED_RVA: 0x7b5de58
        // PORTED_RVA: 0x7b5de60
        public bool IsEnabled { get; private set; }

        // PORTED_RVA: 0x7b5de68
        // PORTED_RVA: 0x7b5de70
        public int MaxAmountInCell { get; private set; }

        // PORTED_RVA: 0x7b5de78
        protected T Stack { get; }

        // PORTED_RVA: 0x7b5de80
        protected StackControllerBase(GameManager manager, InventoryViewModel inventoryViewModel, InventoryCellContainer container, T stack)
        {
            Manager = manager;
            InventoryViewModel = inventoryViewModel;
            Container = container;
            Stack = stack;
            InventoryStackView = Manager.References.InventoryStackViews[Stack.Id];
            _entityContext = Manager.EntityContext;
            BackgroundSprite = InventoryStackView.IsBuilderItem ? Container.InactiveSpecialSprite : Container.InactiveSprite;
            BackgroundSpriteColor = InventoryStackView.IsBuilderItem ? Container.InactiveSpecialSpriteColor : Container.InactiveSpriteColor;
            MaxAmountInCell = Stack.GetMaxAmount();
            _tagViewController = new StackTagsViewController(manager, container, stack);
        }

        // PORTED_RVA: 0x7b5e0d8
        public virtual void Activate()
        {
            LoadIcon();
            Container.Icon.enabled = true;
            Container.Icon.sprite = Icon;
            if (Container.UseNativeSize)
            {
                Container.Icon.SetNativeSize();
            }
            ResetDurabilityBarView();
            ResetCatsRankView();
            InventoryViewModel.ResourceChanged.Item = Stack;
            Container.Background.sprite = BackgroundSprite;
            _tagViewController.Activate();
        }

        // PORTED_RVA: 0x7b5e25c
        protected virtual void LoadIcon()
        {
            Icon = Manager.LoadManager.GetSprite(InventoryStackView.Sprite);
        }

        // PORTED_RVA: 0x7b5e2a0
        public virtual void SetEnabled(bool state)
        {
            IsEnabled = state;
            if (state)
            {
                Container.Icon.sprite = Icon;
                if (Container.UseNativeSize)
                {
                    Container.Icon.SetNativeSize();
                }
                Container.Icon.enabled = true;
            }
            _tagViewController.SetEnabled(state);
        }

        // PORTED_RVA: 0x7b5e3b4
        public void InitStackBehaviours(IEntity owner)
        {
            if (Stack != null)
            {
                Stack.InitBehaviours(_entityContext, owner);
            }
        }

        // PORTED_RVA: 0x7b5e470
        public void DisposeStackBehaviours(IEntity entity)
        {
            if (Stack != null)
            {
                Stack.DisposeBehaviours(entity);
            }
        }

        // PORTED_RVA: 0x7b5e524
        public void Update(IInventoryCell inventoryCell, double deltaTime)
        {
            if (Stack != null)
            {
                Stack.UpdateBehaviours(_entityContext, inventoryCell, deltaTime);
            }
            UpdateStack();
        }

        // PORTED_RVA: 0x7b5e600
        protected void UpdateBrokenDurabilityBar(IDurabilityInventoryStack stack)
        {
            if (Container.BrokenDurabilityBar == null)
            {
                return;
            }

            float availableDurability = GetAvailableDurability(stack);
            Container.BrokenDurabilityBar.SetSafeActive(!Mathf.Approximately(availableDurability, 1f));
            Container.MaxDurabilityBar.fillAmount = availableDurability;
            Container.DurabilityBar.fillAmount = Mathf.Clamp01(availableDurability * ((float)stack.Durability / stack.GetDecreasedMaximumDurability()));
        }

        // PORTED_RVA: 0x7b5e840
        private static float GetAvailableDurability(IDurabilityInventoryStack stack)
        {
            if (stack.DurabilityStackDescription.MaxRechargeableCount == 0)
            {
                return 1f;
            }

            return (float)stack.GetDecreasedMaximumDurability() / stack.GetMaximumDurability();
        }

        // PORTED_RVA: 0x7b5e9c0
        protected virtual void UpdateStack()
        {
        }

        // PORTED_RVA: 0x7b5e9c4
        public virtual void Show()
        {
        }

        // PORTED_RVA: 0x7b5e9c8
        public virtual void Hide()
        {
        }

        // PORTED_RVA: 0x7b5e9cc
        public void SetStackMaxAmount(int maxAmountInCell)
        {
            MaxAmountInCell = maxAmountInCell;
        }

        // PORTED_RVA: 0x7b5e9d4
        private void ResetDurabilityBarView()
        {
            if (Container.BrokenDurabilityBar == null)
            {
                return;
            }

            DisableBrokenDurabilityBar();
            Container.MaxDurabilityBar.fillAmount = 1f;
            Container.DurabilityBar.fillAmount = 0f;
        }

        // PORTED_RVA: 0x7b5ea90
        private void ResetCatsRankView()
        {
            if (Container.CatsRank == null)
            {
                return;
            }

            Container.CatsRank.gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x7b5eb34
        protected void DisableBrokenDurabilityBar()
        {
            if (Container.BrokenDurabilityBar != null && Container.BrokenDurabilityBar.activeSelf)
            {
                Container.BrokenDurabilityBar.SetActive(false);
            }
        }

        // PORTED_RVA: 0x7b5ebc8
        public virtual void Deactivate()
        {
            ResetDurabilityBarView();
            Container.Icon.enabled = false;
            ResetCatsRankView();
            InventoryViewModel.ResourceChanged.Item = Stack;
            Icon = null;
            _tagViewController.Deactivate();
        }
    }
}

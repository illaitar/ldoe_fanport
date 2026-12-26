// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CompanionHudButtonController
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Companions;
using Assets.Core.Models.Companions;
using Assets.Core.Models.InventoryModels;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public abstract class CompanionHudButtonController : UiPushButtonController
    {
        protected const string ClickSound = "sounds_interface_main_click";

        private readonly List<CompanionPriceItem> _restorePrice = new List<CompanionPriceItem>();
        private IInventories _inventories;
        private IInventories _equip;

        // PORTED_RVA: 0x4d04058
        // PORTED_RVA: 0x4d04060
        protected CompanionService Companions { get; private set; }

        // PORTED_RVA: 0x4d04068
        // PORTED_RVA: 0x4d04070
        protected CompanionHudButtonContainer HudContainer { get; private set; }

        // PORTED_RVA: 0x4d04078
        protected sealed override void OnInit()
        {
            HudContainer = (CompanionHudButtonContainer)Container;
            Companions = Manager.Player.Companions;
            Companions.Changed += OnCompanionChanged;
            Companions.Spawner.BodyChanged += OnCompanionChanged;
            Manager.Player.Context.ModelView.SecondsRate.OnTick += OnSecondTick;
            _inventories = Manager.Player.Character.Inventories;
            _inventories.InventoryChanged += OnInventoriesChanged;
            _equip = Manager.Player.Character.Equip;
            _equip.InventoryChanged += OnInventoriesChanged;
            OnHudInit();
            RefreshFieldCompanion();
        }

        // PORTED_RVA: 0x4d0446c
        protected virtual void OnHudInit()
        {
        }

        protected abstract void Refresh(string companionId, CompanionViewDescription view);

        // PORTED_RVA: 0x4d04470
        protected virtual void OnSecondTick()
        {
        }

        // PORTED_RVA: 0x4d04474
        protected virtual void OnInventoryChanged()
        {
        }

        // PORTED_RVA: 0x4d04478
        protected override void OnDown(PointerEventData eventData)
        {
            HudContainer.PlayPress();
            base.OnDown(eventData);
        }

        // PORTED_RVA: 0x4d044e4
        protected override void OnUp(PointerEventData eventData)
        {
            HudContainer.ReleasePress();
            base.OnUp(eventData);
        }

        // PORTED_RVA: 0x4d001cc
        protected override void OnCancel()
        {
            HudContainer.ReleasePress();
        }

        // PORTED_RVA: 0x4d04548
        public void ShowHint(string term)
        {
            if (HudContainer != null)
            {
                HudContainer.ShowHint(term);
            }
        }

        // PORTED_RVA: 0x4d04558
        protected virtual void ShowHintTerm(string term)
        {
            HudContainer.ShowHint(term);
        }

        // PORTED_RVA: 0x4d02ae4
        protected void SetIcon(string sprite)
        {
            if (!string.IsNullOrEmpty(sprite))
            {
                HudContainer.SetIcon(Manager.LoadManager.GetSprite(sprite));
            }
        }

        // PORTED_RVA: 0x4cffd40
        protected bool TryGetView(string companionId, out CompanionViewDescription view)
        {
            return Manager.References.CompanionsView.TryGet(companionId, out view);
        }

        // PORTED_RVA: 0x4d033b4
        protected bool TryRestoreStamina(string companionId)
        {
            if (!Companions.RestoreWithItem(companionId))
            {
                return false;
            }

            Manager.SoundManager.PlaySound(ClickSound);
            return true;
        }

        // PORTED_RVA: 0x4d02b54
        protected double GetRestoreItemCount(string companionId)
        {
            if (!Companions.TryGetDescription(companionId, out CompanionDescription description))
            {
                return 0d;
            }

            _restorePrice.Clear();
            CompanionPriceItem.Collect(Manager, description.StaminaRestorePrice, _restorePrice);
            return _restorePrice.Count > 0 ? _restorePrice[0].Amount : 0d;
        }

        // PORTED_RVA: 0x4d0456c
        private void OnCompanionChanged(string companionId)
        {
            RefreshFieldCompanion();
        }

        // PORTED_RVA: 0x4d04570
        private void OnInventoriesChanged(IInventories inventories)
        {
            OnInventoryChanged();
        }

        // PORTED_RVA: 0x4d04408
        protected void RefreshFieldCompanion()
        {
            if (Companions.TryGetFieldCompanion(out string companionId) && TryGetView(companionId, out CompanionViewDescription view))
            {
                Refresh(companionId, view);
            }
        }

        // PORTED_RVA: 0x4d00584
        protected override void SelfOnDisable()
        {
            if (HudContainer != null)
            {
                HudContainer.HideHint();
                HudContainer.ReleasePress();
            }
        }

        // PORTED_RVA: 0x4d006ec
        protected override void OnDispose()
        {
            if (Companions == null)
            {
                return;
            }

            Companions.Changed -= OnCompanionChanged;
            Companions.Spawner.BodyChanged -= OnCompanionChanged;
            Manager.Player.Context.ModelView.SecondsRate.OnTick -= OnSecondTick;
            _inventories.InventoryChanged -= OnInventoriesChanged;
            _equip.InventoryChanged -= OnInventoriesChanged;
        }

        // PORTED_RVA: 0x4d03438
        protected CompanionHudButtonController()
        {
        }
    }
}

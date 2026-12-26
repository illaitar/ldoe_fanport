// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.WeaponStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.Tooltip;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponModules.View;
using Assets.Core.Models.WeaponSlots;
using Extensions;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class WeaponStackController : StackControllerBase<WeaponInventoryStack>
    {
        private static Color32 _normalColor = new Color32(39, 97, 97, 255);
        private static Color32 _brokenColor = new Color32(163, 45, 33, 255);
        private float _cachedFontSize;
        private float _cachedSpacing;
        private TextAlignmentOptions _cachedAlignment;
        private Color _cachedColor;
        private Vector3 _cachedAnchoredPosition;
        private WeaponModulesTooltipRarityViewDescription _weaponModulesTooltipRarityViewDescription;
        private const float BrokenTrigger = 0.25f;
        private bool _shown;
        private readonly float _targetSpacing = -10f;
        private readonly float _targetFontSize = 67f;
        private readonly float _targetY = -12f;
        private readonly float _targetLeft = 6f;

        // PORTED_RVA: 0x509ce40
        public WeaponStackController(GameManager manager, InventoryViewModel inventoryViewModel, InventoryCellContainer container, WeaponInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }

        // PORTED_RVA: 0x509cec4
        public override void Activate()
        {
            base.Activate();
            Stack.DurabilityChanged += StackOnDurabilityChanged;
            Stack.SlotsChanged += OnSlotsChanged;
        }

        // PORTED_RVA: 0x509cff0
        private void OnSlotsChanged(WeaponInventoryStack stack)
        {
            UpdateSlots();
        }

        // PORTED_RVA: 0x509cff4
        private void UpdateSlots()
        {
            string text = string.Empty;
            int modifiedCount = 0;
            int hiddenCount = 0;

            foreach (KeyValuePair<string, WeaponSlot> slotPair in Stack.Slots)
            {
                WeaponSlot slot = slotPair.Value;
                if (slot.Description.DefaultModule != slot.CurrentModule.Id)
                {
                    WeaponModuleView view = Manager.References.WeaponModuleView[slot.CurrentModule.Id];
                    WeaponModuleRarityViewDescription rarity = _weaponModulesTooltipRarityViewDescription.ViewDescriptions[view.Rarity];
                    text += string.Format("<color=#{0}>{1}", ColorUtility.ToHtmlStringRGBA(rarity.PointColor), '.');
                    modifiedCount++;
                }

                if (slot.Description.Hidden)
                {
                    hiddenCount++;
                }
            }

            int emptyCount = ((WeaponInventoryStackDescription)Stack.GetDescription()).Slots.Count - (modifiedCount + hiddenCount);
            if (emptyCount > 0)
            {
                text = string.Format("<color=#{0}>{1}", ColorUtility.ToHtmlStringRGBA(_weaponModulesTooltipRarityViewDescription.EmptyCellColor), new string('.', emptyCount)) + text;
            }

            Container.CountLabel.text = text;
            Container.CountLabel.alignment = TextAlignmentOptions.BottomRight;
        }

        // PORTED_RVA: 0x509d5a0
        private void StackOnDurabilityChanged(IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            UpdateDurability();
        }

        // PORTED_RVA: 0x509d5a4
        private void UpdateDurability()
        {
            if (Container.DurabilityBar == null)
            {
                return;
            }

            int durability = Stack.Durability;
            int maxDurability = Stack.GetMaximumDurability();
            float ratio = (float)durability / maxDurability;
            Container.DurabilityBar.SetPreparedColor(ratio >= BrokenTrigger ? _normalColor : _brokenColor);
            Container.DurabilityBar.fillAmount = ratio;
            UpdateBrokenDurabilityBar(Stack);
        }

        // PORTED_RVA: 0x509d778
        public override void SetEnabled(bool state)
        {
            base.SetEnabled(state);
            Container.DurabilityGo.SetActive(state);
            if (!state)
            {
                DisableBrokenDurabilityBar();
            }
            Container.CountLabel.enabled = state;
        }

        // PORTED_RVA: 0x509d830
        public override void Show()
        {
            if (!_shown)
            {
                _cachedFontSize = Container.CountLabel.fontSize;
                _cachedSpacing = Container.CountLabel.characterSpacing;
                _cachedAlignment = Container.CountLabel.alignment;
                _cachedColor = Container.CountLabel.color;
                _cachedAnchoredPosition = Container.CountLabel.rectTransform.anchoredPosition;
            }

            base.Show();
            UpdateDurability();
            Container.DurabilityGo.SetSafeActive(true);
            Container.CountLabel.enabled = true;
            Container.CountLabel.rectTransform.anchoredPosition = (Vector2)_cachedAnchoredPosition + new Vector2(_targetLeft, _targetY);
            Container.CountLabel.characterSpacing = _targetSpacing;
            Container.CountLabel.fontSize = _targetFontSize;
            _weaponModulesTooltipRarityViewDescription = Manager.References.WeaponModulesTooltipRarityViewDescription;
            UpdateSlots();
            _shown = true;
        }

        // PORTED_RVA: 0x509d9b4
        public override void Hide()
        {
            if (!_shown)
            {
                return;
            }

            base.Hide();
            Container.CountLabel.rectTransform.anchoredPosition = _cachedAnchoredPosition;
            Container.CountLabel.characterSpacing = _cachedSpacing;
            Container.CountLabel.fontSize = _cachedFontSize;
            Container.CountLabel.color = _cachedColor;
            Container.CountLabel.alignment = _cachedAlignment;
            Container.CountLabel.enabled = false;
            Container.DurabilityGo.SetActive(false);
            DisableBrokenDurabilityBar();
            _shown = false;
        }

        // PORTED_RVA: 0x509db04
        public override void Deactivate()
        {
            Hide();
            Stack.DurabilityChanged -= StackOnDurabilityChanged;
            Stack.SlotsChanged -= OnSlotsChanged;
            base.Deactivate();
        }
    }
}

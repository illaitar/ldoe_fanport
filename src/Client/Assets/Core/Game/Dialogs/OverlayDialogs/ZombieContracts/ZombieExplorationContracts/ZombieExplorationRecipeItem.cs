// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts.ZombieExplorationRecipeItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Manager;
using Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts
{
    public class ZombieExplorationRecipeItem : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [Space]
        public Image Icon;

        [Space]
        public CustomText Count;

        [Space]
        public Button ButtonLeft;
        public Button ButtonRight;

        private GameManager _manager;
        private LabelNotifyController _notificationSuccess;

        // PORTED_RVA: 0x4f23a9c
        // PORTED_RVA: 0x4f2411c
        public event Action Changed;

        // PORTED_RVA: 0x4f24254
        // PORTED_RVA: 0x4f2425c
        public int Amount { get; private set; }

        // PORTED_RVA: 0x4f24264
        // PORTED_RVA: 0x4f2426c
        public ZombieExplorationRecipeDescription Description { get; private set; }

        // PORTED_RVA: 0x4f238e8
        public void Init(GameManager manager, ZombieExplorationRecipeDescription description, LabelNotifyController notificationSuccess)
        {
            _manager = manager;
            Description = description;
            _notificationSuccess = notificationSuccess;
            Icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[Description.Id].Sprite);
            ButtonLeft.onClick.AddListener(OnButtonLeftClick);
            ButtonRight.onClick.AddListener(OnButtonRightClick);
            UpdateText();
        }

        // PORTED_RVA: 0x4f24274
        private void UpdateText()
        {
            Count.text = string.Format("{0}/{1}", Amount, Description.Max);
        }

        // PORTED_RVA: 0x4f2432c
        public void OnPointerDown(PointerEventData eventData)
        {
            if (_manager != null)
            {
                _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(Description.Id, CachedTransform.position, Vector3.up * 82f);
            }
        }

        // PORTED_RVA: 0x4f24470
        public void OnPointerUp(PointerEventData eventData)
        {
            if (_manager != null)
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x4f24504
        private void OnButtonLeftClick()
        {
            PlayClickSound();
            Amount = Math.Max(0, Amount - 1);
            UpdateText();
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x4f245a8
        private void OnButtonRightClick()
        {
            PlayClickSound();
            int nextAmount = Amount + 1;
            int stackAmount = _manager.Player.Character.Inventories.GetStackAmount(Description.Id);
            if (stackAmount < nextAmount)
            {
                if (nextAmount > Description.Max)
                {
                    return;
                }

                if (!Description.Shop)
                {
                    _notificationSuccess.Show(LocalizationManager.GetTermTranslation("season_10_research_no_ingredients", true));
                }
                else
                {
                    _manager.ModelView.DialogsModel.OverlayDialogs.Hide("zombie_exploration_contracts_dialog");
                    _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", new Dictionary<string, object>
                    {
                        { "pack_id", "season_10_pack_research" },
                    });
                }
            }
            else
            {
                Amount = Math.Min(nextAmount, Description.Max);
                UpdateText();
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x4f2454c
        protected void PlayClickSound()
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
        }

        // PORTED_RVA: 0x4f248b0
        public override void Dispose()
        {
            Changed = null;
            Amount = 0;
            ButtonLeft.onClick.RemoveListener(OnButtonLeftClick);
            ButtonRight.onClick.RemoveListener(OnButtonRightClick);
        }

        // PORTED_RVA: 0x4f249b0
        public ZombieExplorationRecipeItem()
        {
        }
    }
}

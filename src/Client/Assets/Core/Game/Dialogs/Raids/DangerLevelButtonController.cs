// PORTED_CLASS: Assets.Core.Game.Dialogs.Raids.DangerLevelButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs.Raids.DangerLevel;
using Assets.Core.Manager;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Resources;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Raids
{
    public class DangerLevelButtonController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [Space]
        public RectTransform LayoutTransform;
        public ContentSizeFitter ContentSize;
        [Space]
        public GameObject Root;
        public Transform ScaleTransform;
        public Button Button;
        public CustomText TimerLabel;
        private double _lastTs;
        private bool _isInited;
        private GameManager _manager;
        private ISyncPriceAction _skipAction;
        private IResource _timeResource;

        // PORTED_RVA: 0x4ec7cf4
        public void Init(GameManager manager)
        {
            if (_isInited)
            {
                return;
            }

            _manager = manager;
            if (!_manager.Player.GlobalMapMovement.IsHomeLocation && _manager.Player.GlobalMapMovement.IsInsideLocation)
            {
                Root.SetSafeActive(false);
                return;
            }

            ContentView contentView = _manager.References.ContentViews["raid_danger_level"];
            string actionId = contentView.ParamsNode.GetString("action_id", string.Empty);
            _skipAction = _manager.References.SyncActions[actionId];
            bool active = _skipAction.Check(_manager.Player);
            Root.SetSafeActive(active);
            if (!active)
            {
                return;
            }

            string timeResourceId = contentView.ParamsNode.GetString("time_resource_Id", string.Empty);
            _timeResource = _manager.Player.Resources[timeResourceId];
            Button.onClick.AddListener(OnShowDilogClick);
            _isInited = true;
        }

        // PORTED_RVA: 0x4ec809c
        public void OnPointerDown(PointerEventData eventData)
        {
            ScaleTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x4ec811c
        public void OnPointerUp(PointerEventData eventData)
        {
            ScaleTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x4ec817c
        private void OnShowDilogClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            RaidDangerLevelDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<RaidDangerLevelDialog>("raid_danger_level");
            if (!dialog.IsShow)
            {
                dialog.AddOnConfirm(OnOkClick);
                dialog.Show();
            }
        }

        // PORTED_RVA: 0x4ec82a8
        private void OnOkClick(bool result)
        {
            if (result)
            {
                CheckAndDispose();
            }
        }

        // PORTED_RVA: 0x4ec82b4
        private void CheckAndDispose()
        {
            if (!_skipAction.Check(_manager.Player))
            {
                Dispose();
            }
        }

        // PORTED_RVA: 0x4ec8394
        private void UpdateLayout()
        {
            if (ContentSize != null)
            {
                ContentSize.enabled = true;
                ContentSize.SetLayoutHorizontal();
            }

            if (LayoutTransform != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(LayoutTransform);
            }
        }

        // PORTED_RVA: 0x4ec8490
        private void Update()
        {
            if (!_isInited)
            {
                return;
            }

            long now = (long)_manager.TsNow.Now;
            if (_lastTs == now)
            {
                return;
            }

            _lastTs = now;
            int seconds = Math.Max(0, (int)(_timeResource.GetAmount() - _manager.TsNow.Now));
            TimerLabel.text = seconds <= 86400
                ? TextHelper.ParsTimeDigits(seconds)
                : TextHelper.ParsTime(seconds);

            if (_manager.ModelView.DialogsModel.OverlayDialogs.IsShow("raid_danger_level"))
            {
                _manager.ModelView.DialogsModel.OverlayDialogs.Get<RaidDangerLevelDialog>("raid_danger_level").SetTime(seconds);
            }

            if (seconds == 0)
            {
                CheckAndDispose();
            }
        }

        // PORTED_RVA: 0x4ec87a4
        public override void Dispose()
        {
            if (!_isInited)
            {
                return;
            }

            _isInited = false;
            Button.onClick.RemoveListener(OnShowDilogClick);
            Root.SetSafeActive(false);
            UpdateLayout();

            if (_manager != null &&
                _manager.ModelView.DialogsModel.OverlayDialogs != null &&
                _manager.ModelView.DialogsModel.OverlayDialogs.IsShow("raid_danger_level"))
            {
                _manager.ModelView.DialogsModel.OverlayDialogs.Get<RaidDangerLevelDialog>("raid_danger_level").Hide();
            }
        }

        // PORTED_RVA: 0x4ec8948
        public DangerLevelButtonController()
        {
        }
    }
}

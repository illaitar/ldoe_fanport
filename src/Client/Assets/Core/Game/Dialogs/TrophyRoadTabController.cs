// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadTabController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using Common.ReactCore;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadTabController : IController, IDeferredCallHandler
    {
        private const string NewLabelTerm = "ui_new_only_label";

        private readonly GameManager _manager;
        private readonly ITrophyRoadModel _model;
        private readonly Selection<ITrophyRoadSection> _sectionSelection;
        private readonly ITrophyRoadSection _section;
        private readonly TrophyRoadTabContainer _view;
        private readonly VisualElement _notificationsRoot;
        private readonly Stack<TrophyRoadTabContainer> _viewStock;
        private readonly Action _playClickSound;
        private readonly TrophyRoadPartsRewardsController _partsRewards;
        private Rect _appliedAnchorRect;
        private bool _isActive;
        private bool _isNotificationsDirty;

        // PORTED_RVA: 0x4da49e4
        public TrophyRoadTabController(GameManager manager, Selection<ITrophyRoadSection> sectionSelection, ITrophyRoadSection section, TrophyRoadTabContainer view, VisualElement notificationsRoot, Stack<TrophyRoadTabContainer> viewStock, Action playClickSound)
        {
            _appliedAnchorRect = new Rect(float.NaN, float.NaN, float.NaN, float.NaN);
            _manager = manager;
            _model = manager.Player.TrophyRoad;
            _sectionSelection = sectionSelection;
            _section = section;
            _view = view;
            _notificationsRoot = notificationsRoot;
            _viewStock = viewStock;
            _playClickSound = playClickSound;
            _partsRewards = new TrophyRoadPartsRewardsController(_section.Chapters.Values, InvalidateNotifications);
        }

        // PORTED_RVA: 0x4da4ce0
        public void Activate()
        {
            if (_view == null)
            {
                return;
            }

            _isActive = true;
            _view.NotificationsCall.Handler = this;
            SetIcon();
            MoveNotificationToLayer();
            _view.clicked += OnClicked;
            _view.RegisterCallback<GeometryChangedEvent>(OnTabGeometryChanged);
            _section.StateChanged += InvalidateNotifications;
            _sectionSelection.Selected += OnSectionSelected;
            _model.Awarded += InvalidateNotifications;
            _model.PremiumStateChanged += InvalidateNotifications;
            _model.ChapterCompleted += InvalidateNotifications;
            _model.SyncRewardsChanged += InvalidateNotifications;
            _partsRewards.Activate();
            _section.IsNew.Changed += OnIsNewChanged;
            Localize();
            RefreshSelection();
            RefreshNotifications();
        }

        // PORTED_RVA: 0x4da5aec
        public void Deactivate()
        {
            if (_view == null)
            {
                return;
            }

            _isActive = false;
            _view.clicked -= OnClicked;
            _view.UnregisterCallback<GeometryChangedEvent>(OnTabGeometryChanged);
            _section.StateChanged -= InvalidateNotifications;
            _sectionSelection.Selected -= OnSectionSelected;
            _model.Awarded -= InvalidateNotifications;
            _model.PremiumStateChanged -= InvalidateNotifications;
            _model.ChapterCompleted -= InvalidateNotifications;
            _model.SyncRewardsChanged -= InvalidateNotifications;
            _partsRewards.Deactivate();
            _section.IsNew.Changed -= OnIsNewChanged;
            _view.NotificationAnchor?.RemoveFromHierarchy();
            _view.RemoveFromHierarchy();
            _viewStock.Push(_view);
            _isNotificationsDirty = false;
            _view.NotificationsCall.Cancel();
            _view.NotificationsCall.Handler = null;
        }

        // PORTED_RVA: 0x4da6134
        public void OnDeferredCall(DeferredCall call)
        {
            RefreshNotificationsDeferred();
        }

        // PORTED_RVA: 0x4da615c
        private void InvalidateNotifications()
        {
            if (!_isActive || _isNotificationsDirty)
            {
                return;
            }

            _isNotificationsDirty = true;
            _view.NotificationsCall.Request();
        }

        // PORTED_RVA: 0x4da6148
        private void RefreshNotificationsDeferred()
        {
            _isNotificationsDirty = false;
            if (_isActive)
            {
                RefreshNotifications();
            }
        }

        // PORTED_RVA: 0x4da61a0
        private void OnClicked()
        {
            if (_sectionSelection.Item == _section)
            {
                return;
            }

            _playClickSound?.Invoke();
            _sectionSelection.Item = _section;
        }

        // PORTED_RVA: 0x4da623c
        private void OnSectionSelected(Selection<ITrophyRoadSection> self, ITrophyRoadSection oldSection, ITrophyRoadSection newSection)
        {
            RefreshSelection();
            InvalidateNotifications();
        }

        // PORTED_RVA: 0x4da6254
        private void OnIsNewChanged(bool oldValue, bool newValue)
        {
            InvalidateNotifications();
        }

        // PORTED_RVA: 0x4da6258
        private void OnTabGeometryChanged(GeometryChangedEvent evt)
        {
            PlaceNotificationAnchor(evt.newRect);
        }

        // PORTED_RVA: 0x4da5660
        private void Localize()
        {
            if (_view == null)
            {
                return;
            }

            string label = _section.Description.Name.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            string translated = LocalizationManager.GetTranslation(label).ToUpperInvariant();
            if (_view.Text != null)
            {
                _view.Text.text = translated ?? string.Empty;
            }
        }

        // PORTED_RVA: 0x4da584c
        private void RefreshSelection()
        {
            bool isSelected = _section == _sectionSelection.Item;
            UiToolkitViewUtils.SetDisplayed(_view.Mask, isSelected);
            UiToolkitViewUtils.SetDisplayed(_view.Line, isSelected);
            _view.EnableInClassList("tr-tab--selected", isSelected);
        }

        // PORTED_RVA: 0x4da58fc
        private void RefreshNotifications()
        {
            bool hasGift = _model.HasUnclaimedUnlockedRewards(_manager, _section);
            bool isNew = !hasGift && _section.IsNew.Value;
            UiToolkitViewUtils.SetDisplayed(_view.NotificationGift, hasGift);
            if (_view.NotificationNew != null)
            {
                _view.NotificationNew.style.display = isNew ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        // PORTED_RVA: 0x4da52dc
        private void SetIcon()
        {
            if (_view.Icon == null)
            {
                return;
            }

            _view.Icon.style.backgroundImage = StyleKeyword.Null;
            if (string.IsNullOrEmpty(_section.Description.Icon))
            {
                return;
            }

            Sprite sprite = _manager.LoadManager.GetSprite(_section.Description.Icon);
            if (sprite != null)
            {
                _view.Icon.style.backgroundImage = Background.FromSprite(sprite);
            }
        }

        // PORTED_RVA: 0x4da5610
        private void MoveNotificationToLayer()
        {
            if (_notificationsRoot == null || _view.NotificationAnchor == null)
            {
                return;
            }

            _notificationsRoot.Add(_view.NotificationAnchor);
            PlaceNotificationAnchor(_view.layout);
        }

        // PORTED_RVA: 0x4da6270
        private void PlaceNotificationAnchor(Rect layout)
        {
            if (_view.NotificationAnchor == null
                || !float.IsFinite(layout.x)
                || !float.IsFinite(layout.y)
                || !float.IsFinite(layout.width)
                || !float.IsFinite(layout.height)
                || _appliedAnchorRect == layout)
            {
                return;
            }

            _appliedAnchorRect = layout;
            _view.NotificationAnchor.style.left = layout.x;
            _view.NotificationAnchor.style.top = layout.y;
            _view.NotificationAnchor.style.width = layout.width;
            _view.NotificationAnchor.style.height = layout.height;
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.PaintSelectionItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.UI.InfinityScrollView.Script;
using Assets.Core.Manager;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Transport.View;
using Extensions;
using I2.Loc;
using OneP.InfinityScrollView;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class PaintSelectionItemController : InfinityBaseItem, IPointerClickHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler
    {
        public PaintSelectionItemContainer Container;
        private TransportModel _transportModel;
        private TransportView _transportView;
        private string _paintId;
        private Selection<string> _selection;
        private BoolFlag _boolFlag;
        private IRequirement _requirement;
        private IList<string> _paintIds = new List<string>();

        // PORTED_RVA: 0x5272958
        public override void Init(IInfinityScrollView infinity, GameManager manager, ICollection paintIds)
        {
            InfinityScrollView = infinity;
            Manager = manager;
            _paintIds = (IList<string>)paintIds;
        }

        // PORTED_RVA: 0x5271ebc
        public void Init(TransportModel model, string paintId, Selection<string> selection, TransportView transportView)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _selection = selection;
            _paintId = paintId;
            _transportModel = model;
            _transportView = transportView;
            SetupPaintId(paintId);
            Container.Root.SetSafeActive(true);
            AttachModelEvent();
        }

        // PORTED_RVA: 0x5272cf0
        private void AttachModelEvent()
        {
            _selection.Selected += OnTransportSelected;
            _transportModel.OnPaintChanged += OnSelectionChanged;
            if (_boolFlag != null)
            {
                _boolFlag.Changed += OnUnlockChanged;
            }
        }

        // PORTED_RVA: 0x5272e5c
        private void DetachModelEvent()
        {
            _selection.Selected -= OnTransportSelected;
            _transportModel.OnPaintChanged -= OnSelectionChanged;
            if (_boolFlag != null)
            {
                _boolFlag.Changed -= OnUnlockChanged;
                _boolFlag = null;
            }
        }

        // PORTED_RVA: 0x5272fdc
        public override void Reload(int index)
        {
            base.Reload(index);
            string paintId = _paintIds[index];
            if (string.IsNullOrEmpty(paintId) || !InitedController)
            {
                return;
            }

            DetachModelEvent();
            SetupPaintId(paintId);
            AttachModelEvent();
        }

        // PORTED_RVA: 0x5272a3c
        private void SetupPaintId(string paintId)
        {
            _paintId = paintId;
            PaintPatternView paintPatternView = _transportView.PaintPatternViews[_paintId];
            Container.Icon.sprite = Manager.LoadManager.GetSprite(paintPatternView.Icon);
            Container.Icon.SetNativeSize();
            Container.Name.text = LocalizationManager.GetTermTranslation(paintPatternView.ShortName, true, 0, true, false, null, null, true);
            Container.RareState.State = paintPatternView.RareNumber;
            Container.RareObject.SetSafeActive(paintPatternView.RareNumber > 0);
            PaintPatternDescription description = _transportModel.TransportDescription.PaintPatterns[_paintId];
            if (!string.IsNullOrEmpty(description.RequirementFlag))
            {
                _boolFlag = Manager.Player.BoolFlags[description.RequirementFlag];
            }

            _requirement = description.UnlockRequirement;
            if (_transportModel.PaintPattern == paintId)
            {
                _selection.Item = _paintId;
            }

            UpdateLocked();
            UpdateSelectedIcon();
            UpdateSelection();
            UpdateMenuFreeStatus();
        }

        // PORTED_RVA: 0x5273328
        private void OnTransportSelected(Selection<string> self, string olditem, string newitem)
        {
            UpdateSelection();
        }

        // PORTED_RVA: 0x527332c
        private void OnUnlockChanged()
        {
            UpdateLocked();
            UpdateMenuFreeStatus();
        }

        // PORTED_RVA: 0x5273344
        private void OnSelectionChanged(TransportModel model, string oldPaint, string newPaint)
        {
            UpdateSelectedIcon();
        }

        // PORTED_RVA: 0x52731b8
        private void UpdateSelection()
        {
            Container.SelectionObject.SetActive(_selection.Item == _paintId);
        }

        // PORTED_RVA: 0x5273170
        private void UpdateSelectedIcon()
        {
            Container.SelectedIconObject.SetActive(_transportModel.PaintPattern == _paintId);
        }

        // PORTED_RVA: 0x52730d4
        private void UpdateLocked()
        {
            Container.Locked.SetSafeActive(IsLocked());
            Container.CanvasGroup.alpha = IsLocked() ? Container.LockedAlpha : 1f;
            Container.CanvasGroup.blocksRaycasts = !IsLocked();
        }

        // PORTED_RVA: 0x5273428
        public void OnPointerClick(PointerEventData eventData)
        {
            if (_selection.Item != _paintId)
            {
                _selection.Item = _paintId;
            }

            UpdateSelection();
            RemoveMenuFreeStatus();
        }

        // PORTED_RVA: 0x52735d0
        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsLocked())
            {
                Container.InactivePressedObject.SetActive(true);
            }
        }

        // PORTED_RVA: 0x5273608
        public void OnPointerUp(PointerEventData eventData)
        {
            if (IsLocked())
            {
                Container.InactivePressedObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x5273228
        private void UpdateMenuFreeStatus()
        {
            string key = _transportModel.TransportDescription.PaintPatterns[_paintId].PlayerPrefsFreeKey;
            bool isFree = !IsLocked() && !string.IsNullOrEmpty(key) && LdoePlayerPrefs.HasKey(key) && LdoePlayerPrefs.GetInt(key, 0) == 2;
            Container.FreeStatus.SetActive(isFree);
        }

        // PORTED_RVA: 0x52734b4
        private void RemoveMenuFreeStatus()
        {
            string key = _transportModel.TransportDescription.PaintPatterns[_paintId].PlayerPrefsFreeKey;
            if (!IsLocked() && !string.IsNullOrEmpty(key) && LdoePlayerPrefs.HasKey(key) && LdoePlayerPrefs.GetInt(key, 0) == 2)
            {
                LdoePlayerPrefs.SetInt(key, 1);
            }

            Container.FreeStatus.SetActive(false);
        }

        // PORTED_RVA: 0x5273348
        private bool IsLocked()
        {
            if (_boolFlag != null && !_boolFlag.IsActive)
            {
                return true;
            }

            return !_requirement.Check(Manager.Player);
        }

        // PORTED_RVA: 0x5273640
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            DetachModelEvent();
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5273688
        public PaintSelectionItemController()
        {
        }
    }
}

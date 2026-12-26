// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.TransportPaintsDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Transport.View;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class TransportPaintsDialogController : DialogController, ICancelHandler, IEventSystemHandler
    {
        public TransportPaintsDialogContainer Container;
        private Dictionary<string, PaintPatternDescription> _descriptionPaintPatterns;
        private TransportModel _currentSelectedTransport;
        private string _paintId;
        private TransportView _transportView;
        private TransportPaintsDialogDescription _viewDescription;
        private SunLightSystem _sunLightController;
        private float _savedSunLightIntensity;
        private bool _savedUseDeviceTime;
        private float _savedCustomTime;

        // PORTED_RVA: 0x52774ac
        public override string DialogId => "transport_paints";

        // PORTED_RVA: 0x52774ec
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x52774f0
        protected override void OnShow()
        {
            _viewDescription = new TransportPaintsDialogDescription("", DialogDescription.Params);
            string transportId = GetParam("transport_id", "motorcycle");
            _currentSelectedTransport = Player.Transport.Get<TransportModel>(transportId);
            _descriptionPaintPatterns = _currentSelectedTransport.TransportDescription.PaintPatterns;
            Container.PreviewController.Init(Manager, _currentSelectedTransport);
            AttachButtonEvent();
            _transportView = Manager.References.TransportViews[_currentSelectedTransport.TransportDescription.Id];
            PaintPatternView currentPatternView = _transportView.PaintPatternViews[_currentSelectedTransport.PaintPattern];
            if (currentPatternView.IsScaleInPaintDialog)
            {
                Container.PreviewController.SetPreviewScale(_currentSelectedTransport.PaintPattern);
            }

            Container.PaintSelectionController.Init(Manager, _currentSelectedTransport, _transportView);
            StartCoroutine(Container.PaintSelectionController.UpdateByScrollPosition());
            AttachModelEvent();
            _paintId = _descriptionPaintPatterns.Count == 1
                ? _currentSelectedTransport.PaintPattern
                : Container.PaintSelectionController.CurrentSelectedPaint.Item;
            UpdateBottomButton();
            UpdateDescription();
            Container.Root.SetSafeActive(true);
            SetupLighting();
        }

        // PORTED_RVA: 0x5277978
        private void AttachModelEvent()
        {
            Container.PaintSelectionController.CurrentSelectedPaint.Selected += OnPaintSelected;
        }

        // PORTED_RVA: 0x5277c74
        private void DetachModelEvent()
        {
            Container.PaintSelectionController.CurrentSelectedPaint.Selected -= OnPaintSelected;
        }

        // PORTED_RVA: 0x527781c
        private void AttachButtonEvent()
        {
            Container.CloseButton.onClick.AddListener(OnCloseClick);
            Container.PaintingBottomPanelController.Container.PaintButton.onClick.AddListener(OnPaintClick);
            Container.PaintingBottomPanelController.Container.ChooseButton.onClick.AddListener(OnPaintClick);
        }

        // PORTED_RVA: 0x5277d20
        private void DetachButtonEvent()
        {
            Container.CloseButton.onClick.RemoveListener(OnCloseClick);
            Container.PaintingBottomPanelController.Container.PaintButton.onClick.RemoveListener(OnPaintClick);
            Container.PaintingBottomPanelController.Container.ChooseButton.onClick.RemoveListener(OnPaintClick);
        }

        // PORTED_RVA: 0x5277e7c
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x5277e94
        private void OnPaintSelected(Selection<string> self, string oldPaintId, string newPaintId)
        {
            _paintId = newPaintId;
            UpdateBottomButton();
            UpdateDescription();
            UpdatePreview();
        }

        // PORTED_RVA: 0x5277ec4
        private void UpdatePreview()
        {
            bool isLocked = Container.PaintSelectionController.CurrentSelectedPaint.Item != null && PaintIsLocked(_paintId);
            Container.PreviewController.SetPaint(_paintId, isLocked);
            PaintPatternView paintPatternView = _transportView.PaintPatternViews[_paintId];
            if (paintPatternView.IsScaleInPaintDialog)
            {
                Container.PreviewController.SetPreviewScale(_paintId);
            }
            else
            {
                Container.PreviewController.SetPreviewScale(1f);
            }
        }

        // PORTED_RVA: 0x5277ad8
        private void UpdateDescription()
        {
            Container.DescriptionController.Init(_transportView.PaintPatternViews[_paintId], Manager, _viewDescription);
        }

        // PORTED_RVA: 0x5277a24
        private void UpdateBottomButton()
        {
            Container.PaintingBottomPanelController.Dispose();
            if (Container.PaintSelectionController.CurrentSelectedPaint.Item != null && !PaintIsLocked(_paintId))
            {
                Container.PaintingBottomPanelController.Init(_currentSelectedTransport, Player, _paintId, _viewDescription.InventoriesGetterId);
            }
        }

        // PORTED_RVA: 0x5277fbc
        private bool PaintIsLocked(string paintId)
        {
            PaintPatternDescription description = _currentSelectedTransport.TransportDescription.PaintPatterns[paintId];
            if (!string.IsNullOrEmpty(description.RequirementFlag) && !Manager.Player.BoolFlags[description.RequirementFlag].IsActive)
            {
                return true;
            }

            return !description.UnlockRequirement.Check(Manager.Player);
        }

        // PORTED_RVA: 0x5278128
        private void OnPaintClick()
        {
            _currentSelectedTransport.ChangePaintPattern(Player, _paintId);
            Manager.SoundManager.PlaySound("sounds/other/paint_spray");
            UpdateBottomButton();
        }

        // PORTED_RVA: 0x52781a4
        protected override void OnNativeReturn()
        {
            Manager.ModelView.DialogsModel.Dialogs.HideDialog();
        }

        // PORTED_RVA: 0x52781a8
        private void OnCloseClick()
        {
            Manager.ModelView.DialogsModel.Dialogs.HideDialog();
        }

        // PORTED_RVA: 0x52781dc
        public void OnCancel(BaseEventData eventData)
        {
            Manager.ModelView.DialogsModel.Dialogs.HideDialog();
        }

        // PORTED_RVA: 0x5277b58
        private void SetupLighting()
        {
            _sunLightController = ((BattleController)Manager.GameSceneManager.CurrentScene.SceneController).SunLightController;
            _savedSunLightIntensity = _sunLightController.SunLight.intensity;
            _savedUseDeviceTime = Manager.DayNightTimeManager.UseDeviceTime;
            _savedCustomTime = Manager.DayNightTimeManager.CustomTime;
            Manager.DayNightTimeManager.SetDeviceTime(false, 12f);
            _sunLightController.SunLight.intensity = 1f;
            _sunLightController.UpdateSunLightRendering();
        }

        // PORTED_RVA: 0x52781e0
        private void ResetLighting()
        {
            if (_sunLightController == null)
            {
                return;
            }

            _sunLightController.SunLight.intensity = _savedSunLightIntensity;
            _sunLightController.UpdateSunLightRendering();
            Manager.DayNightTimeManager.SetDeviceTime(_savedUseDeviceTime, _savedCustomTime);
            _sunLightController = null;
        }

        // PORTED_RVA: 0x52782b4
        protected override void OnHide()
        {
            ResetLighting();
            Container.PaintSelectionController.Dispose();
            Container.PreviewController.Dispose();
            DetachButtonEvent();
            DetachModelEvent();
            Container.PaintingBottomPanelController.Dispose();
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5278344
        protected override void OnDispose()
        {
            if (IsShow)
            {
                OnHide();
                return;
            }

            Container.PaintSelectionController.Dispose();
            Container.PreviewController.Dispose();
            DetachButtonEvent();
            DetachModelEvent();
            Container.PaintingBottomPanelController.Dispose();
        }

        // PORTED_RVA: 0x52783d4
        public TransportPaintsDialogController()
        {
        }
    }
}

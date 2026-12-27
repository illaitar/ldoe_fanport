// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionUpgradeModeController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Common.ReactCore;
using UIToolkit.Library.Tweens;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionUpgradeModeController : IController
    {
        private const float SingleScale = 1.2f;
        // PORTED_RVA: 0x5314148
        private static readonly Vector3 SingleOffset = new Vector3(-25f, -18f, 0f);
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;
        private bool? _isShown;

        // PORTED_RVA: 0x5305330
        public CompanionUpgradeModeController(CompanionDialogModel model, CompanionDialogContainer view)
        {
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x53136c8
        public void Activate()
        {
            ScaleTween scaleTween = _view.UpgradeZoom.GetTween<ScaleTween>("zoom-scale");
            scaleTween.To = _model.IsSingle ? new Vector3(SingleScale, SingleScale, 1f) : Vector3.one;
            TranslateTween translateTween = _view.UpgradeZoom.GetTween<TranslateTween>("zoom-translate");
            translateTween.To = _model.IsSingle ? SingleOffset : Vector3.zero;
            _model.UpgradeChanged.OnCall += Draw;
            Draw();
            _view.UpgradeZoom.Complete += OnZoomComplete;
            _view.UpgradeMainOut.Complete += OnMainOutComplete;
            _view.UpgradePanelIn.Complete += OnPanelInComplete;
        }

        // PORTED_RVA: 0x5313b60
        public void Deactivate()
        {
            _model.UpgradeChanged.OnCall -= Draw;
            _view.UpgradeZoom.Complete -= OnZoomComplete;
            _view.UpgradeMainOut.Complete -= OnMainOutComplete;
            _view.UpgradePanelIn.Complete -= OnPanelInComplete;
            _view.UpgradeZoom.StopAndReset();
            _view.UpgradeMainOut.StopAndReset();
            _view.UpgradePanelIn.StopAndReset();
            SetPanelShown(false);
            SetMainHidden(false);
            SetZoomed(false);
            _isShown = null;
        }

        // PORTED_RVA: 0x53139d8
        private void Draw()
        {
            bool isShown = _model.IsUpgrading;
            if (_isShown.HasValue && _isShown.Value == isShown)
            {
                return;
            }

            bool wasUnset = !_isShown.HasValue;
            _isShown = isShown;
            if (wasUnset)
            {
                SetState(isShown);
                return;
            }

            if (isShown)
            {
                SetZoomed(true);
                _view.UpgradeZoom.Play();
                if (IsPanelShown())
                {
                    _view.UpgradePanelIn.Play();
                }
                else
                {
                    _view.UpgradeMainOut.Play();
                }
            }
            else
            {
                _view.UpgradeZoom.PlayInvert();
                if (IsPanelShown())
                {
                    _view.UpgradePanelIn.PlayInvert();
                }
                else
                {
                    _view.UpgradeMainOut.PlayInvert();
                }
            }
        }

        // PORTED_RVA: 0x5313fac
        private void OnZoomComplete()
        {
            if (_isShown == false)
            {
                SetZoomed(false);
            }
        }

        // PORTED_RVA: 0x5314018
        private void OnMainOutComplete()
        {
            if (_isShown == true)
            {
                SetMainHidden(true);
                SetPanelShown(true);
                _view.UpgradePanelIn.Play();
            }
        }

        // PORTED_RVA: 0x53140b0
        private void OnPanelInComplete()
        {
            if (_isShown == false)
            {
                SetPanelShown(false);
                SetMainHidden(false);
                _view.UpgradeMainOut.PlayInvert();
            }
        }

        // PORTED_RVA: 0x5313e6c
        private void SetState(bool isShown)
        {
            if (isShown)
            {
                _view.UpgradeZoom.Play(true);
                _view.UpgradeMainOut.Play(true);
                _view.UpgradePanelIn.Play(true);
            }
            else
            {
                _view.UpgradeZoom.PlayInvert(true);
                _view.UpgradeMainOut.PlayInvert(true);
                _view.UpgradePanelIn.PlayInvert(true);
            }

            SetMainHidden(isShown);
            SetPanelShown(isShown);
            SetZoomed(isShown);
        }

        // PORTED_RVA: 0x5313f58
        private bool IsPanelShown()
        {
            return _view.ClassListContains("merc-dialog--upgrade");
        }

        // PORTED_RVA: 0x5313d58
        private void SetPanelShown(bool isShown)
        {
            _view.EnableInClassList("merc-dialog--upgrade", isShown);
        }

        // PORTED_RVA: 0x5313db4
        private void SetMainHidden(bool isHidden)
        {
            _view.EnableInClassList("merc-dialog--normal-hidden", isHidden);
        }

        // PORTED_RVA: 0x5313e10
        private void SetZoomed(bool isZoomed)
        {
            _view.EnableInClassList("merc-dialog--zoomed", isZoomed);
        }
    }
}

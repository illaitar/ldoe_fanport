// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog.UnpackBunkerRewardsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Linq;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog
{
    public class UnpackBunkerRewardsDialog : ModalDialogController
    {
        [SerializeField]
        private UnpackBunkerRewardsContainer _container;

        private BunkersDescription _description;
        private UnpackBunkersRewardsModelView _modelView;

        // PORTED_RVA: 0x52f7980
        // PORTED_RVA: 0x52f7ed8
        public event Action DialogStartedHide;

        // PORTED_RVA: 0x52f7f74
        protected override void OnShow()
        {
            _description = GetParam<BunkersDescription>("description");
            _modelView = new UnpackBunkersRewardsModelView();
            _container.ProgressBar.Init(_manager, _description, _modelView);
            _container.RewardsLine.Init(_manager, _description, _modelView);
            _container.Buttons.Init(_manager, _description, _modelView);
            _container.Title.text = LocalizationManager.GetTermTranslation(_description.UnpackDialogTitle, true);
            Attach();
        }

        // PORTED_RVA: 0x52f845c
        protected override void OnHide()
        {
            Detach();
            DialogStartedHide?.Invoke();
            DialogStartedHide = null;
        }

        // PORTED_RVA: 0x52f8520
        protected override void OnHidden()
        {
            base.OnHidden();
            _container.Notify.Dispose();
            _container.ProgressBar.Dispose();
            _container.RewardsLine.Dispose();
            _container.Buttons.Dispose();
        }

        // PORTED_RVA: 0x52f85a8
        private void OnRewardsHide()
        {
            _container.Notify.Show(LocalizationManager.GetTermTranslation(_description.NotifyTerm, true));
            if (_description.RewardsAmounts.Any(amount => amount.Generate(_manager.Player, _manager.EntityContext.Arguments) > 0.0))
            {
                return;
            }
            StartCoroutine(GradualHide());
        }

        // PORTED_RVA: 0x52f8700
        private IEnumerator GradualHide()
        {
            yield return new WaitForSeconds(_container.TimeOfHideAfterUnpack);
            Hide();
        }

        // PORTED_RVA: 0x52f8794
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x52f83d0
        private void Attach()
        {
            _modelView.RewardsHide += OnRewardsHide;
        }

        // PORTED_RVA: 0x52f8494
        private void Detach()
        {
            _modelView.RewardsHide -= OnRewardsHide;
        }

        // PORTED_RVA: 0x52f88dc
        protected override void OnDispose()
        {
            base.OnDispose();
            Detach();
            DialogStartedHide = null;
            StopAllCoroutines();
            _container.Notify.Dispose();
            _container.ProgressBar.Dispose();
            _container.RewardsLine.Dispose();
            _container.Buttons.Dispose();
        }

        // PORTED_RVA: 0x52f8988
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x52f8a1c
        public UnpackBunkerRewardsDialog()
        {
        }
    }
}

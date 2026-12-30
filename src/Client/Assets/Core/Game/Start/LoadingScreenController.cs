// PORTED_CLASS: Assets.Core.Game.Start.LoadingScreenController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using UnityEngine;

namespace Assets.Core.Game.Start
{
    public class LoadingScreenController : ScreenLoaderBase
    {
        private const float Speed = 2f;
        private float _alpha = 1f;

        // PORTED_RVA: 0x4810934
        protected override bool IsShowAnimationDone => _alpha >= 1f;

        private float Alpha
        {
            // PORTED_RVA: 0x4810c00
            get => _alpha;
            // PORTED_RVA: 0x4810b28
            set
            {
                _alpha = value;
                View.style.opacity = value;
            }
        }

        // PORTED_RVA: 0x48103d0
        protected override void OnShow()
        {
            StopAllCoroutines();
            base.OnShow();
            LoadingScreenRoot.SetActive(View, true);
            StartCoroutine(ShowAnimation());
            Manager.ModalDialogsManager.SystemNotificationDialog.Interrupt();
        }

        // PORTED_RVA: 0x4810950
        private IEnumerator ShowAnimation()
        {
            float alpha = _alpha;
            while (alpha < 1f)
            {
                alpha = Mathf.MoveTowards(alpha, 1f, Time.deltaTime * Speed);
                Alpha = alpha;
                yield return Application.isBatchMode ? null : new WaitForEndOfFrame();
            }
        }

        // PORTED_RVA: 0x48109e4
        public override void Hide()
        {
            StopAllCoroutines();
            ApplyProgress(1f);
            _isShown = false;
            StartCoroutine(HideAnimation());
            Manager.ModalDialogsManager.SystemNotificationDialog.Continue();
        }

        // PORTED_RVA: 0x4810ab4
        public override void SetProgress(float progress)
        {
            float value = _isShown ? progress * 0.5f + 0.5f : progress * 0.5f;
            if (Progress < value)
            {
                Progress = value;
            }
        }

        // PORTED_RVA: 0x48106f4
        protected override void OnUpdate()
        {
            if (Progress < 0.9f)
            {
                Progress += Time.deltaTime * 0.125f;
            }
        }

        // PORTED_RVA: 0x4810a48
        private IEnumerator HideAnimation()
        {
            float alpha = _alpha;
            while (alpha > 0f)
            {
                alpha = Mathf.MoveTowards(alpha, 0f, Time.deltaTime * Speed);
                Alpha = alpha;
                yield return Application.isBatchMode ? null : new WaitForEndOfFrame();
            }

            LoadingScreenRoot.SetActive(View, false);
            _loadingScreenController.ForceHide();
            OnHidden();
        }

        // PORTED_RVA: 0x4810b08
        public void HideImmediately()
        {
            Alpha = 0f;
            LoadingScreenRoot.SetActive(View, false);
        }

        // PORTED_RVA: 0x4810948
        private void SetRootActive(bool active)
        {
            LoadingScreenRoot.SetActive(View, active);
        }

        // PORTED_RVA: 0x4810834
        protected virtual void OnHidden()
        {
            Manager.UnloadSplashScreen();
        }

        // PORTED_RVA: 0x4810924
        public LoadingScreenController()
        {
        }
    }
}

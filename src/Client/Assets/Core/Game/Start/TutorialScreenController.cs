// PORTED_CLASS: Assets.Core.Game.Start.TutorialScreenController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Start
{
    public class TutorialScreenController : ScreenLoaderBase
    {
        public GameObject Root;
        public CanvasGroup CanvasGroup;
        public Button ContinueButton;
        public GameObject ContinueButtonGo;
        private const float Speed = 2f;
        private bool _isClick;

        // PORTED_RVA: 0x48198c4
        public override void Init(GameManager manager)
        {
            base.Init(manager);
        }

        // PORTED_RVA: 0x48198c8
        private void OnClick()
        {
            if (_isClick)
            {
                return;
            }

            _isClick = true;
            StartCoroutine(HideAnimation());
        }

        // PORTED_RVA: 0x4819968
        protected override void OnShow()
        {
            StopAllCoroutines();
            _isClick = false;
            Root.SetActive(true);
            StartCoroutine(ShowAnimation());
        }

        // PORTED_RVA: 0x48199b0
        private IEnumerator ShowAnimation()
        {
            float alpha = CanvasGroup.alpha;
            while (alpha < 1f)
            {
                alpha = Mathf.MoveTowards(alpha, 1f, Time.deltaTime * Speed);
                CanvasGroup.alpha = alpha;
                yield return new WaitForEndOfFrame();
            }
        }

        // PORTED_RVA: 0x4819a44
        public override void Hide()
        {
            StopAllCoroutines();
            base.Hide();
            ContinueButtonGo.SetActive(true);
        }

        // PORTED_RVA: 0x48198fc
        private IEnumerator HideAnimation()
        {
            float alpha = CanvasGroup.alpha;
            while (alpha > 0f)
            {
                alpha = Mathf.MoveTowards(alpha, 0f, Time.deltaTime * Speed);
                CanvasGroup.alpha = alpha;
                yield return new WaitForEndOfFrame();
            }

            Root.SetActive(false);
        }

        // PORTED_RVA: 0x4819aa0
        public override void Dispose()
        {
            base.Dispose();
        }

        // PORTED_RVA: 0x4819aa4
        public TutorialScreenController()
        {
        }
    }
}

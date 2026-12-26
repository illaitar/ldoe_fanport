// PORTED_CLASS: Assets.Core.Game.Start.UploadingScreenController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Start
{
    public class UploadingScreenController : ScreenLoaderBase
    {
        public GameObject Root;
        public CanvasGroup CanvasGroup;
        public Slider Slider;
        private const float Speed = 2f;

        // PORTED_RVA: 0x4819d8c
        protected override void OnShow()
        {
            base.OnShow();
            Root.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(ShowAnimation());
            Manager.ModalDialogsManager.SystemNotificationDialog.Interrupt();
            Slider.minValue = 0f;
            Slider.maxValue = 1f;
            Slider.value = 0f;
        }

        // PORTED_RVA: 0x4819e3c
        private IEnumerator ShowAnimation()
        {
            float alpha = CanvasGroup.alpha;
            while (alpha < 1f)
            {
                alpha = Mathf.MoveTowards(alpha, 1f, Time.deltaTime * Speed);
                CanvasGroup.alpha = alpha;
                yield return new WaitForEndOfFrame();
            }

            float target = Random.Range(0.6f, 0.9f);
            float sliderValue = 0f;
            while (sliderValue < 1f)
            {
                sliderValue = Mathf.MoveTowards(sliderValue, target, Time.deltaTime * 0.3f);
                Slider.value = sliderValue;
                yield return new WaitForEndOfFrame();
            }
        }

        // PORTED_RVA: 0x4819ed0
        public override void Hide()
        {
            base.Hide();
            StopAllCoroutines();
            StartCoroutine(HideAnimation());
            Manager.ModalDialogsManager.SystemNotificationDialog.Continue();
        }

        // PORTED_RVA: 0x4819f28
        private IEnumerator HideAnimation()
        {
            float sliderValue = Slider.value;
            while (sliderValue < 1f)
            {
                sliderValue = Mathf.MoveTowards(sliderValue, 1f, Time.deltaTime * Speed * 10f);
                Slider.value = sliderValue;
                yield return new WaitForEndOfFrame();
            }

            yield return new WaitForEndOfFrame();
            float alpha = CanvasGroup.alpha;
            while (alpha > 0f)
            {
                alpha = Mathf.MoveTowards(alpha, 0f, Time.deltaTime * Speed);
                CanvasGroup.alpha = alpha;
                yield return new WaitForEndOfFrame();
            }

            Root.SetActive(false);
        }

        // PORTED_RVA: 0x4819fbc
        public UploadingScreenController()
        {
        }
    }
}

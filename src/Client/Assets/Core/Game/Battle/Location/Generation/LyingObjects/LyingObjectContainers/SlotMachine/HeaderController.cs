// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.HeaderController
using System.Collections;
using Assets.Core.Any.Tween;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine
{
    public class HeaderController : ControllerBase
    {
        [Space]
        public RectTransform RectTransform;

        [Space]
        public TextMeshProUGUI Header;

        [Space]
        public GameObject TextLineGo;
        public LineAnimation TextLineAnimation;

        // PORTED_RVA: 0x4af418c
        public void PlayStart()
        {
            ResetAnimation();
        }

        // PORTED_RVA: 0x4af5e5c
        public void PlayWin(int amount)
        {
            Header.enabled = true;
            Header.text = string.Format("+{0}", amount);
            EnableTextLine(false);
            StopAllCoroutines();
            StartCoroutine(AnimateWin(false));
        }

        // PORTED_RVA: 0x4af4a10
        public void PlayBigWin(string label)
        {
            Header.enabled = true;
            Header.text = label;
            EnableTextLine(false);
            StopAllCoroutines();
            StartCoroutine(AnimateWin(true));
        }

        // PORTED_RVA: 0x4af6050
        public void PlayBigWin(int amount)
        {
            Header.enabled = true;
            Header.text = string.Format("+{0}", amount);
            EnableTextLine(false);
            StopAllCoroutines();
            StartCoroutine(AnimateWin(true));
        }

        // PORTED_RVA: 0x4af4970
        public void PlayJackpot()
        {
            Header.enabled = true;
            Header.text = "JACKPOT";
            EnableTextLine(false);
            StopAllCoroutines();
            StartCoroutine(AnimateJackpot());
        }

        // PORTED_RVA: 0x4af5e24
        private void ResetAnimation()
        {
            StopAllCoroutines();
            Header.enabled = false;
            EnableTextLine(true);
        }

        // PORTED_RVA: 0x4af5f40
        private void EnableTextLine(bool isEnable)
        {
            if (TextLineGo.activeSelf == isEnable)
            {
                return;
            }

            TextLineGo.SetActive(isEnable);
            if (isEnable)
            {
                TextLineAnimation.Play();
            }
            else
            {
                TextLineAnimation.StopAndReset();
            }
        }

        // PORTED_RVA: 0x4af5fd0
        public IEnumerator AnimateWin(bool good)
        {
            string fullText = Header.text;
            yield return new WaitForSeconds(0.8f);
            if (good)
            {
                Header.enabled = false;
                yield return new WaitForSeconds(0.1f);
                Header.enabled = true;
                yield return new WaitForSeconds(0.2f);
                Header.enabled = false;
                yield return new WaitForSeconds(0.1f);
                Header.enabled = true;
                yield return new WaitForSeconds(0.2f);
                Header.enabled = false;
                yield return new WaitForSeconds(0.1f);
                Header.enabled = true;
            }

            Header.text = string.Empty;
            for (int i = 0; i < fullText.Length; i++)
            {
                Header.text += fullText[i];
                yield return new WaitForSeconds(0.3f);
            }

            yield return new WaitForSeconds(1f);
            ResetAnimation();
        }

        // PORTED_RVA: 0x4af6134
        public IEnumerator AnimateJackpot()
        {
            yield return new WaitForSeconds(0.3f);
            Header.enabled = false;
            yield return new WaitForSeconds(0.1f);
            Header.enabled = true;
            yield return new WaitForSeconds(0.2f);
            Header.enabled = false;
            yield return new WaitForSeconds(0.1f);
            Header.enabled = true;
            yield return new WaitForSeconds(0.2f);
            Header.enabled = false;
            yield return new WaitForSeconds(0.1f);
            Header.enabled = true;
            yield return new WaitForSeconds(3f);
            ResetAnimation();
        }

        // PORTED_RVA: 0x4af61f0
        public override void Dispose()
        {
            StopAllCoroutines();
        }

        // PORTED_RVA: 0x4af61f8
        public HeaderController()
        {
        }
    }
}

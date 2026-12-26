// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.ProgressBarUpgradeAnimation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Models.Resources;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class ProgressBarUpgradeAnimation : MonoBehaviour
    {
        public Animation EffectAnimation;
        public Image ProgressBarAnimation;
        public float ClearDelay = 1f;
        public float FillDelay = 2f;
        private readonly WaitForEndOfFrame _waitEof = new WaitForEndOfFrame();
        private Coroutine _animationCoroutine;

        // PORTED_RVA: 0x5274300
        public void Play(IResource targetBarLevel, int max, bool isMaxLevel)
        {
            if (_animationCoroutine != null)
            {
                StopCoroutine(_animationCoroutine);
            }

            _animationCoroutine = StartCoroutine(Animate(targetBarLevel, max, isMaxLevel));
        }

        // PORTED_RVA: 0x5274378
        private IEnumerator Animate(IResource targetBarLevel, int max, bool isMaxLevel)
        {
            if (isMaxLevel)
            {
                yield return AnimateToMaxLevel();
            }
            else
            {
                yield return AnimateToNextLevel(targetBarLevel, max);
            }
        }

        // PORTED_RVA: 0x5274444
        private IEnumerator AnimateToNextLevel(IResource targetBarLevel, int max)
        {
            IResource barLevel = targetBarLevel;
            float time = 0f;
            while (time < ClearDelay)
            {
                float t = time + Time.deltaTime / ClearDelay;
                ProgressBarAnimation.fillAmount = t < 1f ? 1f - t : 0f;
                time += Time.deltaTime;
                yield return _waitEof;
            }

            time = 0f;
            EffectAnimation.Play();
            while (time < FillDelay)
            {
                ProgressBarAnimation.fillAmount = Mathf.MoveTowards(0f, (float)(barLevel.GetAmount() / max), time - Time.deltaTime / FillDelay);
                time += Time.deltaTime;
                yield return _waitEof;
            }
        }

        // PORTED_RVA: 0x52744fc
        private IEnumerator AnimateToMaxLevel()
        {
            float time = 0f;
            EffectAnimation.Play();
            float startPosition = ProgressBarAnimation.fillAmount;
            while (time < FillDelay)
            {
                ProgressBarAnimation.fillAmount = Mathf.MoveTowards(startPosition, 1f, time - Time.deltaTime / FillDelay);
                time += Time.deltaTime;
                yield return _waitEof;
            }
        }

        // PORTED_RVA: 0x5274590
        public void Dispose()
        {
            if (_animationCoroutine != null)
            {
                StopCoroutine(_animationCoroutine);
            }
        }

        // PORTED_RVA: 0x52745a4
        public ProgressBarUpgradeAnimation()
        {
        }
    }
}

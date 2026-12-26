// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Bioreactor.BioreactorItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Game.Dialogs.Inventory.Bioreactor.View;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Bioreactor
{
    public class BioreactorItemContainer : MonoBehaviour
    {
        public StateGroup IsActiveState;
        public StateGraphicColor IsFillState;
        public Image FillImage;
        public CustomText LockLevelText;
        public float AnimateEnergyAddTime = 2f;
        private float _currentTopBorder;
        private float _prevLastBorder;

        // PORTED_RVA: 0x515de64
        public void FillBioreactorItem(float percentageOfFill, BioreactorViewDescription bioreactorView, ISoundManager soundManager, bool isAnimatedFill)
        {
            IsActiveState.State = 0;
            if (!Mathf.Approximately(percentageOfFill, 1f))
            {
                IsFillState.State = 0;
            }
            _prevLastBorder = _currentTopBorder;
            _currentTopBorder = percentageOfFill;
            if (isAnimatedFill && !Mathf.Approximately(_prevLastBorder, percentageOfFill))
            {
                AnimateFill(percentageOfFill, bioreactorView, soundManager);
            }
            else
            {
                ImmediateAnimateCurEnergy();
            }
        }

        // PORTED_RVA: 0x515e178
        private void AnimateFill(float newTopBorder, BioreactorViewDescription bioreactorView, ISoundManager soundManager)
        {
            if (Mathf.Approximately(newTopBorder, 1f) && IsFillState.State == 1)
            {
                return;
            }
            string sound = Mathf.Approximately(newTopBorder, 1f) ? bioreactorView.FullItemSound : bioreactorView.AddEnergySound;
            soundManager.PlaySound(sound);
            StartCoroutine(AnimateAddEnergy());
        }

        // PORTED_RVA: 0x515e37c
        private IEnumerator AnimateAddEnergy()
        {
            while (FillImage.fillAmount < _currentTopBorder)
            {
                float speed = (_currentTopBorder - _prevLastBorder) / AnimateEnergyAddTime;
                FillImage.fillAmount = Mathf.MoveTowards(FillImage.fillAmount, _currentTopBorder, Time.deltaTime * speed);
                yield return new WaitForEndOfFrame();
            }
            SetStateIfItemFull();
        }

        // PORTED_RVA: 0x515e410
        private void SetStateIfItemFull()
        {
            if (Mathf.Approximately(FillImage.fillAmount, 1f))
            {
                IsFillState.State = 1;
                FillImage.fillAmount = _currentTopBorder;
            }
            StopCoroutine(AnimateAddEnergy());
        }

        // PORTED_RVA: 0x515e348
        private void ImmediateAnimateCurEnergy()
        {
            StopAllCoroutines();
            FillImage.fillAmount = _currentTopBorder;
            SetStateIfItemFull();
        }

        // PORTED_RVA: 0x515e4e8
        public BioreactorItemContainer()
        {
        }
    }
}

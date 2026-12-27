// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.PetInfoContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.RawImageModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Pets.Info
{
    public class PetInfoContainer : MonoBehaviour
    {
        [Space]
        public GameObject NameGo;
        public GameObject PetPlacerGo;
        public GameObject AdultPanelGo;
        public GameObject PuppyPanelGo;
        public GameObject EmptyPanelGo;
        public GameObject SkipButtonGo;
        public GameObject RaiseButtonGo;
        public GameObject SettingsButtonGo;
        public GameObject TimerGo;

        [Space]
        public Transform AdultPetRoot;
        public Transform PuppyPetRoot;
        public RawImageModelContainer ModelRenderer;

        [Space]
        public CustomText NameLabel;
        public CustomText AdultRankLabel;
        public CustomText PuppyRankLabel;

        [Space]
        [SerializeField]
        private Transform _puppyTimerTransform;

        [SerializeField]
        private CustomText _puppyTimerLabel;

        [SerializeField]
        private Animation _timerAnimation;

        [SerializeField]
        private Color _timerColor;

        [Space]
        public CustomText SkipAmountLabel;

        [Space]
        public Button SettingsButton;
        public Button AllPerksButton;
        public Button EquipButton;
        public Button SkipButton;
        public AdsButtonContainer AdsButtonContainer;
        public Button RaiseButton;

        [Space]
        public StateElementBase EquipButtonState;

        [Space]
        public PetInfoPerksController PetInfoPerks;
        public PetInfoSettingsController PetInfoSettings;

        [Space]
        public CustomText PointsCountLabel;

        private Vector3 _defaultTimerScale;
        private Color _defaultTimerColor;

        // PORTED_RVA: 0x4ef00c4
        public void InitTimerCache()
        {
            _defaultTimerScale = _puppyTimerTransform.localScale;
            _defaultTimerColor = _puppyTimerLabel.color;
        }

        // PORTED_RVA: 0x4ef0108
        public void SetTimer(string text)
        {
            _puppyTimerLabel.text = text;
        }

        // PORTED_RVA: 0x4ef0120
        public void ShowTimerAnimation()
        {
            Reset();
            StartCoroutine(ShowTimerAnimationEnumerator());
        }

        // PORTED_RVA: 0x4ef019c
        private IEnumerator ShowTimerAnimationEnumerator()
        {
            _puppyTimerLabel.color = _timerColor;
            _timerAnimation.Play("Stats_Show");
            while (_timerAnimation.isPlaying)
            {
                yield return new WaitForEndOfFrame();
            }
            _puppyTimerLabel.color = _defaultTimerColor;
        }

        // PORTED_RVA: 0x4ef0148
        public void Reset()
        {
            StopAllCoroutines();
            _puppyTimerTransform.localScale = _defaultTimerScale;
            _puppyTimerLabel.color = _defaultTimerColor;
        }

        // PORTED_RVA: 0x4ef0230
        public PetInfoContainer()
        {
        }
    }
}

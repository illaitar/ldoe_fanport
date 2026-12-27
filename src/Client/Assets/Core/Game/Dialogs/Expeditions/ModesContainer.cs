// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ModesContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ModesContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [Space]
        [SerializeField]
        private Localize _expeditionLabel;
        [SerializeField]
        private Localize _expeditionDescription;
        [SerializeField]
        private GameObject _expeditionTimerGo;
        [SerializeField]
        private CustomText _expeditionTimer;
        [Space]
        [SerializeField]
        private Button _closeButton;
        [SerializeField]
        private Button _expeditionButton;
        [SerializeField]
        private Button _expeditionCloseButton;
        [SerializeField]
        private Button _mercenariesButton;
        [SerializeField]
        private Button _mercenariesCloseButton;
        [Space]
        [SerializeField]
        private StateGroup _dialogState;
        [Space]
        [SerializeField]
        private ExpeditionsPanel _expeditionsPanel;
        [SerializeField]
        private MercenariesPanel _mercenariesPanel;
        [Space]
        [SerializeField]
        private List<AlphaAnimation> _animations;

        // PORTED_RVA: 0x5198150
        public GameObject Root => _root;

        // PORTED_RVA: 0x5198158
        public Button CloseButton => _closeButton;

        // PORTED_RVA: 0x5198160
        public Button ExpeditionButton => _expeditionButton;

        // PORTED_RVA: 0x5198168
        public Button ExpeditionCloseButton => _expeditionCloseButton;

        // PORTED_RVA: 0x5198170
        public Button MercenariesButton => _mercenariesButton;

        // PORTED_RVA: 0x5198178
        public Button MercenariesCloseButton => _mercenariesCloseButton;

        // PORTED_RVA: 0x5198180
        public ExpeditionsPanel ExpeditionsPanel => _expeditionsPanel;

        // PORTED_RVA: 0x5198188
        public MercenariesPanel MercenariesPanel => _mercenariesPanel;

        // PORTED_RVA: 0x5198190
        public void SetActive(bool value)
        {
            _root.SetSafeActive(value);
        }

        // PORTED_RVA: 0x519819c
        public void SetDialogState(int state)
        {
            _dialogState.State = state;
        }

        // PORTED_RVA: 0x51981b8
        public void SetExpeditionLabel(string labelTerm)
        {
            _expeditionLabel.SetTerm(labelTerm);
        }

        // PORTED_RVA: 0x51981d0
        public void SetExpeditionDescription(string descriptionTerm)
        {
            _expeditionDescription.SetTerm(descriptionTerm);
        }

        // PORTED_RVA: 0x51981e8
        public void SetExpeditionTimer(bool active, double time)
        {
            _expeditionTimerGo.SetActive(active);
            if (!active)
            {
                return;
            }

            _expeditionTimer.text = TextHelper.ParsTime(time);
        }

        // PORTED_RVA: 0x5198298
        public void PlayAppearAnimations()
        {
            foreach (AlphaAnimation animation in _animations)
            {
                animation.Play();
            }
        }

        // PORTED_RVA: 0x51983d4
        public void InstantlySetFullAlpha()
        {
            foreach (AlphaAnimation animation in _animations)
            {
                animation.Stop();
                animation.Play(true);
            }
        }

        // PORTED_RVA: 0x5198520
        public ModesContainer()
        {
        }
    }
}

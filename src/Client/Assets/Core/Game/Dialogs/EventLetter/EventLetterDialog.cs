// PORTED_CLASS: Assets.Core.Game.Dialogs.EventLetter.EventLetterDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.EventLetter
{
    public class EventLetterDialog : ModalDialogController
    {
        [Space]
        public GameObject ButtonsGo;
        [Space]
        public Image Image;
        public Image Button1Background;
        public Image Button2Background;
        [Space]
        public CustomText Text;
        public CustomText Description;
        public CustomText Button1Label;
        public CustomText Button2Label;
        public CustomText ButtonNextLabel;
        [Space]
        public Button Button1;
        public Button Button2;
        public Button ButtonPrev;
        public Button ButtonNext;
        [Space]
        public Color ActiveColor;
        public Color InactiveColor;
        private int _currentPage;
        private int[] _dialogResult;
        private EventLetterViewDescription _letterView;
        private readonly Selection<int> _selection;

        // PORTED_RVA: 0x519d248
        public void Setup(string contentId)
        {
            _letterView = new EventLetterViewDescription(_manager.References.ContentViews[contentId].ParamsNode);
            _dialogResult = new int[_letterView.Pages.Count];
            Image.sprite = _manager.LoadManager.GetSprite(_letterView.Image);
            Image.SetNativeSize();
            Attach();
        }

        // PORTED_RVA: 0x519d598
        protected override void OnShow()
        {
            base.OnShow();
            _currentPage = 0;
            ShowPage(0);
        }

        // PORTED_RVA: 0x519d84c
        protected override void OnHide()
        {
            Detach();
        }

        // PORTED_RVA: 0x519da60
        private void OnButton1Click()
        {
            _selection.Item = 1;
            _dialogResult[_currentPage] = 1;
            UpdateText();
            PlayClickSound();
        }

        // PORTED_RVA: 0x519dc78
        private void OnButton2Click()
        {
            _selection.Item = 2;
            _dialogResult[_currentPage] = 2;
            UpdateText();
            PlayClickSound();
        }

        // PORTED_RVA: 0x519dd08
        private void OnButtonNextClick()
        {
            if (IsAnimate || !IsShow)
            {
                return;
            }

            if (_currentPage == _letterView.Pages.Count - 1)
            {
                AwardAndClose();
            }
            else
            {
                _currentPage++;
                ShowPage(_currentPage);
            }

            PlayClickSound();
        }

        // PORTED_RVA: 0x519dda8
        private void AwardAndClose()
        {
            ButtonNext.interactable = false;
            ButtonPrev.interactable = false;
            for (int i = 0; i < _letterView.Pages.Count; i++)
            {
                EventLetterPageViewDescription page = _letterView.Pages[i];
                if (page.HasChoice)
                {
                    int result = _dialogResult[i];
                    if (result == 2)
                    {
                        Award(page.Button2RewardId);
                    }
                    else if (result == 1)
                    {
                        Award(page.Button1RewardId);
                    }
                }
            }

            Award(_letterView.RewardId);
            Hide();
        }

        // PORTED_RVA: 0x519dec0
        private void Award(string rewardId)
        {
            _manager.References.Rewards[rewardId].Reward.Award(_manager.Player);
        }

        // PORTED_RVA: 0x519e038
        private void OnButtonPrevClick()
        {
            _currentPage--;
            ShowPage(_currentPage);
            PlayClickSound();
        }

        // PORTED_RVA: 0x519e060
        private void OnSelected(Selection<int> self, int oldItem, int newItem)
        {
            Button1Background.color = newItem == 1 ? ActiveColor : InactiveColor;
            Button2Background.color = newItem == 2 ? ActiveColor : InactiveColor;
            EventLetterPageViewDescription page = _letterView.Pages[_currentPage];
            ButtonNext.interactable = newItem != 0 || !page.HasChoice;
        }

        // PORTED_RVA: 0x519d5bc
        private void ShowPage(int index)
        {
            _selection.Item = _dialogResult[_currentPage];
            UpdateText();
            EventLetterPageViewDescription page = _letterView.Pages[index];
            if (page.HasChoice)
            {
                Description.text = LocalizationManager.GetTermTranslation(page.Description, true);
                Button1Label.text = LocalizationManager.GetTermTranslation(page.Button1Label, true);
                Button2Label.text = LocalizationManager.GetTermTranslation(page.Button2Label, true);
            }

            string nextTerm = _currentPage == _letterView.Pages.Count - 1 ? "ui_close_button" : "ui_next_button";
            ButtonNextLabel.text = LocalizationManager.GetTermTranslation(nextTerm, true);
            ButtonPrev.interactable = _currentPage != 0;
            ButtonsGo.SetSafeActive(page.HasChoice);
        }

        // PORTED_RVA: 0x519daf0
        private void UpdateText()
        {
            EventLetterPageViewDescription page = _letterView.Pages[_currentPage];
            string format = LocalizationManager.GetTermTranslation(page.Text, true);
            int result = _dialogResult[_currentPage];
            string choiceText;
            if (result == 2)
            {
                choiceText = LocalizationManager.GetTermTranslation(page.Button2Label, true);
            }
            else if (result == 1)
            {
                choiceText = LocalizationManager.GetTermTranslation(page.Button1Label, true);
            }
            else
            {
                choiceText = "[...]";
            }

            Text.text = string.Format(format, choiceText);
        }

        // PORTED_RVA: 0x519d3a0
        private void Attach()
        {
            Button1.onClick.AddListener(OnButton1Click);
            Button2.onClick.AddListener(OnButton2Click);
            ButtonPrev.onClick.AddListener(OnButtonPrevClick);
            ButtonNext.onClick.AddListener(OnButtonNextClick);
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x519d868
        private void Detach()
        {
            Button1.onClick.RemoveListener(OnButton1Click);
            Button2.onClick.RemoveListener(OnButton2Click);
            ButtonPrev.onClick.RemoveListener(OnButtonPrevClick);
            ButtonNext.onClick.RemoveListener(OnButtonNextClick);
            _selection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x519e19c
        protected override void OnConfirmButtonClick()
        {
        }

        // PORTED_RVA: 0x519e1a0
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x519e1a4
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x519e1a8
        protected override void OnDispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x519e1c4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x519e258
        public EventLetterDialog()
        {
            _selection = new Selection<int>();
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonPromoController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public class MidSeasonPromoController : ModalDialogController
    {
        private readonly string _contentId;
        private MidSeasonInfoPanelDescription _description;
        private double _endTime;
        private bool _isTimeInited;
        private double _duration;
        private bool _midSeasonButtonClicked;
        [SerializeField]
        private MidSeasonPromoContainer _container;

        private bool IsTimeActive
        {
            // PORTED_RVA: 0x4fbfa30
            get => _manager.TsNow.Now < _endTime;
        }

        // PORTED_RVA: 0x4fbeb60
        protected override void OnInit()
        {
            _container.OpenMidSeasonButton.onClick.AddListener(OnMidSeasonButtonClick);
        }

        // PORTED_RVA: 0x4fbebf8
        protected override void OnShow()
        {
            MidSeasonViewDescription viewDescription = new MidSeasonViewDescription(
                _manager,
                _contentId,
                _manager.References.ContentViews[_contentId].ParamsNode);
            _description = viewDescription.InfoPanelDescription;
            Root.SetSafeActive(true);
            _midSeasonButtonClicked = false;
            for (int i = 0; i < _container.InfoCards.Count && i < _description.InfoPanelDescriptions.Count; i++)
            {
                _container.InfoCards[i].Init(_manager, _description.InfoPanelDescriptions[i]);
                _container.InfoCards[i].Show();
            }

            _endTime = _manager.Player.Context.References.Amounts[_description.EndTsAmountId].Amount.Generate(_manager.Player);
            _isTimeInited = true;
            _description.ShowReward.Award(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4fbf90c
        private void Update()
        {
            if (!IsInited || !IsShow || !_isTimeInited || !IsTimeActive)
            {
                return;
            }

            _duration -= Time.deltaTime;
            if (_duration > 0.0)
            {
                return;
            }

            _duration = 1.0;
            SetTime(_endTime - _manager.TsNow.Now);
        }

        // PORTED_RVA: 0x4fbfaf0
        private void SetTime(double time)
        {
            _container.TimerText.text = TextHelper.ParsTime(time);
        }

        // PORTED_RVA: 0x4fbfb7c
        private void OnMidSeasonButtonClick()
        {
            _midSeasonButtonClicked = true;
            IDictionary<string, object> param = new Dictionary<string, object>
            {
                { "content_id", "midseason_dialog" }
            };
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("midseason_dialog", param));
            _description.ClickReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            _manager.ModelView.DialogsModel.HideOverlayDialog(Id);
        }

        // PORTED_RVA: 0x4fbfdb4
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4fbfdc4
        protected override void OnHide()
        {
            foreach (MidSeasonInfoCardController card in _container.InfoCards)
            {
                card.Dispose();
            }

            if (!_midSeasonButtonClicked)
            {
                _description.HideReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            }

            _description = null;
            _isTimeInited = false;
        }

        // PORTED_RVA: 0x4fbfff4
        protected override void OnDispose()
        {
            foreach (MidSeasonInfoCardController card in _container.InfoCards)
            {
                card.Dispose();
            }

            _description = null;
            _isTimeInited = false;
            _container.OpenMidSeasonButton.onClick.RemoveListener(OnMidSeasonButtonClick);
        }

        // PORTED_RVA: 0x4fc01c4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4fc0258
        public MidSeasonPromoController()
        {
            _contentId = "midseason_dialog";
        }
    }
}

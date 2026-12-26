// PORTED_CLASS: Assets.Core.Models.Dialogs.EventButtonController
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Dialogs.Midseasons;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Utils;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Dialogs
{
    public class EventButtonController : UiPushButtonController
    {
        private EventButtonContainer _eventButtonContainer;
        private double _duration;
        private IAmount _endTsAmount;
        private MidSeasonViewDescription _description;

        // PORTED_RVA: 0x5f6dce8
        public override string KeyId => "event_button";

        // PORTED_RVA: 0x5f6dd28
        protected override void OnInit()
        {
            _eventButtonContainer = (EventButtonContainer)Container;
            _eventButtonContainer.Button.onClick.AddListener(OnClick);
            _description = new MidSeasonViewDescription(Manager, "midseason_dialog", Manager.References.ContentViews["midseason_dialog"].ParamsNode);
            _endTsAmount = Manager.Player.Context.References.Amounts[_description.InfoPanelDescription.EndTsAmountId].Amount;
            _eventButtonContainer.TimerText.text = string.Empty;
            SetupAnimation();
        }

        // PORTED_RVA: 0x5f6e0a4
        private void OnClick()
        {
            Dictionary<string, object> @params = new Dictionary<string, object>
            {
                { "content_id", "midseason_dialog" }
            };
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("midseason_dialog", @params));
            _description.ShowReward.Award(Manager.Player, Manager.Player.Context.Arguments);
            LdoePlayerPrefs.SetInt("contract_event_opened", 1);
            SetupAnimation();
        }

        // PORTED_RVA: 0x5f6e310
        protected override void OnUpdate()
        {
            if (_endTsAmount == null)
            {
                return;
            }

            _duration -= Time.deltaTime;
            if (_duration > 0.0)
            {
                return;
            }

            _duration = 1.0;
            double endTs = _endTsAmount.Generate(Manager.Player);
            float remaining = Mathf.Clamp((float)(endTs - Manager.TsNow.Now), 0f, int.MaxValue);
            _eventButtonContainer.TimerText.text = TextHelper.ParsTime(remaining, false);
            VisibleStatusListener.CheckAll();
        }

        // PORTED_RVA: 0x5f6e014
        private void SetupAnimation()
        {
            _eventButtonContainer.AnimationGo.SetSafeActive(!LdoePlayerPrefs.HasKey("contract_event_opened"));
        }

        // PORTED_RVA: 0x5f6e520
        protected override void OnDispose()
        {
            _eventButtonContainer.Button.onClick.RemoveListener(OnClick);
        }

        // PORTED_RVA: 0x5f6e5b8
        public EventButtonController()
        {
        }
    }
}

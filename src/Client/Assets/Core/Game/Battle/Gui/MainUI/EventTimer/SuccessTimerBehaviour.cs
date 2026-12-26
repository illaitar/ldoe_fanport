// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.SuccessTimerBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public class SuccessTimerBehaviour : global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.TimerBehaviour
    {
        private global::UnityEngine.Color _successTimerColor;
        private global::UnityEngine.Color _failTimerColor;
        private string _successText;
        private string _failText;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _successRequirement;
        private bool _hideTimerOnStop;

        // PORTED_RVA: 0x4cdca38
        public SuccessTimerBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer container, global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.ITimerResourcesWatcher timerResourcesWatcher, global::System.Collections.Generic.IDictionary<string, object> contentParam) : base(manager, entity, container, timerResourcesWatcher, contentParam)
        {
            _successTimerColor = contentParam.GetColor32("success_timer_color");
            _failTimerColor = contentParam.GetColor32("fail_timer_color");
            _successText = contentParam.GetString("success_text", "");
            _failText = contentParam.GetString("fail_text", "");
            _hideTimerOnStop = contentParam.GetBool("hide_timer_on_stop", false);
            _successRequirement = manager.References.Requirements[contentParam.GetString("success_requirement_id", "")].Requirement;
        }

        // PORTED_RVA: 0x4cde3c4
        protected override void OnTimerStop()
        {
            if (_hideTimerOnStop)
            {
                HideTimer();
            }
            DrawFinishText();
        }

        // PORTED_RVA: 0x4cde424
        private void DrawFinishText()
        {
            if (_successRequirement.Check(_entity))
            {
                _container.TimerText.color = _successTimerColor;
                _container.FinishText.color = _successTimerColor;
                _container.FinishText.text = LocalizationManager.GetTranslation(_successText);
                _container.FinishText.enabled = true;
                _container.PointsText.text = GetPointsText();
            }
            else
            {
                _container.TimerText.color = _failTimerColor;
                _container.FinishText.color = _failTimerColor;
                _container.FinishText.text = LocalizationManager.GetTranslation(_failText);
                _container.FinishText.enabled = true;
            }
        }

        // PORTED_RVA: 0x4cde880
        protected override void OnTimerSetup()
        {
            if (!IsTimerStarted())
            {
                DrawFinishText();
            }
        }

        // PORTED_RVA: 0x4cde3ec
        private void HideTimer()
        {
            _container.TimerText.text = string.Empty;
        }
    }
}

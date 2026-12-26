// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.PenaltyTimerBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Resources;
using Utils;

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public class PenaltyTimerBehaviour : global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.BasePenaltyBehaviour
    {
        private readonly global::Assets.Core.Models.Resources.IResource _timerResource;

        // PORTED_RVA: 0x4cdd740
        public PenaltyTimerBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer container, string resourceId) : base(manager, entity, container)
        {
            _timerResource = _entity.Get<ResourceCollection>("resources").Get<IResource>(resourceId);
        }

        // PORTED_RVA: 0x4cdd87c
        public override void Init()
        {
            _timerResource.AmountChanged += DrawTimerPenalty;
        }

        // PORTED_RVA: 0x4cdd96c
        private void DrawTimerPenalty(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            if (_isTimerStarted)
            {
                return;
            }
            _container.TimerText.text = TextHelper.ParsTimeDigitsFull((int)newValue);
            _container.TimerAnimation.Play();
            string tip = ((int)(newValue - oldValue)).ToString().Replace('-', '\u2014');
            _container.TimerTipsController.ShowTip(tip);
        }

        // PORTED_RVA: 0x4cddc6c
        public override int GetResourceAmount()
        {
            return (int)_timerResource.GetAmount();
        }

        // PORTED_RVA: 0x4cddd2c
        public override void Dispose()
        {
            _timerResource.AmountChanged -= DrawTimerPenalty;
        }
    }
}

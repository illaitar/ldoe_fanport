// PORTED_CLASS: LdoeClient.Models.Battle.BubbleModel
using System;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Model.Long;

namespace LdoeClient.Models.Battle
{
    public class BubbleModel : FieldsModel, IBubbleModel
    {
        private readonly ILongField _bubble;
        private readonly ITimers _updateTimers;
        private readonly INow _now;
        private IDisposable _bubbleTimer;

        // PORTED_RVA: 0x8a03868
        // PORTED_RVA: 0x8a03904
        public event Action BubbleStarted;

        // PORTED_RVA: 0x8a039a0
        // PORTED_RVA: 0x8a03a3c
        public event Action BubbleEnded;

        // PORTED_RVA: 0x8a03d40
        public bool IsBubbleActive => _now.Get < _bubble.Value;

        // PORTED_RVA: 0x8a03ad8
        public BubbleModel(IUpdater<IEntity> updater, ILong bubble, ITimers updateTimers, INow now)
        {
            _bubble = new LongField(updater, bubble);
            _updateTimers = updateTimers;
            _now = now;
            AddListeners();
            if (IsBubbleActive)
            {
                ActivateBubble();
            }
        }

        // PORTED_RVA: 0x8a03bdc
        private void AddListeners()
        {
            _bubble.AddListener();
            _bubble.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x8a03e6c
        private void ActivateBubble()
        {
            AttachTimer();
            CallBubbleStarted();
        }

        // PORTED_RVA: 0x8a0405c
        private void DeactivateBubble()
        {
            DetachTimer();
            CallBubbleEnded();
        }

        // PORTED_RVA: 0x8a03e9c
        private void AttachTimer()
        {
            if (_bubbleTimer == null)
            {
                _bubbleTimer = _updateTimers.StartTimer(_bubble.Value, OnTimerElapsed);
            }
        }

        // PORTED_RVA: 0x8a0408c
        private void DetachTimer()
        {
            if (_bubbleTimer != null)
            {
                _bubbleTimer.Dispose();
                _bubbleTimer = null;
            }
        }

        // PORTED_RVA: 0x8a04160
        private void OnValueChanged(string entityId, long newAmount, long newValue)
        {
            if (IsBubbleActive)
            {
                if (_bubbleTimer != null)
                {
                    DetachTimer();
                    AttachTimer();
                }
                else
                {
                    ActivateBubble();
                }
            }
            else if (_bubbleTimer != null)
            {
                DeactivateBubble();
            }
        }

        // PORTED_RVA: 0x8a041c8
        private void OnTimerElapsed()
        {
            _bubbleTimer = null;
            CallBubbleEnded();
        }

        // PORTED_RVA: 0x8a04040
        private void CallBubbleStarted()
        {
            BubbleStarted?.Invoke();
        }

        // PORTED_RVA: 0x8a04144
        private void CallBubbleEnded()
        {
            BubbleEnded?.Invoke();
        }
    }
}

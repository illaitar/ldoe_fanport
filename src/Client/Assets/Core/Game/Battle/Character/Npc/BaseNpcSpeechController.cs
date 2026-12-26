// PORTED_CLASS: Assets.Core.Game.Battle.Character.Npc.BaseNpcSpeechController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Npc
{
    public abstract class BaseNpcSpeechController : global::LdoeClient.Controllers.Controller
    {
        private readonly global::Assets.Core.Sync.TargetSystem.Views.TargetFinderView _playerUseFinder;
        private readonly global::Assets.Core.Sync.TargetSystem.Views.TargetTriggerView _taskGiverUseTrigger;
        private readonly global::Assets.Core.Any.SpeechHud.SpeechController _speechController;
        private readonly global::UnityEngine.Transform _npcTransform;
        private readonly long _cooldown;
        private readonly float _duration;
        private readonly global::Framework.Legacy.Core.Now.INow _now;
        private readonly global::UnityEngine.YieldInstruction _delayWaiter = new global::UnityEngine.WaitForSeconds(0.3f);
        private readonly global::UnityEngine.YieldInstruction _hideWaiter;
        private long _lastBubbleShowTs;
        private global::UnityEngine.Coroutine _speechCoroutine;

        // PORTED_RVA: 0x4bcb840
        // PORTED_RVA: 0x4bcb8dc
        public event global::System.Action SpeechStarted;

        // PORTED_RVA: 0x4bcb978
        // PORTED_RVA: 0x4bcba14
        public event global::System.Action SpeechFinished;

        // PORTED_RVA: 0x4bcbe8c
        protected virtual bool ShowCondition => true;

        // PORTED_RVA: 0x4bcbcd4
        private long GetNow => (long)_now.Get;

        // PORTED_RVA: 0x4bcbab0
        protected BaseNpcSpeechController(global::Assets.Core.Sync.TargetSystem.Views.TargetFinderView playerUseFinder, global::Assets.Core.Sync.TargetSystem.Views.TargetTriggerView taskGiverUseTrigger, global::Assets.Core.Any.SpeechHud.SpeechController speechController, global::UnityEngine.Transform npcTransform, long cooldown, float duration, global::Framework.Legacy.Core.Now.INow now)
        {
            _playerUseFinder = playerUseFinder;
            _taskGiverUseTrigger = taskGiverUseTrigger;
            _speechController = speechController;
            _npcTransform = npcTransform;
            _cooldown = cooldown;
            _duration = duration;
            _now = now;
            _hideWaiter = new global::UnityEngine.WaitForSeconds(_duration + 0.3f);
        }

        // PORTED_RVA: 0x4bcbbe8
        private void OnTargetTriggerEnter(global::Assets.Core.Sync.TargetSystem.Views.ITargetFinderView finder, global::Assets.Core.Sync.TargetSystem.Views.TargetTriggerView trigger)
        {
            if (trigger == _taskGiverUseTrigger && ShowCondition && _lastBubbleShowTs + _cooldown < GetNow)
            {
                StopSpeechCoroutine();
                _speechCoroutine = _taskGiverUseTrigger.StartCoroutine(SpeechCoroutine());
            }
        }

        // PORTED_RVA: 0x4bcbdf8
        private global::System.Collections.IEnumerator SpeechCoroutine()
        {
            SpeechStarted?.Invoke();
            yield return _delayWaiter;
            _speechController.ShowSpeech(
                _npcTransform,
                global::Assets.Core.Any.NotifyHud.NotifyHudType.Neutral,
                global::Assets.Core.Any.NotifyHud.NotifyHudPriority.Low,
                GetPhrase(),
                _duration,
                2f,
                false,
                false);
            _lastBubbleShowTs = GetNow;
            yield return _hideWaiter;
            _speechCoroutine = null;
            SpeechFinished?.Invoke();
        }

        // PORTED_RVA: 0x4bcbd90
        private void StopSpeechCoroutine()
        {
            if (_speechCoroutine != null)
            {
                _taskGiverUseTrigger.StopCoroutine(_speechCoroutine);
                _speechCoroutine = null;
                SpeechFinished?.Invoke();
            }
        }

        protected abstract string GetPhrase();

        // PORTED_RVA: 0x4bcbe94
        public override void Activate()
        {
            _playerUseFinder.Enter += OnTargetTriggerEnter;
        }

        // PORTED_RVA: 0x4bcbf24
        public override void Deactivate()
        {
            _playerUseFinder.Enter -= OnTargetTriggerEnter;
            StopSpeechCoroutine();
        }
    }
}

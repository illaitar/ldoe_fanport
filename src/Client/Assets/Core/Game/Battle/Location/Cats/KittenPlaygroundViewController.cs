// PORTED_CLASS: Assets.Core.Game.Battle.Location.Cats.KittenPlaygroundViewController
using System.Collections;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Cats;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Cats
{
    public class KittenPlaygroundViewController : BaseCoreController
    {
        private enum InterruptType
        {
            None = 0,
            Feed = 1,
            Move = 2,
        }

        private class ActionState
        {
            public readonly int StartTrigger;
            public readonly int EndTrigger;
            public readonly float TransitionWait;
            public readonly float DurationMin;
            public readonly float DurationMax;
            public readonly string[] SoundIds;

            // PORTED_RVA: 0x4b7fc60
            public ActionState(int startTrigger, int endTrigger, float transitionWait, float durationMin, float durationMax, string[] soundIds = null)
            {
                StartTrigger = startTrigger;
                EndTrigger = endTrigger;
                TransitionWait = transitionWait;
                DurationMin = durationMin;
                DurationMax = durationMax;
                SoundIds = soundIds;
            }
        }

        private GameManager _manager;
        private KittenPlaygroundSetup _setup;
        private CatGenerationController _generator;
        private int _currentPointIndex = -1;
        private Coroutine _behaviorCoroutine;
        private Coroutine _delayedInterruptCoroutine;
        private InterruptType _pendingInterrupt;
        private bool _interruptReady;
        private ActionState _currentAction;
        private ISoundUnit _currentSound;

        private const float MoveProbability = 0.3f;
        private const float ArrivalDistance = 0.05f;
        private const float WalkTransitionWait = 0.5f;
        private const float StartFeedDelayMin = 0f;
        private const float StartFeedDelayMax = 3f;
        private const string SoundPurring = "sounds_cat_purring_loop";
        private const string SoundEat = "sounds_kitten_eat";
        private const string SoundMeow01 = "sounds_kitten_meow_01";
        private const string SoundMeow02 = "sounds_kitten_meow_02";
        private const string SoundMeow03 = "sounds_kitten_meow_03";
        private const string SoundMeow04 = "sounds_kitten_meow_04";

        // PORTED_RVA: 0x4b7f88c
        private static readonly ActionState SitAction = new ActionState(
            KittenPlaygroundViewContainer.StartSitTrigger,
            KittenPlaygroundViewContainer.EndSitTrigger,
            0.8f,
            20f,
            60f,
            new string[] { SoundMeow01, SoundMeow02, SoundMeow03, SoundMeow04 });

        private static readonly ActionState SleepAction = new ActionState(
            KittenPlaygroundViewContainer.StartSleepTrigger,
            KittenPlaygroundViewContainer.EndSleepTrigger,
            2.1f,
            20f,
            60f,
            new string[] { SoundPurring, null });

        private static readonly ActionState EatAction = new ActionState(
            KittenPlaygroundViewContainer.StartEatTrigger,
            KittenPlaygroundViewContainer.EndEatTrigger,
            0.6f,
            3f,
            6f,
            new string[] { SoundEat });

        private static readonly ActionState[] IdleActions = new ActionState[] { SitAction, SleepAction };

        // PORTED_RVA: 0x4b7ec34
        public KittenPlaygroundSetup Setup => _setup;

        // PORTED_RVA: 0x4b7ec3c
        public KittenPlaygroundViewController(GameManager manager, KittenPlaygroundSetup setup)
        {
            _manager = manager;
            _setup = setup;
        }

        // PORTED_RVA: 0x4b7ec88
        protected override void OnActivate()
        {
            _generator = new CatGenerationController(_manager.LoadManager.GetLoader(LoaderType.CharacterParts));
            _generator.Activate();
            CatViewGenerationData generationData = CatViewHelper.GetGenerationData(_manager.Player.Context, _setup.KittenStack);
            _generator.GenerateKittenBody(_setup.Container.Renderer, generationData);
            _currentPointIndex = _setup.SharedState.TryOccupyFreePoint(-1);
            if (_currentPointIndex < 0)
            {
                return;
            }

            _setup.Container.SetKitten(_setup.MovePoints[_currentPointIndex]);
            _setup.Container.SetMoveSpeed(0f);
            _behaviorCoroutine = _setup.Container.StartCoroutine(BehaviorLoop());
        }

        // PORTED_RVA: 0x4b7ee40
        private IEnumerator BehaviorLoop()
        {
            while (true)
            {
                if (_interruptReady)
                {
                    InterruptType interrupt = ConsumeInterrupt();
                    if (interrupt == InterruptType.Feed)
                    {
                        yield return GoToFeedPoint();
                        yield return WaitAndMoveToRandomPoint();
                        continue;
                    }

                    if (interrupt == InterruptType.Move)
                    {
                        yield return FinishCurrentAction();
                        yield return TryMoveToRandomPoint();
                        continue;
                    }
                }

                if (Random.value < MoveProbability)
                {
                    yield return TryMoveToRandomPoint();
                }
                else
                {
                    yield return PerformRandomAction();
                }
            }
        }

        // PORTED_RVA: 0x4b7eed4
        private InterruptType ConsumeInterrupt()
        {
            InterruptType pendingInterrupt = _pendingInterrupt;
            _pendingInterrupt = InterruptType.None;
            _interruptReady = false;
            return pendingInterrupt;
        }

        // PORTED_RVA: 0x4b7eee8
        private void RequestInterrupt(InterruptType type, float delay)
        {
            if (_delayedInterruptCoroutine != null)
            {
                _setup.Container.StopCoroutine(_delayedInterruptCoroutine);
            }

            _delayedInterruptCoroutine = _setup.Container.StartCoroutine(DelayedInterrupt(type, delay));
        }

        // PORTED_RVA: 0x4b7ef80
        private IEnumerator DelayedInterrupt(InterruptType type, float delay)
        {
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            _pendingInterrupt = type;
            _interruptReady = true;
        }

        // PORTED_RVA: 0x4b7f034
        private IEnumerator TryMoveToRandomPoint()
        {
            KittenMovementState state = _setup.SharedState;
            if (!state.TryStartMoving())
            {
                yield break;
            }

            int nextPointIndex = state.TryOccupyFreePoint(_currentPointIndex);
            if (nextPointIndex < 0)
            {
                state.StopMoving();
                yield break;
            }

            if (_currentPointIndex >= 0)
            {
                state.ReleasePoint(_currentPointIndex);
            }

            _currentPointIndex = nextPointIndex;
            _setup.Container.SetMoveSpeed(1f);
            yield return MoveToPosition(_setup.MovePoints[_currentPointIndex].position, true);
            _setup.Container.SetMoveSpeed(0f);
            yield return new WaitForSeconds(WalkTransitionWait);
            state.StopMoving();
        }

        // PORTED_RVA: 0x4b7f0c8
        private IEnumerator WaitAndMoveToRandomPoint()
        {
            while (_currentPointIndex < 0)
            {
                yield return TryMoveToRandomPoint();
                if (_currentPointIndex < 0)
                {
                    yield return new WaitForSeconds(WalkTransitionWait);
                }
            }
        }

        // PORTED_RVA: 0x4b7f15c
        private IEnumerator MoveToPosition(Vector3 targetPos, bool interruptible = false)
        {
            while (!interruptible || _pendingInterrupt == InterruptType.None)
            {
                Vector3 currentPos = _setup.Container.Transform.position;
                if (Vector3.Distance(currentPos, targetPos) <= ArrivalDistance)
                {
                    yield break;
                }

                _setup.Container.Transform.position = Vector3.MoveTowards(currentPos, targetPos, _setup.MoveSpeed * Time.deltaTime);
                Vector3 direction = (targetPos - currentPos).normalized;
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    _setup.Container.Transform.rotation = Quaternion.RotateTowards(_setup.Container.Transform.rotation, targetRotation, _setup.RotationSpeed * Time.deltaTime);
                }

                yield return null;
            }
        }

        // PORTED_RVA: 0x4b7f228
        private IEnumerator PerformRandomAction()
        {
            ActionState action = IdleActions[Random.Range(0, IdleActions.Length)];
            yield return PerformAction(action, true);
        }

        // PORTED_RVA: 0x4b7f2bc
        private IEnumerator PerformAction(ActionState action, bool interruptible = false)
        {
            _currentAction = action;
            _setup.Container.SetTrigger(action.StartTrigger);
            PlayActionSound(action);
            float duration = Random.Range(action.DurationMin, action.DurationMax);
            if (interruptible)
            {
                yield return WaitOrInterrupt(duration);
            }
            else
            {
                yield return new WaitForSeconds(duration);
            }

            StopCurrentSound();
            _setup.Container.SetTrigger(action.EndTrigger);
            _currentAction = null;
            yield return new WaitForSeconds(action.TransitionWait);
        }

        // PORTED_RVA: 0x4b7f378
        private IEnumerator WaitOrInterrupt(float seconds)
        {
            float elapsed = 0f;
            while (elapsed < seconds && _pendingInterrupt == InterruptType.None)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
        }

        // PORTED_RVA: 0x4b7f41c
        private IEnumerator FinishCurrentAction()
        {
            StopCurrentSound();
            if (_currentAction == null)
            {
                yield break;
            }

            _setup.Container.SetTrigger(_currentAction.EndTrigger);
            yield return new WaitForSeconds(_currentAction.TransitionWait);
            _currentAction = null;
        }

        // PORTED_RVA: 0x4b7f4b0
        private IEnumerator GoToFeedPoint()
        {
            yield return FinishCurrentAction();
            _setup.SharedState.StopMoving();
            if (_currentPointIndex >= 0)
            {
                _setup.SharedState.ReleasePoint(_currentPointIndex);
            }

            _currentPointIndex = -1;
            _setup.Container.SetMoveSpeed(1f);
            yield return MoveToPosition(_setup.FeedPoint.position);
            _setup.Container.SetMoveSpeed(0f);
            yield return RotateTowards(_setup.FeedPoint.rotation);
            yield return PerformAction(EatAction);
        }

        // PORTED_RVA: 0x4b7f544
        private IEnumerator RotateTowards(Quaternion targetRotation)
        {
            while (Quaternion.Angle(_setup.Container.Transform.rotation, targetRotation) > 1f)
            {
                _setup.Container.Transform.rotation = Quaternion.RotateTowards(_setup.Container.Transform.rotation, targetRotation, _setup.RotationSpeed * Time.deltaTime);
                yield return null;
            }

            _setup.Container.Transform.rotation = targetRotation;
        }

        // PORTED_RVA: 0x4b7f600
        private void PlayActionSound(ActionState action)
        {
            StopCurrentSound();
            if (action.SoundIds == null || action.SoundIds.Length == 0)
            {
                return;
            }

            string soundId = action.SoundIds[Random.Range(0, action.SoundIds.Length)];
            if (!string.IsNullOrEmpty(soundId))
            {
                _currentSound = _manager.SoundManager.PlaySound(soundId, _setup.Container.Transform);
            }
        }

        // PORTED_RVA: 0x4b7f6bc
        private void StopCurrentSound()
        {
            _currentSound?.Stop();
            _currentSound = null;
        }

        // PORTED_RVA: 0x4b7f768
        public void ForceMove()
        {
            RequestInterrupt(InterruptType.Move, 0f);
        }

        // PORTED_RVA: 0x4b7f774
        public void ForceFeed()
        {
            RequestInterrupt(InterruptType.Feed, Random.Range(StartFeedDelayMin, StartFeedDelayMax));
        }

        // PORTED_RVA: 0x4b7f79c
        protected override void OnDeactivate()
        {
            StopCurrentSound();
            if (_setup.Container != null)
            {
                if (_behaviorCoroutine != null)
                {
                    _setup.Container.StopCoroutine(_behaviorCoroutine);
                }

                if (_delayedInterruptCoroutine != null)
                {
                    _setup.Container.StopCoroutine(_delayedInterruptCoroutine);
                }
            }

            if (_currentPointIndex >= 0)
            {
                _setup.SharedState.ReleasePoint(_currentPointIndex);
            }

            _generator?.Deactivate();
        }
    }
}

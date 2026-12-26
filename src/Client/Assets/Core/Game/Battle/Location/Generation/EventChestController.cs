// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.EventChestController
using System.Collections;
using Assets.Core.Any;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Unlock;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class EventChestController : global::Assets.Core.Game.Battle.Location.Generation.LocationChestController
    {
        private static readonly int UnlockKey = global::UnityEngine.Animator.StringToHash("Unlock");
        private static readonly int OpenKey = global::UnityEngine.Animator.StringToHash("Open");
        private static readonly int ResetKey = global::UnityEngine.Animator.StringToHash("Reset");
        private string _unlockStartTrigger;
        private string _unlockEndTrigger;
        private global::Assets.Core.Game.Battle.Location.Generation.EventChestContainer _controller;
        private global::Assets.Core.Models.Users.LocationModel _locationModel;
        private global::Assets.Core.Game.Battle.LootObjects.LootChestProgressBarController _progressBar;
        private global::Assets.Core.Models.Resources.IResource _health;
        private global::UnityEngine.Coroutine _soundLoop;
        private global::Assets.Core.Models.Unlock.SimpleLockDescription _lockDescription;

        // PORTED_RVA: 0x4acc208
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Manager.IViewContext viewContext)
        {
            _controller = (EventChestContainer)Container;
            base.Init(container, locationObject, context, viewContext);
            _locationModel = _context.LocationModel;
            _locationModel.Characters.Added += OnCharactersAdded;
            _locationModel.TriggerChanged += LocationOnTriggerChanged;
            _lockDescription = (SimpleLockDescription)LootModel.UnlockModel.GetCurrentLockModel().Description;
            _unlockEndTrigger = _lockDescription.UnlockEndTriggerId;
            _unlockStartTrigger = _lockDescription.UnlockStartTriggerId;
            LootModel.UnlockModel.OnChanged += UnlockModelOnChanged;
            CharacterModel characterModel = null;
            foreach (CharacterModel character in _context.LocationModel.Characters)
            {
                if (character.AvatarDescription.Id == "wave_event_2_main_npc")
                {
                    characterModel = character;
                }
            }
            if (characterModel != null)
            {
                IResource resource = characterModel.Stats["health"];
                if (resource.GetAmount() > 0.0)
                {
                    _health = resource;
                    _health.AmountChanged += HealthOnAmountChanged;
                }
            }
        }

        // PORTED_RVA: 0x4acc9e8
        private void OnCharactersAdded(global::Assets.Core.Models.SerializableModels.IndexedCollection<global::Assets.Core.Models.Characters.CharacterModel, global::Assets.Core.Models.Characters.CharactersContext> collection, global::Assets.Core.Models.Characters.CharacterModel item)
        {
            if (item.AvatarDescription.Id != "wave_event_2_main_npc")
            {
                return;
            }
            if (_health != null)
            {
                _health.AmountChanged -= HealthOnAmountChanged;
            }
            IResource resource = item.Stats["health"];
            if (resource.GetAmount() > 0.0)
            {
                _health = resource;
                _health.AmountChanged += HealthOnAmountChanged;
            }
        }

        // PORTED_RVA: 0x4accccc
        private void HealthOnAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            if (newValue <= 0.0 && _progressBar != null && _progressBar.IsPlaing)
            {
                ClearProgress();
            }
        }

        // PORTED_RVA: 0x4acce60
        private void LocationOnTriggerChanged(string triggerId, bool value)
        {
            if (triggerId == _unlockStartTrigger)
            {
                if (value)
                {
                    if (_progressBar != null && _progressBar.IsPlaing)
                    {
                        return;
                    }
                    _controller.Animator.SetTrigger(UnlockKey);
                    _progressBar = _viewContext.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
                    _progressBar.Init(_viewContext.CacheManager, _context.TsNow, _viewContext.UiController.MainCanvas, _viewContext.UiController.MainCamera);
                    _progressBar.Show(new FollowTransformTarget(Container.Transform, true), _lockDescription.UnlockDuration.Generate(_context.Player), 1f, Vector3.up * 160f);
                    if (_soundLoop != null)
                    {
                        StopCoroutine(_soundLoop);
                    }
                    _soundLoop = StartCoroutine(PlayLoopSound());
                }
                else
                {
                    ClearProgress();
                }
            }
            else if (triggerId == _unlockEndTrigger && value)
            {
                Arguments arguments = new Arguments();
                arguments.AddEntity("loot", LootModel);
                arguments.AddEntity("player", _context.Player);
                LootModel.UnlockModel.Unlock(LootEntity, arguments);
            }
        }

        // PORTED_RVA: 0x4acd56c
        private global::System.Collections.IEnumerator PlayLoopSound()
        {
            while (true)
            {
                _viewContext.SoundManager.PlaySound("sounds_tools_drill", _controller.Transform, true, false, SoundPriority.Important);
                yield return new WaitForSeconds(9.822f);
            }
        }

        // PORTED_RVA: 0x4acd600
        private void UnlockModelOnChanged(bool state)
        {
            if (state)
            {
                UpdateViewStateByLockCount(false);
                ClearProgress();
                string soundName = _context.References.LootObjectViews[LootModel.LootDescription.Id].UnlockSounds[LootModel.PrefabIndex];
                _viewContext.SoundManager.PlaySound(soundName);
            }
        }

        // PORTED_RVA: 0x4acd7e4
        public override void UpdateViewStateByLockCount(bool isInstant)
        {
            _controller.Animator.SetTrigger(OpenKey);
        }

        // PORTED_RVA: 0x4accd70
        private void ClearProgress()
        {
            if (_soundLoop != null)
            {
                StopCoroutine(_soundLoop);
            }
            if (_progressBar != null)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
            _controller.Animator.SetTrigger(ResetKey);
        }

        // PORTED_RVA: 0x4acd85c
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (!base.CheckUse(model))
            {
                return false;
            }
            return LootModel.UnlockModel.LockedCount == 0;
        }

        // PORTED_RVA: 0x4acd8d4
        public override void Dispose()
        {
            ClearProgress();
            if (_health != null)
            {
                _health.AmountChanged -= HealthOnAmountChanged;
            }
            if (_locationModel != null)
            {
                _locationModel.Characters.Added -= OnCharactersAdded;
                _locationModel.TriggerChanged -= LocationOnTriggerChanged;
            }
            if (LootModel != null)
            {
                LootModel.UnlockModel.OnChanged -= UnlockModelOnChanged;
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4acddc8
        public EventChestController()
        {
        }
    }
}

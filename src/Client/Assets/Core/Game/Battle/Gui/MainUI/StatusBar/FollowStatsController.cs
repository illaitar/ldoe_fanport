// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.StatusBar.FollowStatsController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Any.SpeechHud;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;
using Assets.Core.Models.Resources;
using Common.ReactCore;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.StatusBar
{
    public sealed class FollowStatsController : UpdatedBaseCoreController
    {
        private readonly StatusContainer _container;
        private readonly GameManager _manager;
        private readonly Transform _playerTransform;
        private readonly SpeechController _speechController;
        private readonly Canvas _mainCanvas;
        private readonly Camera _mainCamera;
        private readonly List<UpdatedBaseCoreController> _statusItems;
        private FollowTransformTarget _followPlayerTarget;
        private IController _dogController;
        private IController _robodogController;

        // PORTED_RVA: 0x4ccdac8
        public FollowStatsController(
            StatusContainer container,
            GameManager manager,
            Transform playerTransform,
            SpeechController speechController,
            Canvas mainCanvas,
            Camera mainCamera)
        {
            _statusItems = new List<UpdatedBaseCoreController>();
            _dogController = BaseEmptyController.Instance;
            _robodogController = BaseEmptyController.Instance;
            _container = container;
            _manager = manager;
            _playerTransform = playerTransform;
            _speechController = speechController;
            _mainCanvas = mainCanvas;
            _mainCamera = mainCamera;
        }

        // PORTED_RVA: 0x4ccdc90
        protected override void OnActivate()
        {
            _statusItems.Add(CreateStatusItemController<ConsumableResource>(
                "defecate",
                _container.DefecateStatusContainer,
                "player_condition_pee",
                "player_condition_pissing"));
            _statusItems.Add(CreateStatusItemController<ConsumableResource>(
                "cleanliness",
                _container.CleanlinessStatusContainer,
                "player_condition_stink",
                "player_condition_stinking"));
            _statusItems.Add(CreateStatusItemController<ConsumableResource>(
                "hunger",
                _container.HungerStatusContainer,
                "player_condition_hungry",
                "player_condition_starving"));
            _statusItems.Add(CreateStatusItemController<ConsumableResource>(
                "thirst",
                _container.ThirstStatusContainer,
                "player_condition_thirsty",
                "player_condition_dying_of_thirst"));
            _statusItems.Add(CreateStatusItemController<LimitedResource>(
                "cold",
                _container.ColdStatusContainer,
                "player_condition_cold",
                "player_condition_freeze"));
            _statusItems.Add(CreateStatusItemController<LimitedResource>(
                "spore_poisoning",
                _container.SporePoisonStatusContainer,
                string.Empty,
                string.Empty));
            _statusItems.Add(CreateStatusItemController<LimitedResource>(
                "swamp_water",
                _container.SwampWaterStatusContainer,
                string.Empty,
                string.Empty));
            _statusItems.Add(CreateStatusItemController<LimitedResource>(
                "radiation_new",
                _container.StackableRadiationStatusContainer,
                string.Empty,
                string.Empty));

            _container.PlayerFollowUi.Init(_mainCanvas, _mainCamera);
            _followPlayerTarget = new FollowTransformTarget(_playerTransform);
            _container.PlayerFollowUi.Follow(_followPlayerTarget, 2f);
            _container.FollowNotifyController.Init(_manager.LoadManager);
            _container.FollowFishingNotifyController.Init(_manager);
            _container.FollowFishingChestNotifyController.Init(_manager);

            foreach (UpdatedBaseCoreController statusItem in _statusItems)
            {
                statusItem.Activate();
            }

            foreach (EffectStatusController effectStatusController in _container.EffectStatusControllers)
            {
                effectStatusController.Init(_manager);
            }
        }

        // PORTED_RVA: 0x66c8f8c
        private StatusItemController<T> CreateStatusItemController<T>(
            string resourceId,
            StatusItemContainer container,
            string criticalTerm,
            string damageTerm,
            string statId = null,
            bool speakCriticalOnDecrease = false) where T : IResource
        {
            Player player = _manager.Player;
            T resource = player.Character.Stats.ContainsKey(resourceId)
                ? (T)player.Character.Stats[resourceId]
                : (T)player.Resources[resourceId];

            if (statId == null)
            {
                statId = resource.Id;
            }

            AvatarDescription avatarDescription = player.Character.AvatarDescription;
            IAmount criticalAmount = avatarDescription.StatCriticals[statId];
            IAmount damageAmount = avatarDescription.StatDamage[statId];

            return new StatusItemController<T>(
                player.Context,
                container,
                _playerTransform,
                resource,
                criticalAmount,
                damageAmount,
                _speechController,
                criticalTerm,
                damageTerm,
                speakCriticalOnDecrease);
        }

        // PORTED_RVA: 0x4cce5d8
        protected override void OnUpdate(double deltaTime)
        {
            foreach (UpdatedBaseCoreController statusItem in _statusItems)
            {
                statusItem.Update(deltaTime);
            }

            if (_dogController is UpdatedBaseCoreController dogController)
            {
                dogController.Update(deltaTime);
            }

            if (_robodogController is UpdatedBaseCoreController robodogController)
            {
                robodogController.Update(deltaTime);
            }

            foreach (EffectStatusController effectStatusController in _container.EffectStatusControllers)
            {
                effectStatusController.UpdateStatus(deltaTime);
            }
        }

        // PORTED_RVA: 0x4cce8c4
        public void AttachDog(Transform root)
        {
            _dogController.Deactivate();
            _dogController = CreateStatusItemController<LimitedResource>(
                "dog_energy",
                _container.DogWearinessStatusContainer,
                "dog_condition_tired",
                "dog_condition_tired_stops_attack",
                "pet_show_energy");
            _dogController.Activate();
            _container.DogFollowUi.Init(_mainCanvas, _mainCamera);
            _container.DogFollowUi.Follow(new FollowTransformTarget(root, true), 2f);
        }

        // PORTED_RVA: 0x4cceae8
        public void DetachDog()
        {
            _dogController.Deactivate();
            _container.DogFollowUi.Dispose();
        }

        // PORTED_RVA: 0x4cceba4
        public void AttachRobodog(Transform root)
        {
            _robodogController.Deactivate();
            _robodogController = CreateStatusItemController<LimitedResource>(
                "robodog_energy",
                _container.RobodogWearinessStatusContainer,
                "robodog_hud_hint_charge_low_level",
                "robodog_hud_hint_robodog_need_charge",
                "robodog_show_energy",
                true);
            _robodogController.Activate();
            _container.RobodogFollowUi.Init(_mainCanvas, _mainCamera);
            _container.RobodogFollowUi.Follow(new FollowTransformTarget(root, true), 2f);
        }

        // PORTED_RVA: 0x4ccedc8
        public void DetachRobodog()
        {
            _robodogController.Deactivate();
            _container.RobodogFollowUi.Dispose();
        }

        // PORTED_RVA: 0x4ccee84
        public void SetVisible(bool state)
        {
            _container.StatusCanvasGroup.alpha = state ? 1f : 0f;
        }

        // PORTED_RVA: 0x4cceeb8
        public void Notify(Notify notify, bool isLimited)
        {
            if (isLimited)
            {
                _container.FollowNotifyController.NotifyLimited(notify);
            }
            else
            {
                _container.FollowNotifyController.Notify(notify);
            }
        }

        // PORTED_RVA: 0x4ccef24
        public void NotifyFish(string text, string icon, float mass, bool isRecord, int grade, float points, bool isFullNotification = true)
        {
            _container.FollowFishingNotifyController.Show(text, icon, mass, isRecord, grade, points, isFullNotification);
        }

        // PORTED_RVA: 0x4ccef4c
        public void NotifyChest(string text, string icon, float delay)
        {
            _container.FollowFishingChestNotifyController.Show(text, icon, delay);
        }

        // PORTED_RVA: 0x4ccef6c
        protected override void OnDeactivate()
        {
            DetachDog();
            DetachRobodog();
            _container.PlayerFollowUi.Dispose();
            _followPlayerTarget.Dispose();
            foreach (UpdatedBaseCoreController statusItem in _statusItems)
            {
                statusItem.Deactivate();
            }

            _statusItems.Clear();
            _container.FollowNotifyController.Dispose();
            _container.FollowFishingNotifyController.Dispose();
            _container.FollowFishingChestNotifyController.Dispose();
            foreach (EffectStatusController effectStatusController in _container.EffectStatusControllers)
            {
                effectStatusController.Dispose();
            }
        }
    }
}

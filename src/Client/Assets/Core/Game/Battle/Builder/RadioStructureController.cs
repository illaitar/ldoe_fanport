// PORTED_CLASS: Assets.Core.Game.Battle.Builder.RadioStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Any.HpHud;
using Assets.Core.Game.Battle.NotifyMarkers;
using Assets.Core.Game.Dialogs.Radio;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Battle.Builder
{
    public class RadioStructureController : CollectionStructureController
    {
        private NotifyMarkerController _radioNotify;
        private MainUiHudLocationObjectController _hpBar;
        private Coroutine _coroutine;
        private Arguments _arguments;
        private ISoundUnit _sound;
        private IFurnitureBuildingDescription _furnitureDescription;
        private RadioEventsModel _radioEventsModel;

        // PORTED_RVA: 0x4c42c44
        public override string ControllerTag
        {
            get
            {
                if (IsSiege)
                {
                    return "furniture";
                }

                string baseTag = base.ControllerTag;
                return Building.IsBroken ? "repair_furniture" : baseTag;
            }
        }

        // PORTED_RVA: 0x4c42cb4
        protected override void OnAttach()
        {
            base.OnAttach();
            _arguments = new Arguments();
            _arguments.AddEntity("location", BuilderController.LocationModel);
            var radioView = new RadioDialogViewDescription(Manager.References.Dialogs["radio"].Params);
            _radioEventsModel = new RadioEventsModel(Manager, radioView);
            StartFindingMessage();
            if (BuildingCollection.IsBuilt)
            {
                StopSound();
                PlaySound();
            }
            _furnitureDescription = Building.GetTypedDescription<IFurnitureBuildingDescription>();
            BuilderController.LocationModel.TriggerChanged += OnLocationTriggerChanged;
            Building.HealthChanged += OnHealthChanged;
            RefreshHpBar();
        }

        // PORTED_RVA: 0x4c43420
        private void OnHealthChanged(IBuilding building)
        {
            if (_hpBar == null)
            {
                return;
            }

            var location = BuilderController.LocationModel;
            _hpBar.UpdateHp(building.GetHealth(location), building.GetMaxHealth(location));
        }

        // PORTED_RVA: 0x4c435a8
        private void OnLocationTriggerChanged(string triggerId, bool value)
        {
            if (triggerId == _furnitureDescription.HpBarTrigger)
            {
                RefreshHpBar();
            }
        }

        // PORTED_RVA: 0x4c432bc
        private void RefreshHpBar()
        {
            if (Building == null ||
                string.IsNullOrEmpty(_furnitureDescription.HpBarTrigger) ||
                !BuilderController.LocationModel.CheckTrigger(_furnitureDescription.HpBarTrigger))
            {
                ReleaseHpBar();
                return;
            }

            InstantiateHpBar();
        }

        // PORTED_RVA: 0x4c43678
        private void InstantiateHpBar()
        {
            if (_hpBar != null)
            {
                return;
            }

            var location = BuilderController.LocationModel;
            _hpBar = Manager.CacheManager.Take<MainUiHudLocationObjectController>(CacheType.Object, "location_object_hp_bar");
            _hpBar.Init(
                Manager.ModelView.ViewContext,
                CachedTransform,
                _furnitureDescription.HpBarOffset,
                Building.GetHealth(location),
                Building.GetMaxHealth(location));
        }

        // PORTED_RVA: 0x4c43924
        private void ReleaseHpBar()
        {
            if (_hpBar != null)
            {
                _hpBar.Dispose();
            }
            _hpBar = null;
        }

        // PORTED_RVA: 0x4c439b0
        public override bool CheckUse(CharacterModel model = default)
        {
            if (Building == null)
            {
                return false;
            }

            if (_furnitureDescription.UseRequirement != null &&
                !_furnitureDescription.UseRequirement.Check(Building, _arguments))
            {
                return false;
            }

            if (BattleController.IsHome)
            {
                return true;
            }

            if (!IsSiege || Building.IsBroken)
            {
                return false;
            }

            return _furnitureDescription.DamageRequirement.Check(Building, _arguments);
        }

        // PORTED_RVA: 0x4c43c8c
        protected override void OnCollectionIsCompleted()
        {
            base.OnCollectionIsCompleted();
            Manager.SoundManager.PlaySound("sounds_other_hard_craft_complete");
            StartFindingMessage();
            StopSound();
            PlaySound();
        }

        // PORTED_RVA: 0x4c43084
        private void StartFindingMessage()
        {
            if (_coroutine == null && BuilderController.BattleController.IsHome && BuildingCollection.IsBuilt)
            {
                _coroutine = StartCoroutine(FindMessage());
            }
        }

        // PORTED_RVA: 0x4c43d0c
        private IEnumerator FindMessage()
        {
            while (true)
            {
                bool dialogOpened = LdoePlayerPrefs.HasKey("radio_dialog_opened");
                int notifyCounts = _radioEventsModel.GetNotifyCounts(_arguments);
                if (!dialogOpened || notifyCounts > 0)
                {
                    InstantiateNotify();
                }
                else
                {
                    ReleaseNotify();
                }

                if (_radioNotify != null)
                {
                    _radioNotify.Container.TextLabel.enabled = dialogOpened;
                    _radioNotify.Container.ImageAttention.enabled = !dialogOpened;
                    if (dialogOpened)
                    {
                        _radioNotify.Container.TextLabel.text = notifyCounts.ToString();
                    }
                }

                yield return new WaitForSeconds(1f);
            }
        }

        // PORTED_RVA: 0x4c43238
        private void PlaySound()
        {
            _sound = Manager.SoundManager.PlaySound("sounds_other_radio", Container.Transform, true);
        }

        // PORTED_RVA: 0x4c43180
        private void StopSound()
        {
            if (_sound == null)
            {
                return;
            }

            _sound.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4c43da0
        private void InstantiateNotify()
        {
            if (_radioNotify != null)
            {
                return;
            }

            var battleUiController = BuilderController.BattleController.BattleUiController;
            _radioNotify = Manager.CacheManager.Take<NotifyMarkerController>(CacheType.Object, "radio_notify");
            _radioNotify.Init(Manager, battleUiController.MainCanvas, battleUiController.Container.MainCamera);
            _radioNotify.Show(CachedTransform, 1f, Vector3.up * 170f + Vector3.forward * 7f);
            if (_radioNotify.Container.SwitchAnimation != null)
            {
                _radioNotify.Container.SwitchAnimation.enabled = false;
            }
            if (_radioNotify.Container.TextLabel != null)
            {
                _radioNotify.Container.TextLabel.enabled = false;
            }
            if (_radioNotify.Container.ImageAttention != null)
            {
                _radioNotify.Container.ImageAttention.enabled = true;
            }
        }

        // PORTED_RVA: 0x4c43f98
        private void ReleaseNotify()
        {
            if (_radioNotify != null)
            {
                _radioNotify.Dispose();
            }
            _radioNotify = null;
        }

        // PORTED_RVA: 0x4c44024
        public override void Dispose()
        {
            StopSound();
            ReleaseNotify();
            ReleaseHpBar();
            BuilderController.LocationModel.TriggerChanged -= OnLocationTriggerChanged;
            if (Building != null)
            {
                Building.HealthChanged -= OnHealthChanged;
            }
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }
            _coroutine = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4c441c4
        public RadioStructureController()
        {
        }
    }
}

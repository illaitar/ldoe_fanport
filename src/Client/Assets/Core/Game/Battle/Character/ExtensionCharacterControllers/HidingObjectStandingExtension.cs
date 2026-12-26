// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.HidingObjectStandingExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Ecs.System;
using Assets.Core.Game.Battle.Character.Dissolvers;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Avatar.View;
using Client.Models.Common;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class HidingObjectStandingExtension : CharacterExtensionBase<HidingObjectStandingExtensionDescription>
    {
        private enum BushSoundState
        {
            Empty = 0,
            Stand = 1,
            Run = 2,
            Walk = 3,
        }

        private readonly CharacterContainer _characterContainer;
        private readonly IArguments _arguments;
        private readonly List<Renderer> _emptyList;
        private readonly int _visibilityValueSolid;
        private readonly int _visibilityValueTransparent;
        private readonly bool _isPlayer;
        private int _visibilityValue;
        private Dissolver _characterDissolver;
        private Dissolver _weaponDissolver;
        private readonly string _bushRunSound;
        private string _bushWalkingSound;
        private float _bushSoundFadingTime;
        private ISoundUnit _currentBushSound;
        private BushSoundState _currentBushSoundState;

        // PORTED_RVA: 0x4bd2a68
        public HidingObjectStandingExtension(GameManager manager, BattleController battleController, CharacterController controller, HidingObjectStandingExtensionDescription description)
            : base(manager, battleController, controller, description)
        {
            _arguments = new Arguments();
            _emptyList = new List<Renderer>(0);
            _visibilityValueSolid = 0;
            _visibilityValueTransparent = 1;
            _bushRunSound = "audio_sounds_bush_sounds";
            _bushWalkingSound = "audio_sounds_bush_sounds_invis";
            _bushSoundFadingTime = 0.15f;
            _characterContainer = _controller.CharacterContainer;
            _isPlayer = _controller.Model.IsPlayerCreated;
        }

        // PORTED_RVA: 0x4bd2c10
        protected override void OnActivate()
        {
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            CommonRateSystem<IUpdated> system = _manager.Engine.GetSystem<CommonRateSystem<IUpdated>>("common_rate_system");
            _characterDissolver = new Dissolver(loader, system);
            _characterDissolver.Activate();
            if (!_isPlayer)
            {
                _characterDissolver.RegisterRenderers(_controller.CharacterContainer.Renderers);
            }
            _weaponDissolver = new Dissolver(loader, system);
            _weaponDissolver.Activate();
            RegisterWeaponMesh();
            _controller.ModelView.WeaponUpdated += OnWeaponUpdated;
        }

        // PORTED_RVA: 0x4bd302c
        private void OnWeaponUpdated()
        {
            RegisterWeaponMesh();
            if (_visibilityValue == _visibilityValueSolid)
            {
                _weaponDissolver.RegisterDissolveRequest(0f, 1f, false);
                _controller.TriggerTransparencyEvent(false, 0f);
            }
            else if (_visibilityValue == _visibilityValueTransparent)
            {
                _weaponDissolver.RegisterDissolveRequest(0f, 0f, true);
                _controller.TriggerTransparencyEvent(true, 0f);
            }
        }

        // PORTED_RVA: 0x4bd2fa4
        private void RegisterWeaponMesh()
        {
            List<Renderer> renderers = _controller.CharacterContainer.AnimatorController.IsWeaponControllerActivated
                ? _controller.CharacterContainer.AnimatorController.WeaponContainer.WeaponGenerationView.MeshRenderers
                : _emptyList;
            _weaponDissolver.RegisterRenderers(renderers);
        }

        // PORTED_RVA: 0x4bd3180
        protected override void OnUpdate(double deltaTime)
        {
            if (_controller.Model.HidingObjectsDataInstance.IsInsideHidingObject() && _description.InvisibilityLevel != _visibilityValueSolid)
            {
                if (_description.InvisibilityLevel == _visibilityValueTransparent || _controller.Model.IsDead)
                {
                    _arguments.Set("source", _manager.Player.Character);
                    _arguments.Set("target", _controller.Model);
                    bool isVisible = _controller.Model.IsDead
                        ? _description.DeadVisibilityRequirement.Check(_manager.Player.Character, _arguments)
                        : _description.AliveVisibilityRequirement.Check(_manager.Player.Character, _arguments);
                    if (isVisible)
                    {
                        ApplyVisibility();
                    }
                    else
                    {
                        ApplyInvisibility();
                    }
                }
                else
                {
                    ApplyVisibility();
                }
            }
            else
            {
                ApplyVisibility();
            }
            PlayBushSound();
        }

        // PORTED_RVA: 0x4bd34d8
        private void ApplyVisibility()
        {
            if (_visibilityValue == _visibilityValueSolid)
            {
                return;
            }
            _visibilityValue = _visibilityValueSolid;
            _characterDissolver.RegisterDissolveRequest(_description.VisibilityAnimationDuration, 1f, false);
            PrepareMinimapIconForTransparency(true);
            if (_controller.CharacterContainer.TextNameGameObject)
            {
                _controller.CharacterContainer.TextNameGameObject.SetSafeActive(!_controller.Model.IsDead && !_controller.AvatarViewDescription.HideName);
            }
            _weaponDissolver.RegisterDissolveRequest(_description.VisibilityAnimationDuration, 1f, false);
            _controller.TriggerTransparencyEvent(false, _description.VisibilityAnimationDuration);
        }

        // PORTED_RVA: 0x4bd3638
        private void ApplyInvisibility()
        {
            if (_visibilityValue == _visibilityValueTransparent)
            {
                return;
            }
            _visibilityValue = _visibilityValueTransparent;
            _characterDissolver.RegisterDissolveRequest(_description.InvisibilityAnimationDuration, 0f, true);
            PrepareMinimapIconForTransparency(_controller.IsDead);
            if (_controller.CharacterContainer.TextNameGameObject)
            {
                _controller.CharacterContainer.TextNameGameObject.SetSafeActive(false);
            }
            _weaponDissolver.RegisterDissolveRequest(_description.InvisibilityAnimationDuration, 0f, true);
            _controller.TriggerTransparencyEvent(true, _description.InvisibilityAnimationDuration);
        }

        // PORTED_RVA: 0x4bd3a70
        private void PrepareMinimapIconForTransparency(bool isVisible)
        {
            if (!isVisible)
            {
                if (_characterContainer.MiniMapIconLoot != null)
                {
                    _characterContainer.MiniMapIconLoot.SetSafeActive(false);
                }
                if (_characterContainer.MiniMapIconCustom != null)
                {
                    _characterContainer.MiniMapIconCustom.SetSafeActive(false);
                }
                if (_characterContainer.MiniMapIconTombstone != null)
                {
                    _characterContainer.MiniMapIconTombstone.SetSafeActive(false);
                }
                if (_characterContainer.MiniMapIconLive != null)
                {
                    _characterContainer.MiniMapIconLive.SetSafeActive(false);
                }
                return;
            }
            if (!_controller.IsDead)
            {
                if (_characterContainer.MiniMapIconCustom != null)
                {
                    _characterContainer.MiniMapIconCustom.SetSafeActive(true);
                }
                else if (_characterContainer.MiniMapIconLive != null)
                {
                    _characterContainer.MiniMapIconLive.SetSafeActive(true);
                }
                return;
            }
            bool hasLoot = !_controller.Model.Inventories.IsEmpty();
            if (_controller.Model.IsPlayerCreated)
            {
                if (_controller.CharacterContainer.MiniMapIconTombstone != null)
                {
                    _controller.CharacterContainer.MiniMapIconTombstone.SetSafeActive(hasLoot);
                }
            }
            else if (_controller.CharacterContainer.MiniMapIconLoot != null)
            {
                _controller.CharacterContainer.MiniMapIconLoot.SetSafeActive(hasLoot);
            }
        }

        // PORTED_RVA: 0x4bd3764
        private void PlayBushSound()
        {
            if (!_controller.Model.HidingObjectsDataInstance.IsInsideHidingObject())
            {
                _currentBushSoundState = BushSoundState.Empty;
                if (_currentBushSound != null)
                {
                    _currentBushSound.Stop(_bushSoundFadingTime);
                    _currentBushSound = null;
                }
                return;
            }
            float speed = _controller.Model.CurrentSpeed;
            if (speed <= 0.1f && speed < 0.5f)
            {
                if (_currentBushSoundState == BushSoundState.Stand)
                {
                    return;
                }
                _currentBushSoundState = BushSoundState.Stand;
                if (_currentBushSound != null)
                {
                    _currentBushSound.Stop(_bushSoundFadingTime);
                }
                return;
            }
            if (speed >= 0.5f)
            {
                if (_currentBushSoundState == BushSoundState.Run)
                {
                    return;
                }
                _currentBushSoundState = BushSoundState.Run;
                if (_currentBushSound != null)
                {
                    _currentBushSound.Stop(_bushSoundFadingTime);
                }
                _currentBushSound = _manager.SoundManager.PlaySound(_bushRunSound, _controller.CharacterContainer.Transfrom, true, 0f, SoundPriority.Unimportant);
                return;
            }
            if (_currentBushSoundState == BushSoundState.Walk)
            {
                return;
            }
            _currentBushSoundState = BushSoundState.Walk;
            if (_currentBushSound != null)
            {
                _currentBushSound.Stop(_bushSoundFadingTime);
            }
            _currentBushSound = _manager.SoundManager.PlaySound(_bushWalkingSound, _controller.CharacterContainer.Transfrom, true, 0f, SoundPriority.Unimportant);
        }

        // PORTED_RVA: 0x4bd3d18
        protected override void OnDeactivate()
        {
            if (_currentBushSound != null)
            {
                _currentBushSound.Stop();
            }
            _currentBushSound = null;
            _controller.ModelView.WeaponUpdated -= OnWeaponUpdated;
            _characterDissolver.Deactivate();
            _weaponDissolver.Deactivate();
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Battle.Location.Campfires.CampfireController
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Characters;
using Assets.Core.Models.LocationCampfires;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Campfires
{
    public class CampfireController : ControllerBase, IUseTargetController, ITargetController, ILocationObjectTargetController, ILocationObjectViewController
    {
        public CampfireContainer Container;
        private GameManager _manager;
        private ISoundUnit _sound;
        private Coroutine _coroutineFire;
        private readonly HashSet<CharacterModel> _charactersInsideArea = new HashSet<CharacterModel>();
        private Material _material;
        private LocationObjectController _locationObjectController;

        // PORTED_RVA: 0x4b837a8
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4b828a0
        public ILocationObject LocationObject => Campfire;

        // PORTED_RVA: 0x4b828a8
        public LocationCampfire Campfire { get; private set; }

        // PORTED_RVA: 0x4b83a20
        public float Radius => Container.UseCollider.radius;

        // PORTED_RVA: 0x4b83a44
        public string ControllerTag => "campfire";

        // PORTED_RVA: 0x4b82b9c
        public Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4b83a84
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4b82bb4
        public Collider Collider => Container.UseCollider;

        // PORTED_RVA: 0x4b828b8
        public void Init(BattleContext context, GameManager manager, LocationCampfire campfire)
        {
            _manager = manager;
            Campfire = campfire;
            Campfire.SetPosition(Container.UseTransform.position);
            Campfire.SetBounds(Container.UseCollider.bounds);
            _locationObjectController = new LocationObjectController(Campfire, context);
            _locationObjectController.Init();
            Campfire.Enabled += OnCampfireStarted;
            Container.CampfireArea.OnEnterArea += OnEnterArea;
            Container.CampfireArea.OnLeaveArea += OnLeaveArea;
            _material = UnityEngine.Object.Instantiate(Container.LightRendererMaterial);
            Container.LightRenderer.material = _material;
            Enable(Campfire.Check());
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4b830f8
        public void SetPosition(Vector3 position)
        {
            Container.UseTransform.position = position;
            Campfire.SetPosition(Container.UseTransform.position);
            Campfire.SetBounds(Container.UseCollider.bounds);
        }

        // PORTED_RVA: 0x4b831a4
        public void SetRotaion(Quaternion rotation)
        {
            Container.UseTransform.rotation = rotation;
        }

        // PORTED_RVA: 0x4b831c8
        private void OnEnterArea(CharacterModel character)
        {
            if (Campfire.Check())
            {
                Campfire.Description.EnterTriggerReward.Award(character);
            }

            _charactersInsideArea.Add(character);
        }

        // PORTED_RVA: 0x4b832c4
        private void OnLeaveArea(CharacterModel character)
        {
            if (Campfire.Check())
            {
                Campfire.Description.LeaveTriggerReward.Award(character);
            }

            _charactersInsideArea.Remove(character);
        }

        // PORTED_RVA: 0x4b833c0
        private void OnCampfireStarted(LocationCampfire campfire)
        {
            Enable(true);
        }

        // PORTED_RVA: 0x4b82bcc
        private void Enable(bool value)
        {
            foreach (GameObject enableObject in Container.EnableObjects)
            {
                enableObject.SetSafeActive(value);
            }

            foreach (ParticleSystem enableParticle in Container.EnableParticles)
            {
                if (value)
                {
                    enableParticle.Play();
                }
                else
                {
                    enableParticle.Stop();
                }
            }

            _material.SetFloat("_EmitValue", value ? 1f : 0f);

            foreach (CharacterModel character in _charactersInsideArea)
            {
                if (value)
                {
                    Campfire.Description.EnterTriggerReward.Award(character);
                }
                else
                {
                    Campfire.Description.LeaveTriggerReward.Award(character);
                }
            }

            StopSound();
            if (value)
            {
                PlaySound();
                _coroutineFire = StartCoroutine(Fire());
            }
        }

        // PORTED_RVA: 0x4b83500
        private IEnumerator Fire()
        {
            while (Campfire.Check())
            {
                yield return new WaitForSeconds(1f);
            }

            Enable(false);
        }

        // PORTED_RVA: 0x4b83480
        private void PlaySound()
        {
            _sound = _manager.SoundManager.PlaySound("sounds_other_fire", Container.UseTransform);
        }

        // PORTED_RVA: 0x4b833c8
        private void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
                _sound = null;
            }
        }

        // PORTED_RVA: 0x4b83594
        public override void Dispose()
        {
            IsInitialized = false;
            Campfire.Enabled -= OnCampfireStarted;
            Container.CampfireArea.OnEnterArea -= OnEnterArea;
            Container.CampfireArea.OnLeaveArea -= OnLeaveArea;
            _charactersInsideArea.Clear();
            UnityEngine.Object.Destroy(_material);
            _manager = null;
            StopSound();
            if (_coroutineFire != null)
            {
                StopCoroutine(_coroutineFire);
            }

            _coroutineFire = null;
            _locationObjectController?.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4b83908
        public bool ResourceCheckerContainsPoint(Vector3 point)
        {
            if (Container.ResourceChecker == null)
            {
                return false;
            }

            return Container.ResourceChecker.bounds.Contains(point);
        }

        // PORTED_RVA: 0x4b839f8
        public bool CheckUse(CharacterModel model = null)
        {
            return !Campfire.Check();
        }

        // PORTED_RVA: 0x4b83a94
        public CampfireController()
        {
        }
    }
}

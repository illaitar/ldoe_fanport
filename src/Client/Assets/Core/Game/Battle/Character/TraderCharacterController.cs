// PORTED_CLASS: Assets.Core.Game.Battle.Character.TraderCharacterController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Client.Models.References;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class TraderCharacterController : CharacterController
    {
        private List<SkinnedMeshRenderer> _rendererList;
        private int _hitCounter;
        private readonly List<WeaponGenerationView> _generationViews;
        private CharacterGenerationData _currentView;

        // PORTED_RVA: 0x4bc929c
        protected override void OnInit()
        {
            base.OnInit();
            _rendererList = new List<SkinnedMeshRenderer>
            {
                CharacterContainer.MeshRenderer
            };
            UpdateBodyparts();
            Model.OnHit += OnHit;
            _manager.Player.Character.OnHit += OnHitPlayer;
            InitAggression();
            GenerateWeapon();
        }

        // PORTED_RVA: 0x4bca474
        private async void GenerateWeapon()
        {
            if (CharacterContainer.AnimatorController.CurrentWeapon == null)
            {
                return;
            }
            _generationViews.Clear();
            WeaponGenerationController weaponGeneration = _manager.GameSceneManager.CurrentScene.SceneController.WeaponGeneration;
            if (CharacterContainer.AnimatorController.IsWeaponControllerActivated)
            {
                _generationViews.Add(CharacterContainer.AnimatorController.CurrentWeapon.WeaponContainer.WeaponGenerationView);
            }
            List<KeyValuePair<WeaponGenerationView, bool>> views = new List<KeyValuePair<WeaponGenerationView, bool>>();
            foreach (WeaponGenerationView view in _generationViews)
            {
                views.Add(new KeyValuePair<WeaponGenerationView, bool>(view, true));
            }
            if (Model.WeaponStack != null && Model.WeaponStack is WeaponInventoryStack weaponStack)
            {
                await weaponGeneration.GenerateWeaponAsync(views, new WeaponGenerationData(Model, weaponStack, string.Empty), true);
            }
        }

        // PORTED_RVA: 0x4bca51c
        protected virtual void InitAggression()
        {
            if (Model.AggressionLevel < 3)
            {
                Model.AggressionLevel = 0;
            }
            else if (Model.AggressionLevel < 6)
            {
                ResetAgression();
            }
        }

        // PORTED_RVA: 0x4bca55c
        private void OnHitPlayer(CharacterModel character, int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
        {
            if (Model.AggressionLevel < 5 && --_hitCounter <= 0)
            {
                ResetAgression();
            }
        }

        // PORTED_RVA: 0x4bca5a0
        private void OnHit(CharacterModel character, int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
        {
            if (string.IsNullOrEmpty(avatarId))
            {
                return;
            }
            List<string> phrases = References.Instance.AvatarsView[character.AvatarDescription.Id].Phrases;
            switch (Model.AggressionLevel)
            {
                case 1:
                    if (phrases.Count >= 1)
                    {
                        _battleController.BattleUiController.Speech(CachedTransform, NotifyHudType.Neutral, NotifyHudPriority.Normal, phrases[0]);
                    }
                    break;
                case 2:
                    if (phrases.Count >= 2)
                    {
                        _battleController.BattleUiController.Speech(CachedTransform, NotifyHudType.Bad, NotifyHudPriority.Normal, phrases[1]);
                    }
                    break;
                case 3:
                    if (phrases.Count >= 3)
                    {
                        _battleController.BattleUiController.Speech(CachedTransform, NotifyHudType.Bad, NotifyHudPriority.Normal, phrases[2]);
                    }
                    break;
                case 4:
                    if (phrases.Count >= 4)
                    {
                        _battleController.BattleUiController.Speech(CachedTransform, NotifyHudType.Bad, NotifyHudPriority.Normal, phrases[3]);
                    }
                    _hitCounter += 3;
                    break;
            }
        }

        // PORTED_RVA: 0x4bca850
        protected virtual void ResetAgression()
        {
            Model.AggressionLevel = 3;
        }

        // PORTED_RVA: 0x4bca36c
        private void UpdateBodyparts()
        {
            _battleController.CharacterGenerationController.ReleaseBody(_currentView, true);
            _currentView = new CharacterGenerationData(_manager, ModelView, false, true, true);
            _currentView.SetRenderTextureSize(256);
            _battleController.CharacterGenerationController.GenerateBody(_rendererList, _currentView, true, true, true);
        }

        // PORTED_RVA: 0x4bc953c
        public override void Dispose()
        {
            Model.OnHit -= OnHit;
            _manager.Player.Character.OnHit -= OnHitPlayer;
            _battleController.CharacterGenerationController.ReleaseBody(_currentView, true);
            if (_rendererList != null)
            {
                _rendererList.Clear();
            }
            _rendererList = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4bc979c
        public TraderCharacterController()
        {
            _generationViews = new List<WeaponGenerationView>();
        }
    }
}

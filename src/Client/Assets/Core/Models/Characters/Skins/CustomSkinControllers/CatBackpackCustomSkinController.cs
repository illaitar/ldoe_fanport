// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.CatBackpackCustomSkinController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Ecs.System;
using Assets.Core.Game.Battle.Character.Dissolvers;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Characters.Skins.CustomSkinControllers.Containers;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour;
using Assets.Core.Models.Weapon;
using Client.Models.Common;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers
{
    public class CatBackpackCustomSkinController : BackpackCustomSkinController
    {
        private CatBackpackContainer _backPackContainer;
        private Animator _animator;
        private CharacterModel _catCharacter;
        private global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.StateMachineBehaviour _catBehaviour;
        private readonly IDictionary<string, CatReactionView> _reactions = new Dictionary<string, CatReactionView>();
        private CatReactionView _currentReactionView;
        private Dissolver _meshDissolver;

        // PORTED_RVA: 0x5e58590
        public CatBackpackCustomSkinController()
        {
        }

        // PORTED_RVA: 0x5e56e50
        protected override void OnInit()
        {
            IDictionary<string, object> customSettings = Skin.ViewDescription.CustomSettings;
            string prefabName = customSettings.GetString("prefab", string.Empty);
            BundleLoader loader = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>(prefabName);
            Vector3 positionOffset = customSettings.GetVector3("position_offset");
            Vector3 rotationOffset = customSettings.GetVector3("rotation_offset");
            float scale = Skin.ViewDescription.GetScale(_backpackCell);
            string avatarId = customSettings.GetString("avatar_id", string.Empty);
            IDictionary<string, object> reactionsNode = customSettings.GetNode("reactions");

            CreateBackpack(prefab, positionOffset, rotationOffset, scale);
            FillReactions(reactionsNode);
            AddCatBehaviour(avatarId);
            UpdateByNode(_catBehaviour.CurrentNode);

            BundleLoader dissolverLoader = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other);
            CommonRateSystem<IUpdated> commonRateSystem = _manager.Engine.GetSystem<CommonRateSystem<IUpdated>>("common_rate_system");
            _meshDissolver = new Dissolver(dissolverLoader, commonRateSystem);
            _meshDissolver.Activate();
            _meshDissolver.RegisterRenderers(new List<Renderer>(_backPackContainer.Renderers));

            Attach();
        }

        // PORTED_RVA: 0x5e579dc
        private void AddCatBehaviour(string avatarId)
        {
            AvatarDescription avatarDescription = _manager.References.Avatars[avatarId];
            _catCharacter = new CharacterModel("cat_backpack", avatarDescription, _manager.EntityContext, EmptyRaw.Default);
            _battleController.BattleContexts[_catCharacter] = _battleController.BattleContext;
            _catBehaviour = (global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.StateMachineBehaviour)((ExternalBehaviour)_catCharacter.Behaviour).Behaviour;
            _catBehaviour.Init(_catCharacter);
            _catBehaviour.Reset();
            _battleController.AiSystem.Add(_catCharacter);
        }

        // PORTED_RVA: 0x5e57500
        private void FillReactions(IDictionary<string, object> rawReactions)
        {
            _reactions.Clear();
            foreach (string key in rawReactions.Keys)
            {
                IDictionary<string, object> reactionNode = rawReactions.GetNode(key);
                string trigger = reactionNode.GetString("animation_trigger", string.Empty);
                List<string> sounds = reactionNode.GetStringList("sounds");
                _reactions[key] = new CatReactionView(key, trigger, sounds);
            }
        }

        // PORTED_RVA: 0x5e572f4
        private void CreateBackpack(GameObject prefab, Vector3 positionOffset, Vector3 rotationOffset, float scale)
        {
            GameObject instance = Object.Instantiate(prefab, _character.CharacterContainer.AnimatorController.CustomBackpackTransform);
            _backPackContainer = instance.GetComponent<CatBackpackContainer>();
            _backPackContainer.Transform.localPosition += positionOffset;
            _backPackContainer.Transform.localRotation = Quaternion.Euler(rotationOffset);
            _backPackContainer.Transform.localScale = Vector3.one * scale;
            _animator = _backPackContainer.Animator;
        }

        // PORTED_RVA: 0x5e57df8
        private void Attach()
        {
            _character.Model.OnHit += OnCharacterHit;
            _catBehaviour.NodeChanged += OnBehaviourChanged;
            _character.TransparencyEvent += OnTransparencyEvent;
        }

        // PORTED_RVA: 0x5e57ff0
        private void OnCharacterHit(CharacterModel character, int damage, Vector3 sourceposition, WeaponDescription weapondescription, int hitstate, string avatarid)
        {
            string key = string.IsNullOrEmpty(avatarid) ? "hunger_damage" : "damage";
            _catCharacter.SetVar(key, damage >= 0 ? (double)damage : 0.0);
        }

        // PORTED_RVA: 0x5e58088
        private void OnBehaviourChanged(string node)
        {
            UpdateByNode(node);
            _catCharacter.SetVar("damage", 0.0);
            _catCharacter.SetVar("hunger_damage", 0.0);
        }

        // PORTED_RVA: 0x5e57cc8
        private void UpdateByNode(string node)
        {
            string currentId = _currentReactionView != null ? _currentReactionView.Id : null;
            if (currentId != node && _reactions.TryGetValue(node, out CatReactionView reaction))
            {
                _currentReactionView?.Stop();
                reaction.Play(_manager.SoundManager, _animator, _backPackContainer.Transform);
                _currentReactionView = reaction;
            }
        }

        // PORTED_RVA: 0x5e582b4
        private void OnTransparencyEvent(bool isTransparent, float period)
        {
            _meshDissolver.RegisterDissolveRequest(period, isTransparent ? 0f : 1f, isTransparent);
        }

        // PORTED_RVA: 0x5e582dc
        private void Detach()
        {
            _character.Model.OnHit -= OnCharacterHit;
            _catBehaviour.NodeChanged -= OnBehaviourChanged;
            _character.TransparencyEvent -= OnTransparencyEvent;
        }

        // PORTED_RVA: 0x5e58470
        protected override void OnDispose()
        {
            Detach();
            _currentReactionView?.Stop();
            _battleController.AiSystem.Remove(_catCharacter);
            _catBehaviour.Dispose(_catCharacter);
            _meshDissolver.Deactivate();
            _battleController.BattleContexts.Remove(_catCharacter);
            Object.Destroy(_backPackContainer.gameObject);
        }
    }
}

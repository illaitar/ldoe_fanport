// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.SmilingBackpackCustomSkinController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Characters.Skins.CustomSkinControllers.Containers;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers
{
    public class SmilingBackpackCustomSkinController : BackpackCustomSkinController
    {
        private SmilingBackpackContainer _backPackContainer;
        private CharacterModel _backpackCharacter;
        private global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.StateMachineBehaviour _aiBehaviour;
        private readonly IDictionary<string, SmilingBackpackReactionView> _reactions = new Dictionary<string, SmilingBackpackReactionView>();
        private SmilingBackpackReactionView _currentReactionView;
        private readonly BundleLoader _loader = new BundleLoader(string.Empty);

        // PORTED_RVA: 0x5e5b1bc
        public SmilingBackpackCustomSkinController()
        {
        }

        // PORTED_RVA: 0x5e59db4
        protected override void OnInit()
        {
            IDictionary<string, object> customSettings = Skin.ViewDescription.CustomSettings;
            string prefabName = customSettings.GetString("prefab", string.Empty);
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>(prefabName);
            Vector3 positionOffset = customSettings.GetVector3("position_offset");
            Vector3 rotationOffset = customSettings.GetVector3("rotation_offset");
            float scale = Skin.ViewDescription.GetScale(_backpackCell);
            string avatarId = customSettings.GetString("avatar_id", string.Empty);
            IDictionary<string, object> reactionsNode = customSettings.GetNode("reactions");

            CreateBackpack(prefab, positionOffset, rotationOffset, scale);
            FillReactions(customSettings, reactionsNode);
            AddAiBehaviour(avatarId);
            UpdateByNode(_aiBehaviour.CurrentNode);
            Attach();
        }

        // PORTED_RVA: 0x5e5a7c8
        private void AddAiBehaviour(string avatarId)
        {
            AvatarDescription avatarDescription = _manager.References.Avatars[avatarId];
            _backpackCharacter = new CharacterModel("smiling_backpack", avatarDescription, _manager.EntityContext, EmptyRaw.Default);
            _battleController.BattleContexts[_backpackCharacter] = _battleController.BattleContext;
            _aiBehaviour = (global::Assets.Core.Models.DomainSpecificLanguage.Behaviour.StateMachineBehaviour)((ExternalBehaviour)_backpackCharacter.Behaviour).Behaviour;
            _aiBehaviour.Init(_backpackCharacter);
            _aiBehaviour.Reset();
            _battleController.AiSystem.Add(_backpackCharacter);
        }

        // PORTED_RVA: 0x5e5a2b0
        private void FillReactions(IDictionary<string, object> settings, IDictionary<string, object> rawReactions)
        {
            string shaderTextureKey = settings.GetString("shader_texture_key", string.Empty);
            _reactions.Clear();
            foreach (string key in rawReactions.Keys)
            {
                string texturePath = rawReactions.GetNode(key).GetString("texture", string.Empty);
                Texture texture = _loader.Get<Texture>(texturePath);
                _reactions[key] = new SmilingBackpackReactionView(key, shaderTextureKey, texture);
            }
        }

        // PORTED_RVA: 0x5e5a0c0
        private void CreateBackpack(GameObject prefab, Vector3 positionOffset, Vector3 rotationOffset, float scale)
        {
            GameObject instance = Object.Instantiate(prefab, _character.CharacterContainer.AnimatorController.CustomBackpackTransform);
            _backPackContainer = instance.GetComponent<SmilingBackpackContainer>();
            _backPackContainer.Transform.localPosition += positionOffset;
            _backPackContainer.Transform.localRotation = Quaternion.Euler(rotationOffset);
            _backPackContainer.Transform.localScale = Vector3.one * scale;
        }

        // PORTED_RVA: 0x5e5abc8
        private void Attach()
        {
            _character.Model.OnHit += OnCharacterHit;
            _aiBehaviour.NodeChanged += OnBehaviourChanged;
        }

        // PORTED_RVA: 0x5e5add8
        private void OnCharacterHit(CharacterModel character, int damage, Vector3 sourceposition, WeaponDescription weapondescription, int hitstate, string avatarid)
        {
            string key = string.IsNullOrEmpty(avatarid) ? "hunger_damage" : "damage";
            _backpackCharacter.SetVar(key, damage >= 0 ? (double)damage : 0.0);
        }

        // PORTED_RVA: 0x5e5ae70
        private void OnBehaviourChanged(string node)
        {
            UpdateByNode(node);
            _backpackCharacter.SetVar("damage", 0.0);
            _backpackCharacter.SetVar("hunger_damage", 0.0);
        }

        // PORTED_RVA: 0x5e5aab4
        private void UpdateByNode(string node)
        {
            string currentId = _currentReactionView != null ? _currentReactionView.Id : null;
            if (currentId != node && _reactions.TryGetValue(node, out SmilingBackpackReactionView reaction))
            {
                reaction.Play(_backPackContainer.Renderer);
                _currentReactionView = reaction;
            }
        }

        // PORTED_RVA: 0x5e5af68
        private void Detach()
        {
            _character.Model.OnHit -= OnCharacterHit;
            _aiBehaviour.NodeChanged -= OnBehaviourChanged;
        }

        // PORTED_RVA: 0x5e5b0a0
        protected override void OnDispose()
        {
            Detach();
            _loader.ReleaseAll();
            _battleController.AiSystem.Remove(_backpackCharacter);
            _aiBehaviour.Dispose(_character.Model);
            _battleController.BattleContexts.Remove(_backpackCharacter);
            Object.Destroy(_backPackContainer.gameObject);
        }
    }
}

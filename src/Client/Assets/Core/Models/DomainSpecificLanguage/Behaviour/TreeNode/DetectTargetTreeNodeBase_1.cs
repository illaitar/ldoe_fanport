// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DetectTargetTreeNodeBase`1
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class DetectTargetTreeNodeBase<TDescription> : BehaviourTreeNode<TDescription>
        where TDescription : class, IDetectTargetTreeNodeDescription
    {
        private HashSet<CharacterModel> _targetCharacters;
        private Arguments.Arguments _arguments;

        // PORTED_RVA: 0x82ca7b0
        protected DetectTargetTreeNodeBase()
        {
        }

        // PORTED_RVA: 0x82c9284
        protected override void OnInit()
        {
            base.OnInit();
            if (_arguments == null)
            {
                _arguments = new Arguments.Arguments();
            }
        }

        // PORTED_RVA: 0x82c9318
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            _arguments.Set("source", (Entity.IEntity)behaviourOwner);
            if (!TryGetTarget(player, location, behaviourOwner, out CharacterModel target))
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if (target == player.Character)
            {
                behaviourOwner.SetPlayerTarget();
            }
            else
            {
                behaviourOwner.SetTarget(location.Characters.GetIndex(target));
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x82c9470
        protected virtual bool CheckTarget(CharacterModel possibleTarget, CharacterModel behaviourOwner)
        {
            _arguments.Set("target", (Entity.IEntity)possibleTarget);
            if (possibleTarget == behaviourOwner)
            {
                return false;
            }

            return _description.DetectRequirement.Check(possibleTarget, _arguments);
        }

        // PORTED_RVA: 0x82c9620
        private bool TryGetTarget(Player player, LocationModel location, CharacterModel behaviourOwner, out CharacterModel target)
        {
            target = null;
            CharacterModel playerCharacter = player.Character;
            if (_description.TargetOnlyPlayer)
            {
                if (CheckTarget(playerCharacter, behaviourOwner))
                {
                    target = playerCharacter;
                }
                return target != null;
            }

            if (TryGetTaggedTarget(location, behaviourOwner, out target))
            {
                return true;
            }

            HashSet<string> avatars = location.Context.References.ExternalBehaviorAvatars[_description.Avatars];
            if (_targetCharacters == null)
            {
                _targetCharacters = new HashSet<CharacterModel>(location.Characters.Count);
            }
            _targetCharacters.Clear();

            if (!_description.Inclusive)
            {
                if (!avatars.Contains(playerCharacter.AvatarDescription.Id))
                {
                    _targetCharacters.Add(playerCharacter);
                }

                foreach (KeyValuePair<string, HashSet<CharacterModel>> pair in location.Characters.CharactersByIDs)
                {
                    if (!avatars.Contains(pair.Key))
                    {
                        _targetCharacters.UnionWith(pair.Value);
                    }
                }
            }
            else
            {
                if (avatars.Contains(playerCharacter.AvatarDescription.Id))
                {
                    _targetCharacters.Add(playerCharacter);
                }

                foreach (string avatarId in avatars)
                {
                    if (location.Characters.CharactersByIDs.TryGetValue(avatarId, out HashSet<CharacterModel> set))
                    {
                        _targetCharacters.UnionWith(set);
                    }
                }
            }

            return TrySelectTarget(_targetCharacters, behaviourOwner, out target);
        }

        // PORTED_RVA: 0x82c9d40
        private bool TryGetTaggedTarget(LocationModel location, CharacterModel behaviourOwner, out CharacterModel target)
        {
            target = null;
            if (_description.Tags.Count == 0)
            {
                return false;
            }

            if (_targetCharacters == null)
            {
                _targetCharacters = new HashSet<CharacterModel>(location.Characters.Count);
            }
            _targetCharacters.Clear();

            foreach (string tag in _description.Tags)
            {
                if (location.Characters.CharactersByTags.TryGetValue(tag, out HashSet<CharacterModel> set))
                {
                    _targetCharacters.UnionWith(set);
                }
            }

            return TrySelectTarget(_targetCharacters, behaviourOwner, out target);
        }

        // PORTED_RVA: 0x82ca0f8
        private bool TrySelectTarget(HashSet<CharacterModel> characters, CharacterModel behaviourOwner, out CharacterModel target)
        {
            if (_description.RandomTarget)
            {
                return TryGetRandomTarget(characters, behaviourOwner, out target);
            }

            return TryGetClosestTarget(characters, behaviourOwner, out target);
        }

        // PORTED_RVA: 0x82ca1e8
        private bool TryGetRandomTarget(HashSet<CharacterModel> characters, CharacterModel behaviourOwner, out CharacterModel randomTarget)
        {
            randomTarget = null;
            int count = 0;
            foreach (CharacterModel candidate in characters)
            {
                if (CheckTarget(candidate, behaviourOwner))
                {
                    count++;
                    if (Random.Range(0, count) == 0)
                    {
                        randomTarget = candidate;
                    }
                }
            }

            return randomTarget != null;
        }

        // PORTED_RVA: 0x82ca390
        private bool TryGetClosestTarget(HashSet<CharacterModel> characters, CharacterModel behaviourOwner, out CharacterModel closestTarget)
        {
            closestTarget = null;
            float? minSqrDistance = null;
            foreach (CharacterModel candidate in characters)
            {
                if (!minSqrDistance.HasValue)
                {
                    if (CheckTarget(candidate, behaviourOwner))
                    {
                        float sqrDistance = (candidate.Position - behaviourOwner.Position).sqrMagnitude;
                        minSqrDistance = sqrDistance;
                        closestTarget = candidate;
                    }
                }
                else
                {
                    float sqrDistance = (candidate.Position - behaviourOwner.Position).sqrMagnitude;
                    if (sqrDistance < minSqrDistance.Value && CheckTarget(candidate, behaviourOwner))
                    {
                        minSqrDistance = sqrDistance;
                        closestTarget = candidate;
                    }
                }
            }

            return closestTarget != null;
        }

        // PORTED_RVA: 0x82ca710
        private void DisposeTargetCharacters()
        {
            if (_targetCharacters != null)
            {
                _targetCharacters.Clear();
            }
            _targetCharacters = null;
        }

        // PORTED_RVA: 0x82ca76c
        protected override void OnDispose()
        {
            base.OnDispose();
            DisposeTargetCharacters();
            if (_arguments != null)
            {
                _arguments.Clear();
            }
        }
    }
}

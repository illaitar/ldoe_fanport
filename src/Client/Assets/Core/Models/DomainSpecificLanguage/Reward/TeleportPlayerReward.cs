// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.TeleportPlayerReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class TeleportPlayerReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly bool _isDead;
        private readonly IPointOfInterest _point;
        private readonly float _rotation;
        private readonly bool _hasRotation;

        // PORTED_RVA: 0x47324c4
        public TeleportPlayerReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _isDead = descrNode.GetBool("is_dead", true);
            _point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
            _hasRotation = descrNode.ContainsKey("rotation");
            _rotation = descrNode.GetFloat("rotation", 0f);
        }

        // PORTED_RVA: 0x4732650
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)arguments.GetEntity("location");
            Player player = (Player)entity;
            if (!_isDead)
            {
                TryGetOffTransport(location, player.Character);
                SetPosition(player, location, player.Character);
            }
            else
            {
                using (IEnumerator<CharacterModel> enumerator = player.Stash.GetCorpses(location.Id).GetEnumerator())
                {
                    if (enumerator.MoveNext())
                    {
                        SetPosition(player, location, enumerator.Current);
                    }
                }
            }

            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x4732bb4
        private static void TryGetOffTransport(LocationModel location, CharacterModel character)
        {
            if (character.IsDead || character.Transport == null)
            {
                return;
            }

            LocationActionDescriptionBase description = ((IEntity)location).Context.References.LocationActions.Get<LocationActionDescriptionBase>("instant_get_off_transport");
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(description.Type, description, location, character, character.Transport);
            location.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x4732aa0
        private void SetPosition(Player player, LocationModel location, CharacterModel character)
        {
            Vector3 position = _point.Generate(player, location, character);
            character.SetPosition(position, true, true, true);
            if (_hasRotation)
            {
                character.SetRotation(new Vector3(0f, _rotation, 0f), true);
            }
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SpawnCharacterReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Extensions;
using LocalPackages.Producer.Common.Blackboard;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SpawnCharacterReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly List<BlackboardInjectionEntry> _injections;

        // PORTED_RVA: 0x472bd88
        public string Avatar { get; }

        // PORTED_RVA: 0x472bd90
        public IPointOfInterest Point { get; }

        public float Rotation
        {
            // PORTED_RVA: 0x472bd98
            get;
            // PORTED_RVA: 0x472bda0
            private set;
        }

        // PORTED_RVA: 0x472bda8
        public string Behaviour { get; }

        // PORTED_RVA: 0x472bdb0
        public List<string> Parties { get; }

        // PORTED_RVA: 0x472bdb8
        public int Amount { get; }

        // PORTED_RVA: 0x472bdc0
        public IReward Reward { get; }

        // PORTED_RVA: 0x472bdc8
        public string LocationObjectId { get; }

        // PORTED_RVA: 0x472bdd0
        public SpawnCharacterReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _injections = new List<BlackboardInjectionEntry>();
            Avatar = descrNode.GetString("avatar", string.Empty);
            Point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
            Rotation = descrNode.GetFloat("rotation", 0f);
            Behaviour = descrNode.GetString("behaviour", string.Empty);
            Parties = descrNode.GetStringList("parties");
            Amount = descrNode.GetInt("amount", 1);
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("reward");
            Reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", string.Empty), rewardNode);
            LocationObjectId = descrNode.GetString("location_object_id", string.Empty);
            IList<object> blackboard = descrNode.GetObjectList("blackboard");
            foreach (object entry in blackboard)
            {
                if (entry is IDictionary<string, object> dict)
                {
                    _injections.Add(new BlackboardInjectionEntry(dict));
                }
            }
        }

        // PORTED_RVA: 0x472c4ac
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            (_, LocationModel location) = arguments.TryGet("location", entity.Context.Location);
            Player player = entity.Context.Player;
            CharacterModel sourceCharacter = (CharacterModel)arguments.GetEntity("character");
            LocationObjectModelsRewardResult result = new LocationObjectModelsRewardResult(Type, new List<LocationObjectModel>());
            for (int i = 0; i < Amount; i++)
            {
                Characters.Characters characters = location.Get<Characters.Characters>("characters");
                Vector3 position = Point.Generate(player, location, sourceCharacter, arguments);
                if (arguments.ContainsKey("rotation"))
                {
                    Rotation = (float)arguments.GetDouble("rotation", 0.0);
                }

                CharacterModel character = characters.AddAvatar(Avatar, position, location, player, Rotation, string.Empty);
                foreach (string party in Parties)
                {
                    location.AddToParty(party, character);
                }

                Reward.Award(character);
                if (!string.IsNullOrEmpty(Behaviour))
                {
                    character.SetBehaviour(Behaviour);
                }

                foreach (BlackboardInjectionEntry injection in _injections)
                {
                    injection.ApplyTo(character, sourceCharacter?.Blackboard);
                }

                if (!string.IsNullOrEmpty(LocationObjectId))
                {
                    character.SetLocationObjectId(LocationObjectId);
                }

                character.InitPosition();
                result.Add(character);
            }

            return result;
        }

        // PORTED_RVA: 0x472ce58
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(Avatar))
            {
                logFunc(this, "avatar field is empty");
                return false;
            }

            if (references.Avatars.ContainsKey(Avatar))
            {
                return true;
            }

            logFunc(this, "Avatar " + Avatar + " doesn't exist");
            return false;
        }
    }
}

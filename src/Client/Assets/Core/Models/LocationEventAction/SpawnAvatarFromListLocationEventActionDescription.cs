// PORTED_CLASS: Assets.Core.Models.LocationEventAction.SpawnAvatarFromListLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LocationSpawnPosition;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationEventAction
{
    public class SpawnAvatarFromListLocationEventActionDescription : LocationEventActionDescription
    {
        private readonly ILocationSpawnPosition _position;
        private readonly float _rotation;
        private readonly List<string> _parties;
        private readonly IAmount _amount;
        private readonly IReward _reward;
        private Dictionary<string, string> _triggers;
        private readonly string _random;
        private readonly IList<WeightAvatar> _avatars = new List<WeightAvatar>();
        private readonly IRequirement _changeSeedRequirement;

        // PORTED_RVA: 0x5ce1658
        public IList<WeightAvatar> Avatars => _avatars;

        // PORTED_RVA: 0x5ce1660
        public SpawnAvatarFromListLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("avatars"))
            {
                _avatars.Add(new WeightAvatar(node));
            }
            IDictionary<string, object> positionNode = descrNode.GetNode("position");
            _position = FactoryManager.Factory.Build<ILocationSpawnPosition>(positionNode.GetString("type", ""), new object[] { positionNode });
            _rotation = descrNode.GetFloat("rotation", 0f);
            _parties = descrNode.GetStringList("parties");
            _amount = FactoryManager.Factory.Build<IAmount>(new object[] { descrNode.GetValue("amount", (object)1) });
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("reward");
            _reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", ""), new object[] { rewardNode });
            _triggers = descrNode.TryGetDictionary("triggers");
            _random = descrNode.GetString("random", "weight_avatar");
            IDictionary<string, object> changeSeedReqNode = descrNode.TryGetNode("change_seed_requirement");
            _changeSeedRequirement = FactoryManager.Factory.Build<IRequirement>(changeSeedReqNode.GetString("type", ""), new object[] { changeSeedReqNode });
        }

        // PORTED_RVA: 0x5ce1f3c
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            IRandomModel randomModel = player.Get<RandomModels>("randoms")[_random];
            if (_changeSeedRequirement.Check(player, arguments))
            {
                randomModel.DeactivateTempState(true);
            }
            randomModel.DeactivateTempState(false);
            int num = (int)_amount.Generate(location);
            for (int i = 0; i < num; i++)
            {
                SpawnAvatar(player, location, randomModel, arguments);
            }
        }

        // PORTED_RVA: 0x5ce2274
        protected virtual void SpawnAvatar(IEntity player, IEntity location, IRandomModel randomModel, IArguments arguments)
        {
            global::Assets.Core.Models.Characters.Characters characters = location.Get<global::Assets.Core.Models.Characters.Characters>("characters");
            Vector3 position = _position.Generate(player, location);
            WeightAvatar avatar = GetAvatar(player, randomModel, arguments);
            if (avatar == null)
            {
                return;
            }
            CharacterModel characterModel = characters.AddAvatar(avatar.Avatar, position, location, player, _rotation);
            LocationModel locationModel = (LocationModel)location;
            foreach (string party in _parties)
            {
                locationModel.AddToParty(party, characterModel);
            }
            characterModel.SetTriggerAssociations(_triggers);
            _reward.Award(characterModel, arguments);
            if (!string.IsNullOrEmpty(avatar.Behaviour))
            {
                characterModel.SetBehaviour(avatar.Behaviour);
            }
            if (!string.IsNullOrEmpty(avatar.LocationObjectId))
            {
                characterModel.SetLocationObjectId(avatar.LocationObjectId);
            }
            characterModel.InitPosition();
        }

        // PORTED_RVA: 0x5ce2678
        private WeightAvatar GetAvatar(IEntity player, IRandomModel randomModel, IArguments arguments)
        {
            List<WeightAvatar> list = new List<WeightAvatar>();
            float totalWeight = 0f;
            foreach (WeightAvatar avatar in _avatars)
            {
                if (avatar.Requirement.Check(player, arguments))
                {
                    list.Add(avatar);
                    totalWeight += avatar.Weight;
                }
            }
            float roll = randomModel.FromRange(0f, 1f);
            float cumulative = 0f;
            for (int i = 0; i < list.Count; i++)
            {
                WeightAvatar weightAvatar = list[i];
                if (i == list.Count - 1)
                {
                    return weightAvatar;
                }
                cumulative += weightAvatar.Weight;
                if (roll <= cumulative / totalWeight)
                {
                    return weightAvatar;
                }
            }
            return null;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RunSpawnerReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RunSpawnerReward : Reward
    {
        private const string _spawnerIdKey = "spawner_id";
        private const string _serializedKey = "serialized";
        private const string _locationKey = "location";
        private readonly string _spawnerId;
        private readonly bool _isSerialized;
        private readonly string _locationId;

        // PORTED_RVA: 0x471d964
        public RunSpawnerReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _spawnerId = descrNode.GetString(_spawnerIdKey, "");
            _isSerialized = descrNode.GetBool(_serializedKey, true);
            _locationId = descrNode.GetString(_locationKey, "");
        }

        // PORTED_RVA: 0x471da64
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = entity as LocationModel ?? entity.Context.Location;
            if (location != null && (string.IsNullOrEmpty(_locationId) || location.Description.Id == _locationId))
            {
                location.RunSpawner(_spawnerId, _isSerialized);
            }

            return new EmptyRewardResult(Type);
        }
    }
}

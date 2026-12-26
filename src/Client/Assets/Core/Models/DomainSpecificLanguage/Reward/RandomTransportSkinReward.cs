// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RandomTransportSkinReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RandomTransportSkinReward : Reward
    {
        // PORTED_RVA: 0x470dd68
        private static readonly Random _rndModel = new Random();
        private readonly string _resultResource;
        private readonly List<string> _rewards;
        private readonly List<string> _otherResults;
        private readonly string _transportId;

        // PORTED_RVA: 0x470d3f0
        public RandomTransportSkinReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resultResource = descrNode.GetString("result_resource", "");
            _rewards = descrNode.GetStringList("rewards");
            _otherResults = descrNode.GetStringList("other_results");
            _transportId = descrNode.GetString("transport_id", "motorcycle");
        }

        // PORTED_RVA: 0x470d540
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IResourceCollection resources = entity.Context.Player.Resources;
            BoolFlags.BoolFlags boolFlags = entity.Context.Player.BoolFlags;
            Dictionary<string, TransportDescription> transports = entity.Context.References.Transport;
            List<int> validIndices = new List<int>();
            for (int i = 0; i < _rewards.Count; i++)
            {
                string skinId = _rewards[i];
                string requirementFlag = transports[_transportId].PaintPatterns[skinId].RequirementFlag;
                bool skip = false;
                foreach (string otherResult in _otherResults)
                {
                    if (i == (int)resources[otherResult].GetAmount() || !boolFlags[requirementFlag].IsActive)
                    {
                        skip = true;
                        break;
                    }
                }

                if (!skip)
                {
                    validIndices.Add(i);
                }
            }

            int index = validIndices.Count > 0
                ? validIndices[_rndModel.Next(0, validIndices.Count)]
                : _rndModel.Next(0, _rewards.Count);
            ((TransportModel)entity).Paint(_rewards[index]);
            resources[_resultResource].SetAmount(index);
            return new EmptyRewardResult(Type);
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.QuestsNew.GameEventHandlers.RewardGameEventHandlerDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager.GameEvents;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.QuestsNew.GameEventHandlers
{
    public sealed class RewardGameEventHandlerDescription : TaskGameEventHandlerDescription
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x5c7dbf0
        public RewardGameEventHandlerDescription(IDictionary<string, object> initNode)
            : base(initNode)
        {
            IDictionary<string, object> rewardNode = initNode.GetNode("reward");
            string type = rewardNode.GetString("type", string.Empty);
            _reward = FactoryManager.Factory.Build<IReward>(type, rewardNode);
        }

        // PORTED_RVA: 0x5c7dd80
        public override void Execute(TaskModel taskModel, IPlayer player, IArguments arguments)
        {
            _reward.Award(player, arguments);
        }

        // PORTED_RVA: 0x5c7de3c
        public override bool CheckParameters(IGameEventData data)
        {
            return true;
        }
    }
}

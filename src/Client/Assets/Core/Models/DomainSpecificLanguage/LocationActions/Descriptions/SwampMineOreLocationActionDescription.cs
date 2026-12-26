// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SwampMineOreLocationActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SwampMineOreLocationActionDescription : LocationActionDescriptionBase
    {
        public string ActionId
        {
            // PORTED_RVA: 0x45e5264
            get;
        }

        public string ContentViewId
        {
            // PORTED_RVA: 0x45e526c
            get;
        }

        public float MiningTime
        {
            // PORTED_RVA: 0x45e5274
            get;
        }

        public IReward StartMineReward
        {
            // PORTED_RVA: 0x45e527c
            get;
        }

        public IReward EndMineReward
        {
            // PORTED_RVA: 0x45e5284
            get;
        }

        // PORTED_RVA: 0x45e528c
        public SwampMineOreLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ActionId = descrNode.GetString("action_id");
            ContentViewId = descrNode.GetString("content_view_id");
            MiningTime = descrNode.GetFloat("mining_time");
            IDictionary<string, object> startNode = descrNode.GetNode("start_mine_reward");
            StartMineReward = FactoryManager.Factory.Build<IReward>(startNode.GetString("type"), startNode);
            IDictionary<string, object> endNode = descrNode.GetNode("end_mine_reward");
            EndMineReward = FactoryManager.Factory.Build<IReward>(endNode.GetString("type"), endNode);
        }
    }
}

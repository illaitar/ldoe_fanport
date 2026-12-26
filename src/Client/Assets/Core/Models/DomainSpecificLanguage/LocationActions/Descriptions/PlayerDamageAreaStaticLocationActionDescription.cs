// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PlayerDamageAreaStaticLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PlayerDamageAreaStaticLocationActionDescription : PlayerDamageAreaLocationActionDescription
    {
        public IAmount Heal
        {
            // PORTED_RVA: 0x45e0ca8
            get;
        }

        public float ShotLenght
        {
            // PORTED_RVA: 0x45e0cb0
            get;
        }

        public float Delay
        {
            // PORTED_RVA: 0x45e0cb8
            get;
        }

        public string[] ObstacleMask
        {
            // PORTED_RVA: 0x45e0cc0
            get;
        }

        public bool InverseTargetAndOwner
        {
            // PORTED_RVA: 0x45e0cc8
            get;
        }

        public IReward StartReward
        {
            // PORTED_RVA: 0x45e0cd0
            get;
        }

        public string[] Impacts
        {
            // PORTED_RVA: 0x45e0cd8
            get;
        }

        // PORTED_RVA: 0x45e0ce0
        public PlayerDamageAreaStaticLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Heal = BuildTypedDescription<IAmount>(descrNode.GetValue("heal", 0));
            ShotLenght = descrNode.GetFloat("shot_lenght");
            Delay = descrNode.GetFloat("delay");
            Time += Delay;
            ObstacleMask = descrNode.GetStringList("obstacle_mask").ToArray();
            Impacts = descrNode.GetStringList("impacts").ToArray();
            InverseTargetAndOwner = descrNode.GetBool("inverse_target_and_owner");
            StartReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_reward"));
        }
    }
}

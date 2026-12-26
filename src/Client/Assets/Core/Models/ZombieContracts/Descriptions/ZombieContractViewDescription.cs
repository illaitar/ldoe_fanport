// PORTED_CLASS: Assets.Core.Models.ZombieContracts.Descriptions.ZombieContractViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.ZombieContracts.Descriptions
{
    public class ZombieContractViewDescription : IDescription, IIdentified
    {
        public string Id { get; }
        public string Name { get; }
        public string Avatar { get; }
        public string Points { get; }
        public string BattlePassPoints { get; }
        public string RewardStackId { get; }
        public int AmountMax { get; }
        public List<ZombieContractEffectViewDescription> Effects { get; }

        // PORTED_RVA: 0x5b74188
        public ZombieContractViewDescription(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Name = descrNode.GetString("name", "");
            Avatar = descrNode.GetString("avatar", "");
            Points = descrNode.GetString("points", "");
            BattlePassPoints = descrNode.GetString("battle_pass_points", "");
            RewardStackId = descrNode.GetString("reward_stack_id", "");
            AmountMax = descrNode.GetInt("max", 0);
            IList<IDictionary<string, object>> effectNodes = descrNode.GetNodeList("effects");
            Effects = new List<ZombieContractEffectViewDescription>();
            foreach (IDictionary<string, object> effectNode in effectNodes)
            {
                Effects.Add(new ZombieContractEffectViewDescription(effectNode));
            }
        }
    }
}

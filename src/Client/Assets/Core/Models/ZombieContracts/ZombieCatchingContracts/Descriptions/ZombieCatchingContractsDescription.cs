// PORTED_CLASS: Assets.Core.Models.ZombieContracts.ZombieCatchingContracts.Descriptions.ZombieCatchingContractsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.ZombieContracts.ZombieCatchingContracts.Descriptions
{
    public class ZombieCatchingContractsDescription : global::Assets.Core.Models.Description.Description
    {
        public string RandomId { get; }
        public string ResourceId { get; }
        public string TimeResourceId { get; }
        public IAmount ResetTime { get; }
        public Descriptions<ZombieCatchingContractDescription> Contracts { get; }

        // PORTED_RVA: 0x5b73cc0
        public ZombieCatchingContractsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> settings = descrNode.GetNode("settings");
            RandomId = settings.GetString("random_id", "");
            ResourceId = settings.GetString("resource_id", "");
            TimeResourceId = settings.GetString("time_resource_id", "");
            ResetTime = BuildTypedDescription<IAmount>(new object[] { settings.GetValue<object>("reset_time") });
            Contracts = CreateDescriptions<ZombieCatchingContractDescription>(descrNode.GetNode("contracts"));
        }
    }
}

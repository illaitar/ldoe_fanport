// PORTED_CLASS: Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions.ZombieExplorationContractsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions
{
    public class ZombieExplorationContractsDescription : global::Assets.Core.Models.Description.Description
    {
        public string RandomId { get; }
        public string ResourceId { get; }
        public string TimeResourceId { get; }
        public IAmount ResetTime { get; }
        public Descriptions<ZombieExplorationContractDescription> Contracts { get; }
        public Dictionary<string, Descriptions<ZombieExplorationRecipeDescription>> Recipes { get; }

        // PORTED_RVA: 0x5b70d78
        public ZombieExplorationContractsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> settings = descrNode.GetNode("settings");
            RandomId = settings.GetString("random_id", "");
            ResourceId = settings.GetString("resource_id", "");
            TimeResourceId = settings.GetString("time_resource_id", "");
            ResetTime = BuildTypedDescription<IAmount>(new object[] { settings.GetValue<object>("reset_time") });
            Contracts = CreateDescriptions<ZombieExplorationContractDescription>(descrNode.GetNode("contracts"));
            IDictionary<string, object> recipesNode = descrNode.GetNode("recipes");
            Recipes = new Dictionary<string, Descriptions<ZombieExplorationRecipeDescription>>(recipesNode.Count);
            foreach (KeyValuePair<string, object> pair in recipesNode)
            {
                Recipes[pair.Key] = CreateDescriptions<ZombieExplorationRecipeDescription>((IDictionary<string, object>)pair.Value);
            }
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Battle.CurrenciesUiPanelItemDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.Description.ResourceProviders;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public sealed class CurrenciesUiPanelItemDescription : Description
    {
        // PORTED_RVA: 0x4a365a8
        public IResourceProviderDescription ResourceId { get; }

        // PORTED_RVA: 0x4a365b0
        public string SyncResourceId { get; }

        // PORTED_RVA: 0x4a365b8
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4a33a8c
        public CurrenciesUiPanelItemDescription(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
            if (descrNode.ContainsKey("resource_id"))
            {
                ResourceId = BuildTypedDescription<IResourceProviderDescription>(new object[] { descrNode.GetValue<object>("resource_id") });
            }

            SyncResourceId = descrNode.GetString("sync_resource_id", "");
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }

        // PORTED_RVA: 0x4a34c60
        public (string, double) GetResourceAmount(Player player)
        {
            if (ResourceId == null)
            {
                Framework.Legacy.Ecs.Resource.IResource syncResource = player.Context.SyncModels.UserModel.Resources[SyncResourceId];
                return (syncResource.Id, syncResource.Amount);
            }

            IResource resource = ResourceId.GetResource(player, out _);
            return (resource.Id, resource.GetAmount());
        }

        // PORTED_RVA: 0x4a350a4
        public string GetResourceIcon(Player player)
        {
            if (ResourceId == null)
            {
                Framework.Legacy.Ecs.Resource.IResource syncResource = player.Context.SyncModels.UserModel.Resources[SyncResourceId];
                return References.Instance.ServerResourceViewDescriptions[syncResource.Id].Icon;
            }

            IResource resource = ResourceId.GetResource(player, out _);
            return References.Instance.ResourceViewDescriptions[resource.Id].Icon;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Resources.Description.ResourceProviders.PlayerResourceProviderDescription
using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources.Description.ResourceProviders
{
    public sealed class PlayerResourceProviderDescription : TypedDescription, IResourceProviderDescription, ITypedDescription, IDescription, IIdentified, ITyped, IResourceChangeObservable
    {
        // PORTED_RVA: 0x5c40b74
        public string Resource { get; }

        // PORTED_RVA: 0x5c40b7c
        public PlayerResourceProviderDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Resource = descrNode.GetString("resource", "");
        }

        // PORTED_RVA: 0x5c40c20
        public IResource GetResource(Player player, out ResourceViewDescription resourceView)
        {
            IResource resource = player.Resources[Resource];
            resourceView = player.References.ResourceViewDescriptions.GetValueOrDefault(resource.Id);
            return resource;
        }

        // PORTED_RVA: 0x5c40d98
        public void AttachOnChangeResource(Player player, Action onEventModelChanged)
        {
        }

        // PORTED_RVA: 0x5c40d9c
        public void DetachOnChangeResource(Player player, Action onEventModelChanged)
        {
        }
    }
}
